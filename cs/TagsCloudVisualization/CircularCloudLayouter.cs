using System.Drawing;

namespace TagsCloudVisualization;

public class CircularCloudLayouter(Point center)
{
    private readonly List<Rectangle> rectangles = [];

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rectangleSize), "Both sides must be positive.");
        }

        var left = center.X - rectangleSize.Width / 2;
        var top = center.Y - rectangleSize.Height / 2;
        var step = Math.Max(1.0, Math.Min(rectangleSize.Width, rectangleSize.Height) / 8.0);
        var angle = 0.0;
        while (true)
        {
            var radius = step * angle / Math.Tau;
            var (sin, cos) = Math.SinCos(angle);
            var x = left + (int)Math.Round(radius * cos);
            var y = top + (int)Math.Round(radius * sin);
            var candidate = new Rectangle(new Point(x, y), rectangleSize);
            if (IsFree(candidate))
            {
                rectangles.Add(candidate);
                return candidate;
            }

            angle += step / (radius + step);
        }
    }

    private bool IsFree(Rectangle candidate)
    {
        foreach (var rectangle in rectangles)
        {
            if (rectangle.IntersectsWith(candidate))
            {
                return false;
            }
        }

        return true;
    }
}