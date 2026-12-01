using System.Drawing;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization;

public class CircularCloudLayouter : ICloudLayouter
{
    public Point Center { get; }
    private readonly IRectanglePositionFinder finder;
    private IRectangleGrid grid;

    public CircularCloudLayouter(Point center, int medianRectangleSideLength = 5)
    {
        Center = center;
        finder = new ArchimedSpiralPositionFinder(Center);
        grid = new RectangleGrid(medianRectangleSideLength);
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        var nextPosition = finder.GetNextRectanglePosition(rectangleSize, grid);

        var rectangle = new Rectangle(nextPosition, rectangleSize);
        grid.Add(rectangle);
        return rectangle;
    }
}