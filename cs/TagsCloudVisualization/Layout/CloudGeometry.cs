using System.Drawing;

namespace TagsCloudVisualization.Layout;

public static class CloudGeometry
{
    public static Rectangle GetBoundingBox(IReadOnlyCollection<Rectangle> rectangles)
    {
        ArgumentNullException.ThrowIfNull(rectangles);

        if (rectangles.Count == 0)
        {
            return Rectangle.Empty;
        }

        var minX = int.MaxValue;
        var minY = int.MaxValue;
        var maxX = int.MinValue;
        var maxY = int.MinValue;

        foreach (var rectangle in rectangles)
        {
            minX = Math.Min(minX, rectangle.Left);
            minY = Math.Min(minY, rectangle.Top);
            maxX = Math.Max(maxX, rectangle.Right);
            maxY = Math.Max(maxY, rectangle.Bottom);
        }

        return Rectangle.FromLTRB(minX, minY, maxX, maxY);
    }

    public static double GetEnclosingRadius(IReadOnlyCollection<Rectangle> rectangles, Point center)
    {
        ArgumentNullException.ThrowIfNull(rectangles);

        if (rectangles.Count == 0)
        {
            return 0;
        }

        var maxDistanceSquared = 0.0;
        foreach (var rectangle in rectangles)
        {
            maxDistanceSquared = Math.Max(maxDistanceSquared, DistanceSquared(rectangle.Left, rectangle.Top, center));
            maxDistanceSquared = Math.Max(maxDistanceSquared, DistanceSquared(rectangle.Right, rectangle.Top, center));
            maxDistanceSquared = Math.Max(maxDistanceSquared, DistanceSquared(rectangle.Left, rectangle.Bottom, center));
            maxDistanceSquared = Math.Max(maxDistanceSquared, DistanceSquared(rectangle.Right, rectangle.Bottom, center));
        }

        return Math.Sqrt(maxDistanceSquared);
    }

    public static double GetCirclePackingDensity(IReadOnlyCollection<Rectangle> rectangles, Point center)
    {
        ArgumentNullException.ThrowIfNull(rectangles);

        if (rectangles.Count == 0)
        {
            return 0;
        }

        var enclosingRadius = GetEnclosingRadius(rectangles, center);
        if (enclosingRadius <= 0)
        {
            return 0;
        }

        var totalArea = rectangles.Sum(r => (double)r.Width * r.Height);
        var enclosingCircleArea = Math.PI * enclosingRadius * enclosingRadius;
        return totalArea / enclosingCircleArea;
    }

    public static double GetAspectRatio(Rectangle boundingBox)
    {
        if (boundingBox.Width <= 0 || boundingBox.Height <= 0)
        {
            return 0;
        }

        return (double)Math.Min(boundingBox.Width, boundingBox.Height)
               / Math.Max(boundingBox.Width, boundingBox.Height);
    }

    public static double Distance(PointF a, PointF b)
    {
        double dx = a.X - b.X;
        double dy = a.Y - b.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    private static double DistanceSquared(int x, int y, Point center)
    {
        double dx = x - center.X;
        double dy = y - center.Y;
        return dx * dx + dy * dy;
    }
}
