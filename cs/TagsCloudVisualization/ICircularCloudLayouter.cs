using System.Drawing;

namespace TagsCloudVisualization;

public interface ICircularCloudLayouter
{
    Point Center { get; }
    public Rectangle PutNextRectangle(Size rectangleSize);
}
