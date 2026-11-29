using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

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

        var rectangle = FindFreePlaceOnSpiral(rectangleSize);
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
        throw new NotImplementedException();
    }

    private bool IsIntersectingWithPlaced(Rectangle rectangle)
    {
        return placedRectangles.Any(placed => placed.IntersectsWith(rectangle));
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
