using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization;

public class CloudRenderer
{
    private readonly int padding = 20;

    public void Save(List<Rectangle> rectangles, string path)
    {
        var bounds = GetBounds(rectangles);
        var width = bounds.Width + padding * 2;
        var height = bounds.Height + padding * 2;

        var picture = new Bitmap(width, height);
        var graphics = Graphics.FromImage(picture);

        graphics.TranslateTransform(padding - bounds.Left, padding - bounds.Top);
        graphics.Clear(Color.White);

        foreach (var rectangle in rectangles)
        {
            graphics.DrawRectangle(Pens.Black, rectangle);
        }

        picture.Save(path, ImageFormat.Png);
    }

    private Rectangle GetBounds(IReadOnlyList<Rectangle> rectangles)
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