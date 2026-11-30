using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace TagsCloudVisualization.Tests;

public static class CloudMeasurements
{
    public static double GetDensity(this IReadOnlyCollection<Rectangle> rectangles, Point center)
    {
        var rectanglesArea = rectangles.Sum(rectangle => (double)rectangle.Width * rectangle.Height);

        var circleRadius = rectangles.SelectMany(GetCorners)
            .Max(corner => GetDistance(corner, center));
        return rectanglesArea / (Math.PI * circleRadius * circleRadius);
    }

    public static IReadOnlyList<double> GetRadiiInEvenlySpacedDirections(
        this IReadOnlyCollection<Rectangle> rectangles,
        Point center,
        int directionsCount)
    {
        return Enumerable.Range(0, directionsCount)
            .Select(directionIndex => 2 * Math.PI * directionIndex / directionsCount)
            .Select(angle => GetRadiusInDirection(rectangles, center, angle))
            .ToList();
    }

    public static bool IsAdjacentTo(this Rectangle rectangle, Rectangle other)
    {
        return Rectangle.Inflate(rectangle, 1, 1).IntersectsWith(other);
    }

    private static double GetRadiusInDirection(IEnumerable<Rectangle> rectangles, Point center,
        double angle)
    {
        var (cos, sin) = (Math.Cos(angle), Math.Sin(angle));
        return rectangles
            .SelectMany(GetCorners)
            .Max(corner => (corner.X - center.X) * cos + (corner.Y - center.Y) * sin);
    }

    private static double GetDistance(Point point, Point other)
    {
        var dx = point.X - other.X;

        var dy = point.Y - other.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }

    private static IEnumerable<Point> GetCorners(Rectangle rectangle)
    {
        return
        [
            new(rectangle.Left, rectangle.Top),
            new(rectangle.Right, rectangle.Top),
            new(rectangle.Left, rectangle.Bottom),
            new(rectangle.Right, rectangle.Bottom)
        ];
    }
}
