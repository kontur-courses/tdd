using System.Drawing;
using SkiaSharp;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization.Visualizer;

public class SkiaRectangleVisualizer : IRectangleVisualizer
{
    private const int Padding = 5;

    public void VisualizeMarkedRectangles(string path, IReadOnlyList<MarkedRectangle> markedRectangles)
    {
        SaveRectangles(path, markedRectangles, SKColors.Black);
    }

    public static void SaveRectangles(string path, IReadOnlyList<MarkedRectangle> markedRectangles, SKColor borderColor)
    {
        var bounds = markedRectangles.Select(marked => marked.Rectangle).Aggregate(Rectangle.Union);

        using var bitmap = new SKBitmap(bounds.Width + 2 * Padding, bounds.Height + 2 * Padding);
        using var canvas = new SKCanvas(bitmap);
        using var fillPaint = new SKPaint();
        fillPaint.Style = SKPaintStyle.Fill;
        using var borderPaint = new SKPaint();
        borderPaint.Style = SKPaintStyle.Stroke;
        borderPaint.Color = borderColor;
        borderPaint.StrokeWidth = 2;

        canvas.Clear(SKColors.White);

        foreach (var (rectangle, color) in markedRectangles)
        {
            var rect = SKRect.Create(rectangle.X - bounds.X + Padding, rectangle.Y - bounds.Y + Padding,
                rectangle.Width, rectangle.Height);
            fillPaint.Color = color;
            canvas.DrawRect(rect, fillPaint);
            canvas.DrawRect(rect, borderPaint);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.Create(path);
        data.SaveTo(stream);
    }
}