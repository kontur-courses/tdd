using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace TagsCloudVisualization.Visualization;

public static class CloudVisualizer
{
    public static void SaveImage(IReadOnlyList<System.Drawing.Rectangle>? rectangles, string path,
        Color backgroundColor = default, Color rectangleColor = default)
    {
        if (rectangles is null || rectangles.Count == 0)
        {
            using var emptyImage = new Image<Rgba32>(1, 1, backgroundColor.ToPixel<Rgba32>());
            emptyImage.Save(path);
            return;
        }

        var minX = rectangles.Min(r => r.Left);
        var minY = rectangles.Min(r => r.Top);
        var width = rectangles.Max(r => r.Right) - minX;
        var height = rectangles.Max(r => r.Bottom) - minY;

        using var image = new Image<Rgba32>(
            width + 1, height + 1, backgroundColor.ToPixel<Rgba32>());
        var outline = Pens.Solid(Color.Black, 1);

        var brush = Brushes.Solid(Color.LightBlue);

        image.Mutate(context => context.Paint(canvas =>
        {
            foreach (var rect in rectangles)
            {
                var bounds = new Rectangle(
                    rect.X - minX,
                    rect.Y - minY,
                    rect.Width,
                    rect.Height);

                canvas.Fill(brush, bounds);
                canvas.Draw(outline, bounds);
            }
        }));

        image.Save(path);
    }
}
