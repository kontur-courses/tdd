using System.Drawing;

namespace TagsCloudVisualization;

public static class RectangleExtensions
{
    public static Point GetCenter(this Rectangle rect) => 
        new Point(rect.X + rect.Width / 2, rect.Y + rect.Height / 2);
    
    
    public static Rectangle GetBoundingRectangle(this IReadOnlyList<Rectangle> rectangles)
    {
        var leftX = rectangles.Min(r => r.X);
        var rightX = rectangles.Max(r => r.X + r.Width);
        var topY = rectangles.Min(r => r.Y);
        var bottomY = rectangles.Max(r => r.Y + r.Height);
        return new Rectangle(new Point(leftX, topY), new Size(rightX - leftX, bottomY - topY));
    }
}