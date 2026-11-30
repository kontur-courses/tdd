using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace TagsCloudVisualization;

public class CircularCloudLayouter
{
    // Радиус спирали увеличивается на половину большей стороны за один оборот, подобрано эмпирически
    private const double SpiralPitchFactor = 0.5;

    private readonly Point center;
    private readonly List<Rectangle> rectangles = new();

    public CircularCloudLayouter(Point center)
    {
        this.center = center;
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rectangleSize),
                rectangleSize,
                "Rectangle dimensions must be positive.");
        }

        if (rectangles.Count == 0)
        {
            if (!TryCreateCenteredRectangle(center, rectangleSize, out var centeredRectangle))
            {
                throw new ArgumentException(
                    "The rectangle cannot be represented at the specified center",
                    nameof(rectangleSize));
            }

            rectangles.Add(centeredRectangle);
            return centeredRectangle;
        }

        var rectangle = FindAvailableRectangle(rectangleSize);
        rectangles.Add(rectangle);

        return rectangle;
    }

    private static bool TryCreateCenteredRectangle(Point rectangleCenter, Size size, out Rectangle rectangle)
    {
        var x = (long)rectangleCenter.X - size.Width / 2;
        var y = (long)rectangleCenter.Y - size.Height / 2;
        var right = x + size.Width;
        var bottom = y + size.Height;

        if (x < int.MinValue || x > int.MaxValue ||
            y < int.MinValue || y > int.MaxValue ||
            right > int.MaxValue || bottom > int.MaxValue)
        {
            rectangle = Rectangle.Empty;
            return false;
        }

        rectangle = new Rectangle((int)x, (int)y, size.Width, size.Height);
        return true;
    }

    private static bool TryOffsetRectangle(Rectangle rectangle, int offsetX, int offsetY, out Rectangle shiftedRectangle)
    {
        var x = (long)rectangle.X + offsetX;
        var y = (long)rectangle.Y + offsetY;
        var right = x + rectangle.Width;
        var bottom = y + rectangle.Height;

        if (x < int.MinValue || x > int.MaxValue ||
            y < int.MinValue || y > int.MaxValue ||
            right > int.MaxValue || bottom > int.MaxValue)
        {
            shiftedRectangle = Rectangle.Empty;
            return false;
        }

        shiftedRectangle = new Rectangle(
            (int)x,
            (int)y,
            rectangle.Width,
            rectangle.Height);

        return true;
    }

    private bool OverlapsPlacedRectangle(Rectangle candidate)
    {
        return rectangles.Any(rectangle => rectangle.IntersectsWith(candidate));
    }

    private Rectangle FindAvailableRectangle(Size rectangleSize)
    {
        var spiralPitch = Math.Max(
            rectangleSize.Width,
            rectangleSize.Height) * SpiralPitchFactor;

        var maximumSearchRadius = GetMaximumSearchRadius(rectangleSize);

        foreach (var candidateCenter in ArchimedeanSpiral.GeneratePoints(
                     center,
                     spiralPitch,
                     maximumSearchRadius))
        {
            if (!TryCreateCenteredRectangle(candidateCenter, rectangleSize, out var candidate))
                continue;

            if (OverlapsPlacedRectangle(candidate))
                continue;

            return MoveTowardsCenter(candidate);
        }

        throw new InvalidOperationException("The spiral could not find a representable position for the rectangle");
    }

    private double GetMaximumSearchRadius(Size rectangleSize)
    {
        var candidateHalfDiagonal = Math.Sqrt(
            (double)rectangleSize.Width * rectangleSize.Width +
            (double)rectangleSize.Height * rectangleSize.Height) / 2;

        return GetFarthestPlacedCornerDistance() + candidateHalfDiagonal + 2;
    }

    private double GetFarthestPlacedCornerDistance()
    {
        var farthestDistanceSquared = 0.0;

        foreach (var rectangle in rectangles)
        {
            var right = (long)rectangle.X + rectangle.Width;
            var bottom = (long)rectangle.Y + rectangle.Height;

            var farthestXDistance = Math.Max(
                Math.Abs((double)rectangle.X - center.X),
                Math.Abs((double)right - center.X));

            var farthestYDistance = Math.Max(
                Math.Abs((double)rectangle.Y - center.Y),
                Math.Abs((double)bottom - center.Y));

            var distanceSquared =
                farthestXDistance * farthestXDistance +
                farthestYDistance * farthestYDistance;

            farthestDistanceSquared = Math.Max(
                farthestDistanceSquared,
                distanceSquared);
        }

        return Math.Sqrt(farthestDistanceSquared);
    }

    private double GetDistanceSquared(Rectangle rectangle)
    {
        var deltaX = rectangle.X + rectangle.Width / 2.0 - center.X;
        var deltaY = rectangle.Y + rectangle.Height / 2.0 - center.Y;

        return deltaX * deltaX + deltaY * deltaY;
    }

    private Rectangle MoveTowardsCenter(Rectangle rectangle)
    {
        var nextRectangle = FindClosestAvailableNeighbor(rectangle);

        while (!nextRectangle.Equals(rectangle))
        {
            rectangle = nextRectangle;
            nextRectangle = FindClosestAvailableNeighbor(rectangle);
        }

        return rectangle;
    }

    private Rectangle FindClosestAvailableNeighbor(Rectangle rectangle)
    {
        var closestRectangle = rectangle;
        var closestDistance = GetDistanceSquared(rectangle);

        for (var offsetX = -1; offsetX <= 1; offsetX++)
        {
            for (var offsetY = -1; offsetY <= 1; offsetY++)
            {
                if (offsetX == 0 && offsetY == 0)
                    continue;

                if (!TryOffsetRectangle(rectangle, offsetX, offsetY, out var candidate))
                    continue;

                var candidateDistance = GetDistanceSquared(candidate);

                if (candidateDistance >= closestDistance ||
                    OverlapsPlacedRectangle(candidate))
                    continue;

                closestRectangle = candidate;
                closestDistance = candidateDistance;
            }
        }

        return closestRectangle;
    }
}