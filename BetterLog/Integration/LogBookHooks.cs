using System;
using System.Collections.Generic;
using System.Reflection;
using BepInEx.Logging;
using BetterLog.Mechanics;
using BetterLog.Persistence;
using BetterLog.Presentation;
using BetterLog.Tracking;
using RoR2;
using RoR2.ExpansionManagement;
using RoR2.UI;
using RoR2.UI.LogBook;
using UnityEngine;

namespace BetterLog.Integration
{
    internal sealed class LogBookHooks : IHookGroup
    {
        private const string MarkerPrefix = "[BETTERLOG_GRAPH:";
        private static readonly FieldInfo ExtraUiPrefabField = typeof(TooltipProvider).GetField(
            "extraUIDisplayPrefab",
            BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
        private static readonly ReflectedFieldAccessor<Entry, Entry.GetTooltipContentDelegate>
            TooltipDelegateField = new ReflectedFieldAccessor<Entry, Entry.GetTooltipContentDelegate>(
                "<getTooltipContentImplementation>k__BackingField");
        private static readonly ReflectedFieldAccessor<Entry, Action<PageBuilder>> PageBuilderField =
            new ReflectedFieldAccessor<Entry, Action<PageBuilder>>("pageBuilderMethod");
        private readonly MechanicCatalog catalog;
        private readonly TooltipContentBuilder tooltipBuilder;
        private readonly PersonalStatsTextRenderer personalStatsRenderer;
        private readonly IBetterLogRepository repository;
        private readonly ManualLogSource logger;
        private readonly GraphPrefabFactory graphs = new GraphPrefabFactory();
        private readonly int maximumStacks;
        private readonly bool mechanicDetailsEnabled;
        private readonly bool graphsEnabled;
        private bool installed;

        public LogBookHooks(
            MechanicCatalog catalog,
            IBetterLogRepository repository,
            int maximumStacks,
            bool mechanicDetailsEnabled,
            bool graphsEnabled,
            ManualLogSource logger)
        {
            this.catalog = catalog ?? throw new ArgumentNullException(nameof(catalog));
            this.repository = repository;
            this.maximumStacks = maximumStacks;
            this.mechanicDetailsEnabled = mechanicDetailsEnabled;
            this.graphsEnabled = graphsEnabled;
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            tooltipBuilder = new TooltipContentBuilder(
                new MechanicTextRenderer(),
                new GraphSeriesBuilder());
            personalStatsRenderer = new PersonalStatsTextRenderer();
        }

        public void Install()
        {
            if (installed)
            {
                return;
            }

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
            graphs.Dispose();
            installed = false;
        }

        private Entry[] BuildPickupEntries(
            On.RoR2.UI.LogBook.LogBookController.orig_BuildPickupEntries orig,
            Dictionary<ExpansionDef, bool> expansionAvailability)
        {
            Entry[] entries = orig(expansionAvailability);
            foreach (Entry entry in entries)
            {
                try
                {
                    Decorate(entry);
                }
                catch (Exception exception)
                {
                    logger.LogError("BetterLog could not decorate a Logbook entry: " + exception);
                }
            }

            return entries;
        }

        private void Decorate(Entry entry)
        {
            if (entry == null || !(entry.extraData is PickupIndex pickupIndex))
            {
                return;
            }

            PickupDef pickup = PickupCatalog.GetPickupDef(pickupIndex);
            if (pickup == null)
            {
                return;
            }

            MechanicDefinition definition = null;
            string catalogName = null;
            bool isItem = false;
            if (pickup.itemIndex != ItemIndex.None)
            {
                ItemDef item = ItemCatalog.GetItemDef(pickup.itemIndex);
                catalogName = item == null ? null : item.name;
                isItem = true;
                catalog.TryGet(pickup.itemIndex, out definition);
            }
            else if (pickup.equipmentIndex != EquipmentIndex.None)
            {
                EquipmentDef equipment = EquipmentCatalog.GetEquipmentDef(pickup.equipmentIndex);
                catalogName = equipment == null ? null : equipment.name;
                catalog.TryGet(pickup.equipmentIndex, out definition);
            }

            if (definition != null && mechanicDetailsEnabled)
            {
                TooltipBuildResult graphData = tooltipBuilder.Build(
                    string.Empty,
                    definition,
                    maximumStacks);
                string graphMarker = graphsEnabled && graphData.HasGraph
                    ? graphs.GetOrCreateMarker(catalogName, graphData.GraphSeries)
                    : null;
                TooltipDecorator tooltip = new TooltipDecorator(
                    TooltipDelegateField.Get(entry),
                    definition,
                    tooltipBuilder,
                    graphMarker,
                    maximumStacks,
                    logger);
                TooltipDelegateField.Set(entry, tooltip.Invoke);
            }

            if (repository != null && !string.IsNullOrEmpty(catalogName))
            {
                PageDecorator page = new PageDecorator(
                    PageBuilderField.Get(entry),
                    repository,
                    personalStatsRenderer,
                    catalogName,
                    isItem,
                    logger);
                PageBuilderField.Set(entry, page.Invoke);
            }
        }

        private void SetTooltipContent(
            On.RoR2.UI.TooltipProvider.orig_SetContent orig,
            TooltipProvider self,
            TooltipContent content)
        {
            string marker = null;
            if (content.overrideBodyText != null &&
                content.overrideBodyText.StartsWith(MarkerPrefix, StringComparison.Ordinal))
            {
                int end = content.overrideBodyText.IndexOf(']');
                if (end > MarkerPrefix.Length)
                {
                    marker = content.overrideBodyText.Substring(
                        MarkerPrefix.Length,
                        end - MarkerPrefix.Length);
                    content.overrideBodyText = content.overrideBodyText.Substring(end + 1);
                }
            }

            if (ExtraUiPrefabField != null)
            {
                ExtraUiPrefabField.SetValue(
                    self,
                    marker == null ? null : graphs.Find(marker));
            }

            orig(self, content);
        }

        private sealed class TooltipDecorator
        {
            private readonly Entry.GetTooltipContentDelegate vanilla;
            private readonly MechanicDefinition definition;
            private readonly TooltipContentBuilder builder;
            private readonly string graphMarker;
            private readonly int maximumStacks;
            private readonly ManualLogSource logger;

            public TooltipDecorator(
                Entry.GetTooltipContentDelegate vanilla,
                MechanicDefinition definition,
                TooltipContentBuilder builder,
                string graphMarker,
                int maximumStacks,
                ManualLogSource logger)
            {
                this.vanilla = vanilla;
                this.definition = definition;
                this.builder = builder;
                this.graphMarker = graphMarker;
                this.maximumStacks = maximumStacks;
                this.logger = logger;
            }

            public TooltipContent Invoke(
                in Entry entry,
                UserProfile userProfile,
                EntryStatus entryStatus)
            {
                TooltipContent content = vanilla == null
                    ? default(TooltipContent)
                    : vanilla(in entry, userProfile, entryStatus);
                try
                {
                    string vanillaBody = entryStatus < EntryStatus.Available
                        ? string.Empty
                        : content.overrideBodyText;
                    TooltipBuildResult result = builder.Build(
                        vanillaBody,
                        definition,
                        maximumStacks);
                    content.overrideBodyText =
                        (graphMarker == null
                            ? string.Empty
                            : MarkerPrefix + graphMarker + "]") +
                        result.BodyText;
                }
                catch (Exception exception)
                {
                    logger.LogError("BetterLog tooltip rendering failed for " +
                                    definition.CatalogName + ": " + exception);
                }

                return content;
            }
        }

        private sealed class PageDecorator
        {
            private readonly Action<PageBuilder> vanilla;
            private readonly IBetterLogRepository repository;
            private readonly PersonalStatsTextRenderer renderer;
            private readonly string catalogName;
            private readonly bool isItem;
            private readonly ManualLogSource logger;

            public PageDecorator(
                Action<PageBuilder> vanilla,
                IBetterLogRepository repository,
                PersonalStatsTextRenderer renderer,
                string catalogName,
                bool isItem,
                ManualLogSource logger)
            {
                this.vanilla = vanilla;
                this.repository = repository;
                this.renderer = renderer;
                this.catalogName = catalogName;
                this.isItem = isItem;
                this.logger = logger;
            }

            public void Invoke(PageBuilder builder)
            {
                vanilla?.Invoke(builder);
                if (builder == null || builder.userProfile == null)
                {
                    return;
                }

                try
                {
                    string profileKey = RoR2TrackingContext.GetProfileKey(builder.userProfile);
                    string text = isItem
                        ? renderer.RenderItem(repository.GetItemStats(profileKey, catalogName))
                        : renderer.RenderEquipment(
                            repository.GetEquipmentStats(profileKey, catalogName));
                    builder.AddSimpleTextPanel(text);
                }
                catch (Exception exception)
                {
                    logger.LogError("BetterLog personal statistics failed for " +
                                    catalogName + ": " + exception);
                }
            }
        }
    }
}
