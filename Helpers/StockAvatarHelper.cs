using SkiaSharp;
using System.Collections.Concurrent;

namespace maui.Helpers
{
    public static class StockAvatarHelper
    {
        // Cache to avoid regenerating avatars
        private static readonly ConcurrentDictionary<string, ImageSource> _avatarCache = new();

        // Material Design color palette
        private static readonly SKColor[] ColorPalette = new[]
        {
            SKColor.Parse("#F44336"), // Red
            SKColor.Parse("#E91E63"), // Pink
            SKColor.Parse("#9C27B0"), // Purple
            SKColor.Parse("#673AB7"), // Deep Purple
            SKColor.Parse("#3F51B5"), // Indigo
            SKColor.Parse("#2196F3"), // Blue
            SKColor.Parse("#00BCD4"), // Cyan
            SKColor.Parse("#009688"), // Teal
            SKColor.Parse("#4CAF50"), // Green
            SKColor.Parse("#FF9800")  // Orange
        };

        /// <summary>
        /// Generates a circular avatar with the first letter of the stock symbol
        /// </summary>
        /// <param name="symbol">Stock symbol (e.g., "AAPL")</param>
        /// <param name="size">Size in pixels (default: 40)</param>
        /// <returns>ImageSource for XAML binding</returns>
        public static ImageSource GenerateAvatar(string symbol, int size = 40)
        {
            if (string.IsNullOrWhiteSpace(symbol))
                return null;

            // Create cache key with symbol and size
            var cacheKey = $"{symbol.ToUpperInvariant()}_{size}";

            // Return cached version if exists
            if (_avatarCache.TryGetValue(cacheKey, out var cachedAvatar))
                return cachedAvatar;

            // Generate new avatar
            var avatar = CreateAvatarImage(symbol, size);
            _avatarCache.TryAdd(cacheKey, avatar);
            return avatar;
        }

        private static ImageSource CreateAvatarImage(string symbol, int size)
        {
            // Get first letter
            var letter = symbol[0].ToString().ToUpperInvariant();

            // Select color based on symbol hash (consistent color for same symbol)
            var colorIndex = Math.Abs(symbol.GetHashCode()) % ColorPalette.Length;
            var backgroundColor = ColorPalette[colorIndex];

            // Create bitmap
            using var surface = SKSurface.Create(new SKImageInfo(size, size));
            var canvas = surface.Canvas;
            canvas.Clear(SKColors.Transparent);

            // Draw circle background
            using (var paint = new SKPaint
            {
                Color = backgroundColor,
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            })
            {
                var radius = size / 2f;
                canvas.DrawCircle(radius, radius, radius, paint);
            }

            // Draw letter
            using (var textPaint = new SKPaint
            {
                Color = SKColors.White,
                IsAntialias = true,
                TextSize = size * 0.5f, // Letter takes up 50% of circle
                TextAlign = SKTextAlign.Center,
                Typeface = SKTypeface.FromFamilyName("Arial", SKFontStyle.Bold)
            })
            {
                // Center text vertically and horizontally
                var textBounds = new SKRect();
                textPaint.MeasureText(letter, ref textBounds);
                var x = size / 2f;
                var y = size / 2f - textBounds.MidY;
                canvas.DrawText(letter, x, y, textPaint);
            }

            // Convert to ImageSource
            using var image = surface.Snapshot();
            using var data = image.Encode(SKEncodedImageFormat.Png, 100);
            var stream = new MemoryStream(data.ToArray());
            return ImageSource.FromStream(() => stream);
        }

        /// <summary>
        /// Clears the avatar cache (useful for memory management)
        /// </summary>
        public static void ClearCache()
        {
            _avatarCache.Clear();
        }
    }
}
