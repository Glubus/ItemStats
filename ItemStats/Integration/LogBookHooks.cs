using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using RoR2;
using RoR2.ExpansionManagement;
using RoR2.UI;
using RoR2.UI.LogBook;
using UnityEngine;
using UnityEngine.UI;

namespace ItemStats.Integration
{
    internal sealed class LogBookHooks : IHookGroup
    {
        private const string TestItemCatalogName = "FlatHealth";
        private const string BetterLogBookMarker = "[BETTERLOGBOOK_GRAPH]";
        private static readonly PropertyInfo TooltipImplementationProperty = typeof(Entry).GetProperty(
            "getTooltipContentImplementation",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        private static readonly MethodInfo DefaultTooltipMethod = typeof(Entry).GetMethod(
            "GetTooltipContentDefault",
            BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic);
        private static readonly FieldInfo ExtraUiPrefabField = typeof(TooltipProvider).GetField(
            "extraUIDisplayPrefab",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        private readonly ManualLogSource logger;
        private bool installed;
        private GameObject graphPrefab;
        private Texture2D graphTexture;

        public LogBookHooks(ManualLogSource logger)
        {
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
        }

        public void Install()
        {
            if (installed)
            {
                return;
            }

            CreateGraphPrefab();
            On.RoR2.UI.LogBook.LogBookController.BuildPickupEntries += BuildPickupEntries;
            On.RoR2.UI.TooltipProvider.SetContent += SetTooltipContent;
            installed = true;
        }

        public void Dispose()
        {
            if (!installed)
            {
                return;
            }

            On.RoR2.UI.LogBook.LogBookController.BuildPickupEntries -= BuildPickupEntries;
            On.RoR2.UI.TooltipProvider.SetContent -= SetTooltipContent;
            if (graphPrefab != null)
            {
                UnityEngine.Object.Destroy(graphPrefab);
                graphPrefab = null;
            }

            if (graphTexture != null)
            {
                UnityEngine.Object.Destroy(graphTexture);
                graphTexture = null;
            }

            installed = false;
        }

        private void SetTooltipContent(
            On.RoR2.UI.TooltipProvider.orig_SetContent orig,
            TooltipProvider self,
            TooltipContent content)
        {
            bool isBetterLogBookTooltip = content.overrideBodyText != null &&
                                          content.overrideBodyText.StartsWith(
                                              BetterLogBookMarker,
                                              StringComparison.Ordinal);
            if (isBetterLogBookTooltip)
            {
                content.overrideBodyText = content.overrideBodyText.Substring(
                    BetterLogBookMarker.Length);
            }

            orig(self, content);
            if (isBetterLogBookTooltip)
            {
                ExtraUiPrefabField.SetValue(self, graphPrefab);
            }
        }

        private Entry[] BuildPickupEntries(
            On.RoR2.UI.LogBook.LogBookController.orig_BuildPickupEntries orig,
            Dictionary<ExpansionDef, bool> expansionAvailability)
        {
            Entry[] entries = orig(expansionAvailability);
            try
            {
                AddTestTooltip(entries);
            }
            catch (Exception exception)
            {
                logger.LogError("BetterLogbook could not customize pickup entries: " + exception);
            }

            return entries;
        }

        private void AddTestTooltip(Entry[] entries)
        {
            if (TooltipImplementationProperty == null || DefaultTooltipMethod == null)
            {
                throw new MissingMemberException("RoR2 LogBook tooltip members were not found.");
            }

            ItemIndex testItemIndex = ItemCatalog.FindItemIndex(TestItemCatalogName);

            foreach (Entry entry in entries)
            {
                PickupIndex pickupIndex;
                if (!(entry.extraData is PickupIndex))
                {
                    continue;
                }

                pickupIndex = (PickupIndex)entry.extraData;
                PickupDef pickupDef = PickupCatalog.GetPickupDef(pickupIndex);
                if (pickupDef == null || pickupDef.itemIndex != testItemIndex)
                {
                    continue;
                }

                Delegate vanillaTooltip = TooltipImplementationProperty.GetValue(entry, null) as Delegate;
                TooltipOverride tooltipOverride = new TooltipOverride(
                    vanillaTooltip,
                    testItemIndex,
                    logger);
                Delegate replacement = Delegate.CreateDelegate(
                    TooltipImplementationProperty.PropertyType,
                    tooltipOverride,
                    typeof(TooltipOverride).GetMethod(nameof(TooltipOverride.Invoke)));
                TooltipImplementationProperty.SetValue(entry, replacement, null);
            }
        }

        private sealed class TooltipOverride
        {
            private readonly Delegate vanillaTooltip;
            private readonly ItemIndex itemIndex;
            private readonly ManualLogSource logger;

            public TooltipOverride(
                Delegate vanillaTooltip,
                ItemIndex itemIndex,
                ManualLogSource logger)
            {
                this.vanillaTooltip = vanillaTooltip;
                this.itemIndex = itemIndex;
                this.logger = logger;
            }

            public TooltipContent Invoke(
                in Entry entry,
                UserProfile userProfile,
                EntryStatus entryStatus)
            {
                try
                {
                    TooltipContent content = GetVanillaTooltip(
                        in entry,
                        userProfile,
                        entryStatus);
                    if (entryStatus < EntryStatus.Available)
                    {
                        return content;
                    }

                    ItemDef item = ItemCatalog.GetItemDef(itemIndex);
                    content.overrideTitleText = Language.GetString(item.nameToken);
                    content.overrideBodyText = BuildTestBody(item);
                    return content;
                }
                catch (Exception exception)
                {
                    logger.LogError("BetterLogbook tooltip failed: " + exception);
                    return default(TooltipContent);
                }
            }

            private TooltipContent GetVanillaTooltip(
                in Entry entry,
                UserProfile userProfile,
                EntryStatus entryStatus)
            {
                object[] arguments = { entry, userProfile, entryStatus };
                object result = vanillaTooltip != null
                    ? vanillaTooltip.DynamicInvoke(arguments)
                    : DefaultTooltipMethod.Invoke(null, arguments);
                return (TooltipContent)result;
            }
        }

        private static string BuildTestBody(ItemDef item)
        {
            string description = Language.GetString(item.descriptionToken);
            return BetterLogBookMarker + description +
                   "\n\n<style=cStack>STACK PROGRESSION</style>" +
                   "\nStacks  1  2  3  4  5  6  7  8" +
                   "\nMax HP  25 50 75 100 125 150 175 200";
        }

        private void CreateGraphPrefab()
        {
            const int width = 256;
            const int height = 96;
            graphTexture = new Texture2D(width, height, TextureFormat.RGBA32, false)
            {
                name = "BetterLogbookBisonSteakGraph",
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };

            Color32[] pixels = new Color32[width * height];
            DrawGrid(pixels, width, height);
            DrawProgression(pixels, width, height);
            graphTexture.SetPixels32(pixels);
            graphTexture.Apply(false, true);

            graphPrefab = new GameObject(
                "BetterLogbookGraph",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(RawImage),
                typeof(LayoutElement));
            RectTransform rectTransform = graphPrefab.GetComponent<RectTransform>();
            rectTransform.sizeDelta = new Vector2(width, height);

            RawImage image = graphPrefab.GetComponent<RawImage>();
            image.texture = graphTexture;
            image.raycastTarget = false;

            LayoutElement layout = graphPrefab.GetComponent<LayoutElement>();
            layout.minHeight = height;
            layout.preferredHeight = height;
            layout.preferredWidth = width;

            UnityEngine.Object.DontDestroyOnLoad(graphPrefab);
        }

        private static void DrawGrid(Color32[] pixels, int width, int height)
        {
            Color32 grid = new Color32(125, 160, 180, 36);
            for (int stack = 0; stack < 8; stack++)
            {
                int x = 12 + stack * (width - 24) / 7;
                DrawVerticalLine(pixels, width, height, x, 8, height - 10, grid);
            }

            for (int row = 0; row < 4; row++)
            {
                int y = 8 + row * (height - 18) / 3;
                DrawHorizontalLine(pixels, width, height, 12, width - 12, y, grid);
            }
        }

        private static void DrawProgression(Color32[] pixels, int width, int height)
        {
            Color32 fill = new Color32(80, 190, 255, 42);
            Color32 line = new Color32(105, 210, 255, 230);
            Color32 point = new Color32(225, 248, 255, 255);
            int previousX = 12;
            int previousY = 8;

            for (int stack = 0; stack < 8; stack++)
            {
                int x = 12 + stack * (width - 24) / 7;
                int y = 8 + stack * (height - 18) / 7;
                DrawVerticalLine(pixels, width, height, x, 8, y, fill);
                if (stack > 0)
                {
                    DrawLine(pixels, width, height, previousX, previousY, x, y, line);
                }

                DrawPoint(pixels, width, height, x, y, point);
                previousX = x;
                previousY = y;
            }
        }

        private static void DrawLine(
            Color32[] pixels,
            int width,
            int height,
            int x0,
            int y0,
            int x1,
            int y1,
            Color32 color)
        {
            int dx = Math.Abs(x1 - x0);
            int sx = x0 < x1 ? 1 : -1;
            int dy = -Math.Abs(y1 - y0);
            int sy = y0 < y1 ? 1 : -1;
            int error = dx + dy;
            while (true)
            {
                SetPixel(pixels, width, height, x0, y0, color);
                SetPixel(pixels, width, height, x0, y0 + 1, color);
                if (x0 == x1 && y0 == y1)
                {
                    break;
                }

                int doubledError = 2 * error;
                if (doubledError >= dy)
                {
                    error += dy;
                    x0 += sx;
                }

                if (doubledError <= dx)
                {
                    error += dx;
                    y0 += sy;
                }
            }
        }

        private static void DrawPoint(
            Color32[] pixels,
            int width,
            int height,
            int centerX,
            int centerY,
            Color32 color)
        {
            for (int y = centerY - 2; y <= centerY + 2; y++)
            for (int x = centerX - 2; x <= centerX + 2; x++)
            {
                SetPixel(pixels, width, height, x, y, color);
            }
        }

        private static void DrawVerticalLine(
            Color32[] pixels,
            int width,
            int height,
            int x,
            int bottom,
            int top,
            Color32 color)
        {
            for (int y = bottom; y <= top; y++)
            {
                SetPixel(pixels, width, height, x, y, color);
            }
        }

        private static void DrawHorizontalLine(
            Color32[] pixels,
            int width,
            int height,
            int left,
            int right,
            int y,
            Color32 color)
        {
            for (int x = left; x <= right; x++)
            {
                SetPixel(pixels, width, height, x, y, color);
            }
        }

        private static void SetPixel(
            Color32[] pixels,
            int width,
            int height,
            int x,
            int y,
            Color32 color)
        {
            if (x < 0 || x >= width || y < 0 || y >= height)
            {
                return;
            }

            pixels[y * width + x] = color;
        }
    }
}
