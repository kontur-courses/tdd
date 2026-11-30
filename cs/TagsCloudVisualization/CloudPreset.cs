using System.Drawing;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization;

public record CloudPreset(
    string Name,
    string FileName,
    Func<CircularCloudLayouter> CreateLayouter,
    Func<IEnumerable<Size>> GenerateSizes,
    VisualizationSettings Settings);