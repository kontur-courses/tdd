using System.Drawing;

namespace TagsCloudVisualization;

public static class MathHelper
{
    public static Rectangle GetCloudBounds(IReadOnlyList<Rectangle> rectangles)
    {
        var minX = rectangles.Min(r => r.Left);
        var minY = rectangles.Min(r => r.Top);
        var maxX = rectangles.Max(r => r.Right);
        var maxY = rectangles.Max(r => r.Bottom);

        return Rectangle.FromLTRB(minX, minY, maxX, maxY);
    }

    public static List<Point> GetRectangleCorners(IReadOnlyList<Rectangle> rectangles)
    {
        return rectangles
            .SelectMany(r => new[]
            {
                new Point(r.Left, r.Top),
                new Point(r.Right, r.Top),
                new Point(r.Right, r.Bottom),
                new Point(r.Left, r.Bottom)
            })
            .Distinct()
            .ToList();
    }

    public static List<Point> GetConvexHull(List<Point> points)
    {
        var sortedPoints = points
            .Distinct()
            .OrderBy(p => p.X)
            .ThenBy(p => p.Y)
            .ToList();

        if (sortedPoints.Count <= 1)
            return sortedPoints;

        var lower = new List<Point>();

        foreach (var point in sortedPoints)
        {
            while (lower.Count >= 2 && Cross(lower[^2], lower[^1], point) <= 0)
            {
                lower.RemoveAt(lower.Count - 1);
            }
            lower.Add(point);
        }

        var upper = new List<Point>();

        foreach (var point in sortedPoints.ReverseWithoutAllocation())
        {
            while (upper.Count >= 2 && Cross(upper[^2], upper[^1], point) <= 0)
            {
                upper.RemoveAt(upper.Count - 1);
            }
            upper.Add(point);
        }

        lower.RemoveAt(lower.Count - 1);
        upper.RemoveAt(upper.Count - 1);

        return lower.Concat(upper).ToList();
    }

    public static double CalculatePolygonArea(List<Point> polygon)
    {
        double area = 0;

        for (var i = 0; i < polygon.Count; i++)
        {
            var current = polygon[i];
            var next = polygon[(i + 1) % polygon.Count];

            area += (double)current.X * next.Y - (double)next.X * current.Y;
        }

        return Math.Abs(area) / 2;
    }

    public static double CalculatePolygonPerimeter(List<Point> polygon)
    {
        double perimeter = 0;

        for (var i = 0; i < polygon.Count; i++)
        {
            var current = polygon[i];
            var next = polygon[(i + 1) % polygon.Count];

            var dx = next.X - current.X;
            var dy = next.Y - current.Y;

            perimeter += Math.Sqrt((double)dx * dx + (double)dy * dy);
        }

        return perimeter;
    }

    public static double GetCloudRadius(IReadOnlyList<Rectangle> rectangles, Point center)
    {
        var distances = new List<double>();

        foreach (var corner in GetRectangleCorners(rectangles))
        {
            var dx = (double)corner.X - center.X;
            var dy = (double)corner.Y - center.Y;
            distances.Add(Math.Sqrt(dx * dx + dy * dy));
        }

        distances.Sort();
        //Не будем учитывать примерно 2 процента, так как краевой многоугольник выпирает и добавляет ненужное пространство
        var index = (int)(distances.Count * 0.98);
        return distances[Math.Min(index, distances.Count - 1)];
    }
    private static double Cross(Point origin, Point a, Point b)
    {
        return (double)(a.X - origin.X) * (b.Y - origin.Y)
             - (double)(a.Y - origin.Y) * (b.X - origin.X);
    }
}