using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;


namespace TagsCloudVisualization.Visualization
{
    public class ImageCloudRenderer : ICloudRenderer
    {
        private readonly Color[] palette;

        public ImageCloudRenderer(Color[] palette)
        {
            if (palette is null || palette.Length == 0)
                throw new ArgumentException("Palette must have one or more colors");

            this.palette = palette;
        }

        public ImageCloudRenderer()
        {
            this.palette = new[]
            {
                Color.Blue,
                Color.Red,
                Color.Green,
                Color.Orange,
                Color.PapayaWhip,
            };
        }

        public void Render(List<RectangleF> rectangles, RenderSettings settings, string outputPath)
        {
            if (rectangles is null) 
                throw new ArgumentNullException("Rectangles mustn't be null");
            if (settings is null) 
                throw new ArgumentNullException("Settings mustn't be null");
            if (string.IsNullOrWhiteSpace(outputPath))
                throw new ArgumentException("OutputPath must be non-empty");
            if (rectangles.Count == 0)
                throw new ArgumentException("Cannot render an empty layout");

            var minX = rectangles.Min(r => r.Left);
            var minY = rectangles.Min(r => r.Top);
            var maxX = rectangles.Max(r => r.Right);
            var maxY = rectangles.Max(r => r.Bottom);

            var imageWidth = settings.ImageWidth
                             ?? (int)MathF.Ceiling(maxX - minX) + 2 * settings.Padding;
            var imageHeight = settings.ImageHeight
                              ?? (int)MathF.Ceiling(maxY - minY) + 2 * settings.Padding;

            if (imageWidth <= 0 || imageHeight <= 0)
                throw new ArgumentException("Computed image size must be positive");

            var image = new Image<Rgba32>(imageWidth, imageHeight);
            var random = new Random(settings.ColorSeed);

            image.Mutate(ctx => ctx.Paint(canvas =>
            {
                canvas.Clear(Brushes.Solid(settings.BackgroundColor));

                foreach (var rectangle in rectangles)
                {
                    var x = rectangle.X - minX + settings.Padding;
                    var y = rectangle.Y - minY + settings.Padding;

                    var imgRect = new Rectangle(
                        (int)MathF.Round(x),
                        (int)MathF.Round(y),
                        (int)MathF.Round(rectangle.Width),
                        (int)MathF.Round(rectangle.Height));

                    canvas.Fill(Brushes.Solid(PickColor(random)), imgRect);
                }
            }));

            var directory = System.IO.Path.GetDirectoryName(outputPath);
            if (!string.IsNullOrEmpty(directory))
                Directory.CreateDirectory(directory);

            image.SaveAsPng(outputPath);
        }

        private Color PickColor(Random random) =>
            palette[random.Next(palette.Length)];
    }
}