using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization;

public static class CloudRenderer
{
    public static void RenderPng(IReadOnlyList<Rectangle> rectangles, string path)
    {
        const int padding = 20;

        var leftBorder = rectangles.Count == 0 ? 0 : rectangles.Min(rectangle => rectangle.Left);
        var topBorder = rectangles.Count == 0 ? 0 : rectangles.Min(rectangle => rectangle.Top);
        var rightBorder = rectangles.Count == 0 ? 0 : rectangles.Max(rectangle => rectangle.Right);
        var bottomBorder = rectangles.Count == 0 ? 0 : rectangles.Max(rectangle => rectangle.Bottom);

        var bitmapWidth = rightBorder - leftBorder + (2 * padding);
        var bitmapHeight = bottomBorder - topBorder + (2 * padding);
        
        using var bitmap = new Bitmap(bitmapWidth, bitmapHeight);
        using var graphics = Graphics.FromImage(bitmap);

        graphics.Clear(Color.White);

        foreach (var rectangle in rectangles)
        {
            var x = rectangle.X - leftBorder + padding;
            var y = rectangle.Y - topBorder + padding;

            graphics.FillRectangle(Brushes.Chartreuse, x, y, rectangle.Width, rectangle.Height);
        }
        bitmap.Save(path, ImageFormat.Png);
    }
}
