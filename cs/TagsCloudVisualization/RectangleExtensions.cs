using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization;

public static class RectangleExtensions
{
    public static Point GetCenter(this Rectangle rectangle)
    {
        return rectangle.Location + rectangle.Size / 2;
    }

    public static Rectangle GetBoundingBox(this IReadOnlyCollection<Rectangle> rectangles)
    {
        throw new NotImplementedException();
    }
}
