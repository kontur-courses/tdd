using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization;

public sealed class CircularCloudLayouter
{
    private readonly Point center;
    private readonly UnwindingSpiral spiral;
    private readonly List<Rectangle> placedRectangles = [];

    public CircularCloudLayouter(Point center)
        : this(center, new UnwindingSpiral())
    {
    }

    public CircularCloudLayouter(Point center, UnwindingSpiral spiral)
    {
        this.center = center;
        this.spiral = spiral;
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        ValidateSize(rectangleSize);

        return CreateRectangleWithCenter(center, rectangleSize);
    }

    private Rectangle FindFreePlaceOnSpiral(Size rectangleSize)
    {
        throw new NotImplementedException();
    }

    private Rectangle ShiftTowardsCenter(Rectangle rectangle)
    {
        throw new NotImplementedException();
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
