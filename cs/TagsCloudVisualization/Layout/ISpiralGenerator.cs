using System.Drawing;

namespace TagsCloudVisualization.Layout;

public interface ISpiralGenerator
{
    Point Center { get; }

    IEnumerable<Point> GetPoints();
}