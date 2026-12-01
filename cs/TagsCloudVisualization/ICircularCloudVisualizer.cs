using System.Drawing;

namespace TagsCloudVisualization;

public interface ICircularCloudVisualizer
{
    Bitmap Visualize(IReadOnlyCollection<Rectangle> rectangles, Size imageSizeInPixels);
}