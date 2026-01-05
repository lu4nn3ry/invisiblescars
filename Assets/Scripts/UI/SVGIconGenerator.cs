using UnityEngine;
using UnityEngine.UI;

namespace InvisibleScars.UI
{
    /// <summary>
    /// SVG Icon Generator - Cria ícones vetoriais escaláveis
    /// Performance otimizada com cache de sprites
    /// </summary>
    public static class SVGIconGenerator
    {
        private static readonly System.Collections.Generic.Dictionary<string, Sprite> iconCache 
            = new System.Collections.Generic.Dictionary<string, Sprite>();

        public enum IconType
        {
            Attack,      // Crosshair/Mira
            Zoom,        // Lupa
            Reload,      // Seta circular
            Interact,    // Mão
            Jump,        // Seta para cima
            Sprint,      // Raio/Flash
            Crouch,      // Seta para baixo
            Inventory    // Mochila
        }

        /// <summary>
        /// Gera ou retorna sprite do cache
        /// </summary>
        public static Sprite GetIcon(IconType iconType, int resolution = 256)
        {
            string cacheKey = $"{iconType}_{resolution}";
            
            if (iconCache.ContainsKey(cacheKey))
                return iconCache[cacheKey];

            Sprite sprite = GenerateIcon(iconType, resolution);
            iconCache[cacheKey] = sprite;
            return sprite;
        }

        static Sprite GenerateIcon(IconType iconType, int resolution)
        {
            Texture2D tex = new Texture2D(resolution, resolution, TextureFormat.RGBA32, false);
            tex.filterMode = FilterMode.Bilinear;
            tex.wrapMode = TextureWrapMode.Clamp;

            Color[] pixels = new Color[resolution * resolution];
            
            // Clear to transparent
            for (int i = 0; i < pixels.Length; i++)
                pixels[i] = Color.clear;

            // Draw icon based on type
            switch (iconType)
            {
                case IconType.Attack:
                    DrawCrosshair(pixels, resolution);
                    break;
                case IconType.Zoom:
                    DrawMagnifier(pixels, resolution);
                    break;
                case IconType.Reload:
                    DrawCircularArrow(pixels, resolution);
                    break;
                case IconType.Interact:
                    DrawHand(pixels, resolution);
                    break;
                case IconType.Jump:
                    DrawArrowUp(pixels, resolution);
                    break;
                case IconType.Sprint:
                    DrawLightning(pixels, resolution);
                    break;
                case IconType.Crouch:
                    DrawArrowDown(pixels, resolution);
                    break;
                case IconType.Inventory:
                    DrawBackpack(pixels, resolution);
                    break;
            }

            tex.SetPixels(pixels);
            tex.Apply();

            return Sprite.Create(tex, new Rect(0, 0, resolution, resolution), 
                new Vector2(0.5f, 0.5f), resolution / 2f);
        }

        static void DrawCrosshair(Color[] pixels, int res)
        {
            int center = res / 2;
            int thickness = Mathf.Max(2, res / 32);
            int length = res / 3;
            int gap = res / 8;

            Color white = Color.white;

            // Horizontal line
            for (int x = center - length; x <= center + length; x++)
            {
                if (Mathf.Abs(x - center) < gap) continue;
                for (int t = -thickness; t <= thickness; t++)
                    SetPixelSafe(pixels, res, x, center + t, white);
            }

            // Vertical line
            for (int y = center - length; y <= center + length; y++)
            {
                if (Mathf.Abs(y - center) < gap) continue;
                for (int t = -thickness; t <= thickness; t++)
                    SetPixelSafe(pixels, res, center + t, y, white);
            }

            // Center dot
            DrawCircle(pixels, res, center, center, gap / 2, white, true);
        }

