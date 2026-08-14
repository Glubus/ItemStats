using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace BetterLog.Presentation
{
    internal sealed class GraphPrefabFactory : IDisposable
    {
        private const int Width = 320;
        private const int Height = 120;
        private static readonly Color32[] SeriesColors =
        {
            new Color32(105, 210, 255, 255),
            new Color32(255, 190, 90, 255),
            new Color32(170, 235, 120, 255),
            new Color32(220, 130, 255, 255)
        };
        private readonly Dictionary<string, GameObject> prefabs =
            new Dictionary<string, GameObject>(StringComparer.Ordinal);
        private readonly List<Texture2D> textures = new List<Texture2D>();
        private int nextMarker;

        public string GetOrCreateMarker(
            string catalogName,
            IReadOnlyList<GraphSeries> series)
        {
            string marker = "g" + nextMarker++;
            prefabs[marker] = CreatePrefab(catalogName, series);
            return marker;
        }

        public GameObject Find(string marker)
        {
            return marker != null && prefabs.TryGetValue(marker, out GameObject prefab)
                ? prefab
                : null;
        }

        public void Dispose()
        {
            foreach (GameObject prefab in prefabs.Values)
            {
                if (prefab != null)
                {
                    UnityEngine.Object.Destroy(prefab);
                }
            }

            foreach (Texture2D texture in textures)
            {
                if (texture != null)
                {
                    UnityEngine.Object.Destroy(texture);
                }
            }

            prefabs.Clear();
            textures.Clear();
        }

        private GameObject CreatePrefab(
            string catalogName,
            IReadOnlyList<GraphSeries> series)
        {
            Texture2D texture = new Texture2D(Width, Height, TextureFormat.RGBA32, false)
            {
                name = "BetterLogGraph_" + catalogName,
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp
            };
            Color32[] pixels = new Color32[Width * Height];
            DrawGrid(pixels);
            for (int index = 0; index < series.Count; index++)
            {
                DrawSeries(pixels, series[index], SeriesColors[index % SeriesColors.Length]);
            }

            texture.SetPixels32(pixels);
            texture.Apply(false, true);
            textures.Add(texture);

            GameObject prefab = new GameObject(
                "BetterLogGraph",
                typeof(RectTransform),
                typeof(CanvasRenderer),
                typeof(RawImage),
                typeof(LayoutElement));
            prefab.GetComponent<RectTransform>().sizeDelta = new Vector2(Width, Height);
            RawImage image = prefab.GetComponent<RawImage>();
            image.texture = texture;
            image.raycastTarget = false;
            LayoutElement layout = prefab.GetComponent<LayoutElement>();
            layout.minHeight = Height;
            layout.preferredHeight = Height;
            layout.preferredWidth = Width;
            UnityEngine.Object.DontDestroyOnLoad(prefab);
            return prefab;
        }

        private static void DrawGrid(Color32[] pixels)
        {
            Color32 grid = new Color32(125, 160, 180, 40);
            for (int column = 0; column < 8; column++)
            {
                int x = 12 + column * (Width - 24) / 7;
                DrawLine(pixels, x, 10, x, Height - 10, grid);
            }

            for (int row = 0; row < 5; row++)
            {
                int y = 10 + row * (Height - 20) / 4;
                DrawLine(pixels, 12, y, Width - 12, y, grid);
            }
        }

        private static void DrawSeries(
            Color32[] pixels,
            GraphSeries series,
            Color32 color)
        {
            if (series.Points.Count < 2)
            {
                return;
            }

            double minimum = double.MaxValue;
            double maximum = double.MinValue;
            foreach (GraphPoint point in series.Points)
            {
                minimum = Math.Min(minimum, point.Value);
                maximum = Math.Max(maximum, point.Value);
            }

            double range = Math.Abs(maximum - minimum) < 0.0000001d
                ? 1d
                : maximum - minimum;
            int previousX = 12;
            int previousY = 10;
            for (int index = 0; index < series.Points.Count; index++)
            {
                int x = 12 + index * (Width - 24) / (series.Points.Count - 1);
                double normalized = (series.Points[index].Value - minimum) / range;
                int y = 10 + (int)Math.Round(normalized * (Height - 20));
                if (index > 0)
                {
                    DrawLine(pixels, previousX, previousY, x, y, color);
                }

                DrawPoint(pixels, x, y, color);
                previousX = x;
                previousY = y;
            }
        }

        private static void DrawLine(
            Color32[] pixels,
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
                SetPixel(pixels, x0, y0, color);
                SetPixel(pixels, x0, y0 + 1, color);
                if (x0 == x1 && y0 == y1)
                {
                    break;
                }

                int doubled = error * 2;
                if (doubled >= dy)
                {
                    error += dy;
                    x0 += sx;
                }

                if (doubled <= dx)
                {
                    error += dx;
                    y0 += sy;
                }
            }
        }

        private static void DrawPoint(Color32[] pixels, int centerX, int centerY, Color32 color)
        {
            for (int y = centerY - 2; y <= centerY + 2; y++)
            for (int x = centerX - 2; x <= centerX + 2; x++)
            {
                SetPixel(pixels, x, y, color);
            }
        }

        private static void SetPixel(Color32[] pixels, int x, int y, Color32 color)
        {
            if (x >= 0 && x < Width && y >= 0 && y < Height)
            {
                pixels[y * Width + x] = color;
            }
        }
    }
}
