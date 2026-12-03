using SixLabors.ImageSharp;
using System.Collections.Generic;

namespace TagsCloudVisualization.Visualization
{
    public interface ICloudRenderer
    {
        void Render(List<RectangleF> rectangles, RenderSettings settings, string outputPath);
    }
}