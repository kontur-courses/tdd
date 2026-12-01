using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization.Visualization;

public sealed record VisualizationSettings
{
    public static VisualizationSettings Default { get; } = new(
        Color.White,
        Color.Black,
        [Color.SteelBlue, Color.Orange, Color.SeaGreen, Color.IndianRed],
        padding: 20);

    public Color BackgroundColor { get; }
    public Color BorderColor { get; }
    public IReadOnlyList<Color> FillColors { get; }
    public int Padding { get; }

    public VisualizationSettings(Color backgroundColor, Color borderColor, IReadOnlyList<Color> fillColors,
        int padding)
    {
        ArgumentNullException.ThrowIfNull(fillColors);
        if (fillColors.Count == 0)
            throw new ArgumentException("Fill colors must not be empty", nameof(fillColors));
        if (padding < 0)
            throw new ArgumentOutOfRangeException(nameof(padding), "Padding must not be negative");

        BackgroundColor = backgroundColor;
        BorderColor = borderColor;
        FillColors = fillColors;
        Padding = padding;
    }
}