        static void DrawMagnifier(Color[] pixels, int res)
        {
            int center = res / 2;
            int radius = res / 3;
            int thickness = Mathf.Max(2, res / 24);
            
            Color white = Color.white;

            // Lens circle
            DrawCircle(pixels, res, center - res / 10, center + res / 10, radius, white, false, thickness);

            // Handle
            int handleStartX = center + radius / 2;
            int handleStartY = center - radius / 2;
            int handleEndX = center + radius + res / 6;
            int handleEndY = center - radius - res / 6;
            DrawLine(pixels, res, handleStartX, handleStartY, handleEndX, handleEndY, thickness, white);
        }

        static void DrawCircularArrow(Color[] pixels, int res)
        {
            int center = res / 2;
            int radius = res / 3;
            int thickness = Mathf.Max(2, res / 24);
            
            Color white = Color.white;

            // Draw arc (270 degrees)
            int numPoints = 100;
            for (int i = 0; i < numPoints * 0.75f; i++)
            {
                float angle = (i / (float)numPoints) * Mathf.PI * 2f;
                int x = center + Mathf.RoundToInt(Mathf.Cos(angle) * radius);
                int y = center + Mathf.RoundToInt(Mathf.Sin(angle) * radius);
                
                for (int t = -thickness; t <= thickness; t++)
                {
                    SetPixelSafe(pixels, res, x + t, y, white);
                    SetPixelSafe(pixels, res, x, y + t, white);
                }
            }

            // Arrow head
            int arrowX = center + radius;
            int arrowY = center;
            int arrowSize = res / 8;
            DrawLine(pixels, res, arrowX, arrowY, arrowX - arrowSize, arrowY + arrowSize, thickness, white);
            DrawLine(pixels, res, arrowX, arrowY, arrowX - arrowSize, arrowY - arrowSize, thickness, white);
        }

        static void DrawHand(Color[] pixels, int res)
        {
            int center = res / 2;
            int thickness = Mathf.Max(2, res / 20);
            
            Color white = Color.white;

            // Palm (circle)
            DrawCircle(pixels, res, center, center, res / 5, white, true);

            // Fingers
            int fingerLength = res / 4;
            int fingerSpacing = res / 8;
            
            for (int i = -1; i <= 1; i++)
            {
                int startX = center + i * fingerSpacing;
                int startY = center;
                int endY = center + fingerLength;
                DrawLine(pixels, res, startX, startY, startX, endY, thickness, white);
            }
        }

        static void DrawArrowUp(Color[] pixels, int res)
        {
            int center = res / 2;
            int thickness = Mathf.Max(2, res / 20);
            int arrowHeight = res / 2;
            int arrowWidth = res / 3;
            
            Color white = Color.white;

            // Shaft
            DrawLine(pixels, res, center, center - arrowHeight / 4, center, center + arrowHeight / 4, thickness * 2, white);

            // Arrow head
            int tipY = center + arrowHeight / 2;
            DrawLine(pixels, res, center, tipY, center - arrowWidth / 2, tipY - arrowWidth / 2, thickness * 2, white);
            DrawLine(pixels, res, center, tipY, center + arrowWidth / 2, tipY - arrowWidth / 2, thickness * 2, white);
        }

        static void DrawArrowDown(Color[] pixels, int res)
        {
            int center = res / 2;
            int thickness = Mathf.Max(2, res / 20);
            int arrowHeight = res / 2;
            int arrowWidth = res / 3;
            
            Color white = Color.white;

            // Shaft
            DrawLine(pixels, res, center, center - arrowHeight / 4, center, center + arrowHeight / 4, thickness * 2, white);

            // Arrow head (pointing down)
            int tipY = center - arrowHeight / 2;
            DrawLine(pixels, res, center, tipY, center - arrowWidth / 2, tipY + arrowWidth / 2, thickness * 2, white);
            DrawLine(pixels, res, center, tipY, center + arrowWidth / 2, tipY + arrowWidth / 2, thickness * 2, white);
        }

