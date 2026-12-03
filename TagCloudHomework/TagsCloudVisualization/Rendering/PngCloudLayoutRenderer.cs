using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;

namespace TagsCloudVisualization;

/// <summary>
/// Рисует прямоугольники и сохраняет раскладку в PNG.
/// </summary>
[SupportedOSPlatform("windows6.1")]
public sealed class PngCloudLayoutRenderer : ICloudLayoutRenderer
{
    private const int Padding = 10;
    private static readonly Color[] palette =
    [
        Color.SteelBlue,
        Color.MediumSeaGreen,
        Color.IndianRed,
        Color.Goldenrod,
        Color.MediumPurple
    ];

    /// <inheritdoc />
    public void Save(IEnumerable<Rectangle> rectangles, string outputPath)
    {
        var layout = rectangles.ToArray();
        var bounds = layout.Length == 0 ? Rectangle.Empty : layout.Aggregate(Rectangle.Union);

        using var bitmap = new Bitmap(bounds.Width + 2 * Padding, bounds.Height + 2 * Padding);
        using (var graphics = Graphics.FromImage(bitmap))
        {
            graphics.Clear(Color.White);
            using var outlinePen = new Pen(Color.FromArgb(55, 65, 81));
            var offsetX = Padding - bounds.Left;
            var offsetY = Padding - bounds.Top;

            for (var i = 0; i < layout.Length; i++)
            {
                var rectangle = layout[i];
                rectangle.Offset(offsetX, offsetY);
                DrawRectangle(graphics, rectangle, palette[i % palette.Length], outlinePen);
            }
        }

        bitmap.Save(outputPath, ImageFormat.Png);
    }

    /// <summary>
    /// Заливает прямоугольник и рисует контур внутри его границ.
    /// </summary>
    private static void DrawRectangle(Graphics graphics, Rectangle rectangle, Color fillColor, Pen outlinePen)
    {
        var canDrawOutline = rectangle.Width > 1 && rectangle.Height > 1;
        using var fillBrush = new SolidBrush(canDrawOutline ? fillColor : outlinePen.Color);
        graphics.FillRectangle(fillBrush, rectangle);

        if (canDrawOutline)
        {
            graphics.DrawRectangle(outlinePen, rectangle.X, rectangle.Y, rectangle.Width - 1, rectangle.Height - 1);
        }
    }
}
