using System.Drawing;

namespace TagsCloudVisualization.Visualization;

public record VisualizationSettings
{
    public static VisualizationSettings Default { get; } = new();

    public int Padding { get; init; } = 40;
    public Color BackgroundColor { get; init; } = Color.FromArgb(24, 24, 32);
    public Color BorderColor { get; init; } = Color.FromArgb(220, 230, 245);
    public float BorderWidth { get; init; } = 1.5f;
    public bool DrawCenterMarker { get; init; } = true;
    public Color CenterMarkerColor { get; init; } = Color.FromArgb(255, 255, 255);
    public bool DrawEnclosingCircle { get; init; }
    public Color EnclosingCircleColor { get; init; } = Color.FromArgb(140, 220, 230, 245);
    public GradientPalette Palette { get; init; } = GradientPalette.Default;
}
