using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization.Visualization;

public sealed class TagCloudVisualizer
{
    private readonly VisualizationSettings settings;

    public TagCloudVisualizer(VisualizationSettings settings)
    {
        ValidateSettings(settings);

        this.settings = settings;
    }

    public Bitmap Draw(IReadOnlyList<Rectangle> rectangles)
    {
        ArgumentNullException.ThrowIfNull(rectangles);

        if (rectangles.Count == 0)
            throw new ArgumentException("There are no rectangles to draw", nameof(rectangles));

        var canvasBounds = GetCanvasBounds(rectangles);
        var image = new Bitmap(canvasBounds.Width, canvasBounds.Height);
        using var graphics = Graphics.FromImage(image);
        using var borderPen = new Pen(settings.BorderColor);

        graphics.Clear(settings.BackgroundColor);
        graphics.TranslateTransform(-canvasBounds.X, -canvasBounds.Y);
        for (var i = 0; i < rectangles.Count; i++)
            DrawRectangle(graphics, rectangles[i], GetFillColor(i), borderPen);

        return image;
    }

    private Rectangle GetCanvasBounds(IReadOnlyCollection<Rectangle> rectangles)
    {
        var canvasBounds = rectangles.GetBoundingBox();
        canvasBounds.Inflate(settings.Padding, settings.Padding);
        return canvasBounds;
    }

    private Color GetFillColor(int rectangleIndex)
    {
        return settings.FillColors[rectangleIndex % settings.FillColors.Count];
    }

    private static void DrawRectangle(Graphics graphics, Rectangle rectangle, Color fillColor,
        Pen borderPen)
    {
        using var fillBrush = new SolidBrush(fillColor);
        graphics.FillRectangle(fillBrush, rectangle);

        var border = rectangle with { Width = rectangle.Width - 1, Height = rectangle.Height - 1 };
        graphics.DrawRectangle(borderPen, border);
    }

    private static void ValidateSettings(VisualizationSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);
        if (settings.FillColors is null)
            throw new ArgumentNullException(nameof(settings), "Fill colors must not be null");

        if (settings.Padding < 0)
            throw new ArgumentOutOfRangeException(nameof(settings), "Padding must not be negative");
        if (settings.FillColors.Count == 0)
            throw new ArgumentException("Fill colors must not be empty", nameof(settings));
    }
}
