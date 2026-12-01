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

    private int largestRectangleSide;

    public CircularCloudLayouter(Point center)
    {
        this.center = center;
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        EnsureRectangleSize(rectangleSize);

        if (rectangles.Count == 0)
        {
            var rectangle = CreateCenteredRectangle(center, rectangleSize);
            AddRectangle(rectangle);
            return rectangle;
        }

        var nextRectangle = FindAvailableRectangle(rectangleSize);
        AddRectangle(nextRectangle);

        return nextRectangle;
    }

    private static void EnsureRectangleSize(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rectangleSize),
                rectangleSize,
                "Rectangle dimensions must be positive.");
        }
    }

    private void AddRectangle(Rectangle rectangle)
    {
        rectangles.Add(rectangle);

        largestRectangleSide = Math.Max(
            largestRectangleSide,
            Math.Max(rectangle.Width, rectangle.Height));
    }

    private static Rectangle CreateCenteredRectangle(Point rectangleCenter, Size size)
    {
        return new Rectangle(
            rectangleCenter.X - size.Width / 2,
            rectangleCenter.Y - size.Height / 2,
            size.Width,
            size.Height);
    }

    private bool OverlapsPlacedRectangle(Rectangle candidate)
    {
        return rectangles.Any(rectangle => rectangle.IntersectsWith(candidate));
    }

    private Rectangle FindAvailableRectangle(Size rectangleSize)
    {
        var maximumRectangleSide = Math.Max(
            largestRectangleSide,
            Math.Max(rectangleSize.Width, rectangleSize.Height));

        var spiralPitch = maximumRectangleSide * SpiralPitchFactor;

        var candidate = ArchimedeanSpiral.GeneratePoints(center, spiralPitch)
            .Select(candidateCenter => CreateCenteredRectangle(candidateCenter, rectangleSize))
            .First(rectangle => !OverlapsPlacedRectangle(rectangle));

        return MoveTowardsCenter(candidate);
    }

    private double GetDistanceSquared(Rectangle rectangle)
    {
        var deltaX = rectangle.X + rectangle.Width / 2.0 - center.X;
        var deltaY = rectangle.Y + rectangle.Height / 2.0 - center.Y;

        return deltaX * deltaX + deltaY * deltaY;
    }

    private Rectangle MoveTowardsCenter(Rectangle rectangle)
    {
        var maximumRectangleSide = Math.Max(
            largestRectangleSide,
            Math.Max(rectangle.Width, rectangle.Height));

        var stepSize = Math.Max(1, maximumRectangleSide / 2);

        while (stepSize > 1)
        {
            rectangle = MoveAsCloseAsPossible(rectangle, stepSize);
            stepSize /= 2;
        }

        return MoveAsCloseAsPossible(rectangle, 1);
    }

    private Rectangle MoveAsCloseAsPossible(Rectangle rectangle, int stepSize)
    {
        var closestPosition = FindClosestAvailablePosition(rectangle, stepSize);

        while (!closestPosition.Equals(rectangle))
        {
            rectangle = closestPosition;
            closestPosition = FindClosestAvailablePosition(rectangle, stepSize);
        }

        return rectangle;
    }

    private Rectangle FindClosestAvailablePosition(Rectangle rectangle, int stepSize)
    {
        var closestPosition = rectangle;
        var closestDistance = GetDistanceSquared(rectangle);

        for (var offsetX = -1; offsetX <= 1; offsetX++)
        {
            for (var offsetY = -1; offsetY <= 1; offsetY++)
            {
                if (offsetX == 0 && offsetY == 0)
                    continue;

                var candidate = rectangle;
                candidate.Offset(offsetX * stepSize, offsetY * stepSize);

                var candidateDistance = GetDistanceSquared(candidate);

                if (candidateDistance >= closestDistance ||
                    OverlapsPlacedRectangle(candidate))
                    continue;

                closestPosition = candidate;
                closestDistance = candidateDistance;
            }
        }

        return closestPosition;
    }
}
