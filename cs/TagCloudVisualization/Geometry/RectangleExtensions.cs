using System.Drawing;

namespace TagCloudVisualization.Geometry;

public static class RectangleExtensions
{
    public static PointF GetCenter(this Rectangle rectangle) =>
        new(rectangle.Left + rectangle.Width / 2f, rectangle.Top + rectangle.Height / 2f);
    
    public static Rectangle GetBounds(this IEnumerable<Rectangle> rectangles)
    {
        var list = rectangles as IReadOnlyCollection<Rectangle> ?? rectangles.ToList();
        if (list.Count == 0)
            throw new ArgumentException("Collection must not be empty", nameof(rectangles));

        var left = list.Min(r => r.Left);
        var top = list.Min(r => r.Top);
        var right = list.Max(r => r.Right);
        var bottom = list.Max(r => r.Bottom);
        return new Rectangle(left, top, right - left, bottom - top);
    }
}
