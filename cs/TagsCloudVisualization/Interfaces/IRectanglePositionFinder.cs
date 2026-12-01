using System.Drawing;

namespace TagsCloudVisualization.Interfaces;

internal interface IRectanglePositionFinder
{
    Point GetNextRectanglePosition(Size rectangleSize, IRectangleGrid grid);
}