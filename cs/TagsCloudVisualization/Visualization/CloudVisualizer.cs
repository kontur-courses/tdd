using SixLabors.Fonts;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.Drawing.Processing;
using SixLabors.ImageSharp.PixelFormats;
using SixLabors.ImageSharp.Processing;

namespace TagsCloudVisualization.Visualization;

public static class CloudVisualizer
{
    public static void SaveImage(IReadOnlyList<System.Drawing.Rectangle>? rectangles, string path)
    {
        if (rectangles is null || rectangles.Count == 0)
        {
            SaveNoRectanglesImage(path);
            return;
        }

        var minX = rectangles.Min(r => r.Left);
        var minY = rectangles.Min(r => r.Top);
        var width = rectangles.Max(r => r.Right) - minX;
        var height = rectangles.Max(r => r.Bottom) - minY;

        using var image = new Image<Rgba32>(width + 1, height + 1);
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

    private static void SaveNoRectanglesImage(string path)
    {
        const string text = "No rectangles";
        const int padding = 20;

        var font = SystemFonts.CreateFont("Arial", 24);
        var options = new RichTextOptions(font);

        var bounds = TextMeasurer.MeasureBounds(text, options);

        var width = (int)Math.Ceiling(bounds.Width) + padding * 2;
        var height = (int)Math.Ceiling(bounds.Height) + padding * 2;

        using var image = new Image<Rgba32>(
            width, height, Color.White.ToPixel<Rgba32>());

        options.Origin = new PointF(
            padding - bounds.X,
            padding - bounds.Y);

        image.Mutate(context => context.Paint(canvas =>
        {
            canvas.DrawText(
                options,
                text,
                Brushes.Solid(Color.Black),
                pen: null);
        }));

        image.Save(path);
    }
}
