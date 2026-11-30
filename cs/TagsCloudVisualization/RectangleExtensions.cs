using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;

namespace TagsCloudVisualization;

public static class RectangleExtensions
{
    public static Point GetCenter(this Rectangle rectangle)
    {
        return rectangle.Location + rectangle.Size / 2;
    }

    public static Rectangle GetBoundingBox(this IReadOnlyCollection<Rectangle> rectangles)
    {
        if (rectangles.Count == 0)
            throw new ArgumentException("Bounding box of no rectangles is undefined",
                nameof(rectangles));

        return rectangles.Aggregate(Rectangle.Union);
    }
}
