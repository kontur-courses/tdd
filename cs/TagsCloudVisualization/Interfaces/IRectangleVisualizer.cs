using System.Drawing;
using SkiaSharp;

namespace TagsCloudVisualization.Interfaces;

public record MarkedRectangle(Rectangle Rectangle, SKColor Color);

public interface IRectangleVisualizer
{
    void VisualizeMarkedRectangles(string path, IReadOnlyList<MarkedRectangle> markedRectangles);
}