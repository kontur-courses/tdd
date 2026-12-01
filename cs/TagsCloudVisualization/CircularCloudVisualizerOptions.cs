using System.Drawing;

namespace TagsCloudVisualization;

public sealed record CircularCloudVisualizerOptions
{
    private static readonly IReadOnlyList<Color> DefaultPalette =
    [
        Color.FromArgb(32, 172, 137),
        Color.FromArgb(98, 210, 162),
        Color.FromArgb(157, 243, 196),
        Color.FromArgb(215, 251, 232)
    ];

    public int Padding { get; init; } = 10;
    public int ImageWidth { get; init; } = 800;
    public int ImageHeight { get; init; } = 800;
    public Color BackgroundColor { get; init; } = Color.White;
    public Color BorderColor { get; init; } = Color.Black;
    public bool ShowCenter { get; init; } = false;
    public IReadOnlyList<Color> Palette { get; init; } = DefaultPalette;
}