        static void DrawLightning(Color[] pixels, int res)
        {
            int center = res / 2;
            int thickness = Mathf.Max(2, res / 24);
            
            Color white = Color.white;

            // Lightning bolt zigzag
            int[] xPoints = {
                center + res / 8,
                center - res / 8,
                center,
                center - res / 6,
                center + res / 6
            };
            
            int[] yPoints = {
                center + res / 3,
                center + res / 8,
                center,
                center - res / 8,
                center - res / 3
            };

            for (int i = 0; i < xPoints.Length - 1; i++)
            {
                DrawLine(pixels, res, xPoints[i], yPoints[i], xPoints[i + 1], yPoints[i + 1], thickness * 2, white);
            }
        }

        static void DrawBackpack(Color[] pixels, int res)
        {
            int center = res / 2;
            int thickness = Mathf.Max(2, res / 24);
            
            Color white = Color.white;

            // Main body (rectangle)
            int width = res / 2;
            int height = res / 2;
            DrawRect(pixels, res, center - width / 2, center - height / 3, width, height, thickness, white);

            // Top flap
            DrawLine(pixels, res, center - width / 2, center + height / 3, center + width / 2, center + height / 3, thickness * 2, white);

            // Straps
            DrawLine(pixels, res, center - width / 4, center + height / 2, center - width / 4, center + height / 3, thickness, white);
            DrawLine(pixels, res, center + width / 4, center + height / 2, center + width / 4, center + height / 3, thickness, white);
        }

        // Helper methods
        static void SetPixelSafe(Color[] pixels, int res, int x, int y, Color color)
        {
            if (x >= 0 && x < res && y >= 0 && y < res)
                pixels[y * res + x] = color;
        }

        static void DrawCircle(Color[] pixels, int res, int centerX, int centerY, int radius, Color color, bool fill, int thickness = 1)
        {
            for (int y = -radius; y <= radius; y++)
            {
                for (int x = -radius; x <= radius; x++)
                {
                    float dist = Mathf.Sqrt(x * x + y * y);
                    
                    if (fill)
                    {
                        if (dist <= radius)
                            SetPixelSafe(pixels, res, centerX + x, centerY + y, color);
                    }
                    else
                    {
                        if (dist >= radius - thickness && dist <= radius + thickness)
                            SetPixelSafe(pixels, res, centerX + x, centerY + y, color);
                    }
                }
            }
        }

        static void DrawLine(Color[] pixels, int res, int x0, int y0, int x1, int y1, int thickness, Color color)
        {
            // Bresenham's line algorithm with thickness
            int dx = Mathf.Abs(x1 - x0);
            int dy = Mathf.Abs(y1 - y0);
            int sx = x0 < x1 ? 1 : -1;
            int sy = y0 < y1 ? 1 : -1;
            int err = dx - dy;

            while (true)
            {
                // Draw thick point
                for (int tx = -thickness; tx <= thickness; tx++)
                {
                    for (int ty = -thickness; ty <= thickness; ty++)
                    {
                        if (tx * tx + ty * ty <= thickness * thickness)
                            SetPixelSafe(pixels, res, x0 + tx, y0 + ty, color);
                    }
                }

                if (x0 == x1 && y0 == y1) break;
                
                int e2 = 2 * err;
                if (e2 > -dy)
                {
                    err -= dy;
                    x0 += sx;
                }
                if (e2 < dx)
                {
                    err += dx;
                    y0 += sy;
                }
            }
        }

        static void DrawRect(Color[] pixels, int res, int x, int y, int width, int height, int thickness, Color color)
        {
            // Top
            DrawLine(pixels, res, x, y + height, x + width, y + height, thickness, color);
            // Bottom
            DrawLine(pixels, res, x, y, x + width, y, thickness, color);
            // Left
            DrawLine(pixels, res, x, y, x, y + height, thickness, color);
            // Right
            DrawLine(pixels, res, x + width, y, x + width, y + height, thickness, color);
        }

        /// <summary>
        /// Limpa o cache de ícones (útil para liberar memória)
        /// </summary>
        public static void ClearCache()
        {
            foreach (var sprite in iconCache.Values)
            {
                if (sprite != null && sprite.texture != null)
                    Object.Destroy(sprite.texture);
            }
            iconCache.Clear();
        }
    }
}
