using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization;

public sealed class CircularCloudLayouter
{
    private readonly Point center;
    private readonly IEnumerator<Point> spiralPoints;
    private readonly List<Rectangle> placedRectangles = [];

    public CircularCloudLayouter(Point center)
        : this(center, new UnwindingSpiral())
    {
    }

    public CircularCloudLayouter(Point center, UnwindingSpiral spiral)
    {
        this.center = center;

        spiralPoints = spiral.GeneratePoints(center).GetEnumerator();

        spiralPoints.MoveNext();
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        ValidateSize(rectangleSize);

        var rectangle = ShiftTowardsCenter(FindFreePlaceOnSpiral(rectangleSize));
        
        placedRectangles.Add(rectangle);
        return rectangle;
    }

    private Rectangle FindFreePlaceOnSpiral(Size rectangleSize)
    {
        var candidate = CreateRectangleWithCenter(spiralPoints.Current, rectangleSize);
        while (IsIntersectingWithPlaced(candidate))
        {
            spiralPoints.MoveNext();
            candidate = CreateRectangleWithCenter(spiralPoints.Current, rectangleSize);
        }

        return candidate;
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

            if (IsIntersectingWithPlaced(GetPath(rectangle, direction, distance)))
                blockedDistance = distance;
            else
                freeDistance = distance;
        }

        return Shift(rectangle, direction, freeDistance);
    }

    private bool IsIntersectingWithPlaced(Rectangle rectangle)
    {
        for (var i = placedRectangles.Count - 1; i >= 0; i--)
        {
            if (placedRectangles[i].IntersectsWith(rectangle))
                return true;
        }

        return false;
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
