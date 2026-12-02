using System.Drawing;

namespace TagsCloudVisualization.Visualization;

public record VisualizationSettings
{
    public static IReadOnlyList<Color> DefaultColors { get; } =
    [
        Color.FromArgb(255, 107, 107),
        Color.FromArgb(255, 169, 77),
        Color.FromArgb(255, 212, 59),
        Color.FromArgb(81, 207, 102),
        Color.FromArgb(51, 154, 240),
        Color.FromArgb(132, 94, 247)
    ];

    public static VisualizationSettings Default { get; } = new();

    public int Padding { get; init; } = 40;
    public Color BackgroundColor { get; init; } = Color.FromArgb(24, 24, 32);
    public Color BorderColor { get; init; } = Color.FromArgb(220, 230, 245);
    public float BorderWidth { get; init; } = 1.5f;
    public bool DrawCenterMarker { get; init; } = true;
    public Color CenterMarkerColor { get; init; } = Color.FromArgb(255, 255, 255);
    public bool DrawEnclosingCircle { get; init; }
    public Color EnclosingCircleColor { get; init; } = Color.FromArgb(140, 220, 230, 245);
    public IReadOnlyList<Color> RectangleColors { get; init; } = DefaultColors;
    public int ColorSeed { get; init; }
}
