using System.Drawing;

namespace TagsCloudVisualization.Interfaces;

internal interface IRectangleGrid
{
    void Add(Rectangle rectangle);
    bool IntersectsAny(Rectangle candidate);
}