using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization;

public class CloudRenderer
{
    private const int Padding = 20;

    public void Save(List<Rectangle> rectangles, string path)
    {
        var bounds = GetBounds(rectangles);
        var width = bounds.Width + Padding * 2;
        var height = bounds.Height + Padding * 2;

        using var picture = new Bitmap(width, height);
        using var graphics = Graphics.FromImage(picture);

        graphics.TranslateTransform(Padding - bounds.Left, Padding - bounds.Top);
        graphics.Clear(Color.White);

        foreach (var rectangle in rectangles)
        {
            graphics.DrawRectangle(Pens.Black, rectangle);
        }

        picture.Save(path, ImageFormat.Png);
    }

    private static Rectangle GetBounds(IReadOnlyList<Rectangle> rectangles)
    {
        if (rectangles.Count == 0)
            return Rectangle.Empty;

        var left = rectangles.Min(r => r.Left);
        var top = rectangles.Min(r => r.Top);
        var right = rectangles.Max(r => r.Right);
        var bottom = rectangles.Max(r => r.Bottom);

        return new Rectangle(left, top, right - left, bottom - top);
    }
}