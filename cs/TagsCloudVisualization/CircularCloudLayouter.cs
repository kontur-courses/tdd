using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace TagsCloudVisualization;

public sealed class CircularCloudLayouter
{
    private const int GridCellSize = 64;

    private readonly Point center;
    private readonly IEnumerator<Point> spiralPointsSource;
    private readonly List<Point> spiralPoints = [];
    private readonly List<bool> spiralPointsCovered = [];
    private readonly List<(Size RectangleSize, int SpiralPointIndex)> foundPlaces = [];
    private readonly RectangleGrid placedRectangles = new(GridCellSize);

    public CircularCloudLayouter(Point center)
        : this(center, new UnwindingSpiral())
    {
    }

    public CircularCloudLayouter(Point center, UnwindingSpiral spiral)
    {
        this.center = center;

        spiralPointsSource = spiral.GeneratePoints(center).GetEnumerator();
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        ValidateSize(rectangleSize);

        var spiralPointIndex = FindFreeSpiralPointIndex(rectangleSize);
        foundPlaces.Add((rectangleSize, spiralPointIndex));
        var rectangle = ShiftTowardsCenter(CreateRectangleAtSpiralPoint(spiralPointIndex, rectangleSize));

        placedRectangles.Add(rectangle);
        return rectangle;
    }

    private int FindFreeSpiralPointIndex(Size rectangleSize)
    {
        var spiralPointIndex = GetSearchStartIndex(rectangleSize);
        while (IsSpiralPointCovered(spiralPointIndex)
            || placedRectangles.IntersectsWithAny(CreateRectangleAtSpiralPoint(spiralPointIndex, rectangleSize)))
            spiralPointIndex++;

        return spiralPointIndex;
    }

    private int GetSearchStartIndex(Size rectangleSize)
    {
        return foundPlaces
            .Where(place => place.RectangleSize.Width <= rectangleSize.Width
                && place.RectangleSize.Height <= rectangleSize.Height)
            .Select(place => place.SpiralPointIndex)
            .DefaultIfEmpty(0)
            .Max();
    }

    private bool IsSpiralPointCovered(int spiralPointIndex)
    {
        var point = GetSpiralPoint(spiralPointIndex);
        if (!spiralPointsCovered[spiralPointIndex]
            && placedRectangles.IntersectsWithAny(new Rectangle(point, new Size(1, 1))))
            spiralPointsCovered[spiralPointIndex] = true;

        return spiralPointsCovered[spiralPointIndex];
    }

    private Rectangle CreateRectangleAtSpiralPoint(int spiralPointIndex, Size rectangleSize)
    {
        return CreateRectangleWithCenter(GetSpiralPoint(spiralPointIndex), rectangleSize);
    }

    private Point GetSpiralPoint(int index)
    {
        while (spiralPoints.Count <= index)
        {
            spiralPointsSource.MoveNext();
            spiralPoints.Add(spiralPointsSource.Current);
            spiralPointsCovered.Add(false);
        }

        return spiralPoints[index];
    }

    private Rectangle ShiftTowardsCenter(Rectangle rectangle)
    {
        var shifted = rectangle;
        Rectangle previous;
        do
        {
            previous = shifted;
            shifted = ShiftHorizontallyTowardsCenter(shifted);
            shifted = ShiftVerticallyTowardsCenter(shifted);
        } while (shifted != previous);

        return shifted;
    }

    private Rectangle ShiftHorizontallyTowardsCenter(Rectangle rectangle)
    {
        var offsetToCenter = center.X - rectangle.GetCenter().X;

        var direction = new Size(Math.Sign(offsetToCenter), 0);
        return ShiftWhilePathIsFree(rectangle, direction, Math.Abs(offsetToCenter));
    }

    private Rectangle ShiftVerticallyTowardsCenter(Rectangle rectangle)
    {
        var offsetToCenter = center.Y - rectangle.GetCenter().Y;

        var direction = new Size(0, Math.Sign(offsetToCenter));
        return ShiftWhilePathIsFree(rectangle, direction, Math.Abs(offsetToCenter));
    }

    private Rectangle ShiftWhilePathIsFree(Rectangle rectangle, Size direction, int maxDistance)
    {
        var freeDistance = 0;
        var blockedDistance = maxDistance + 1;
        while (blockedDistance - freeDistance > 1)
        {
            var distance = (freeDistance + blockedDistance) / 2;

            if (placedRectangles.IntersectsWithAny(GetPath(rectangle, direction, distance)))
                blockedDistance = distance;
            else
                freeDistance = distance;
        }

        return Shift(rectangle, direction, freeDistance);
    }

    private static Rectangle GetPath(Rectangle rectangle, Size direction, int distance)
    {
        return Rectangle.Union(rectangle, Shift(rectangle, direction, distance));
    }

    private static Rectangle Shift(Rectangle rectangle, Size direction, int distance)
    {
        return rectangle with { Location = rectangle.Location + direction * distance };
    }

    private static Rectangle CreateRectangleWithCenter(Point rectangleCenter, Size rectangleSize)
    {
        var location = rectangleCenter - new Size(rectangleSize.Width / 2,
            rectangleSize.Height / 2);
        return new Rectangle(location, rectangleSize);
    }

    private static void ValidateSize(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0)
            throw new ArgumentOutOfRangeException(nameof(rectangleSize), "Rectangle width must be positive");

        if (rectangleSize.Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(rectangleSize),
                "Rectangle height must be positive");
    }
}
