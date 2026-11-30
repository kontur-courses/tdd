using System.Drawing;

namespace TagsCloudVisualization.Interfaces;

internal interface IRectanglePositionFinder
{
    Point GetNextRectanglePosition(Size rectangleSize, IReadOnlyList<Rectangle> placedRectangles);
}