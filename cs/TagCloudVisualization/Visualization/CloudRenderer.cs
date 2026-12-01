using System.Drawing;
using TagCloudVisualization.Geometry;

namespace TagCloudVisualization.Visualization;

public static class CloudRenderer
{
    private static readonly Color[] Palette =
    {
        Color.FromArgb(141, 211, 199), Color.FromArgb(255, 255, 179), Color.FromArgb(190, 186, 218),
        Color.FromArgb(251, 128, 114), Color.FromArgb(128, 177, 211), Color.FromArgb(253, 180, 98),
        Color.FromArgb(179, 222, 105), Color.FromArgb(252, 205, 229)
    };

    public static Bitmap Render(IReadOnlyCollection<Rectangle> rectangles, int padding = 20)
    {
        var bounds = rectangles.GetBounds();
        var bitmap = new Bitmap(bounds.Width + 2 * padding, bounds.Height + 2 * padding);

        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.White);
        graphics.TranslateTransform(padding - bounds.Left, padding - bounds.Top);

        var i = 0;
        foreach (var rectangle in rectangles)
        {
            using var brush = new SolidBrush(Palette[i++ % Palette.Length]);
            graphics.FillRectangle(brush, rectangle);
            graphics.DrawRectangle(Pens.Black, rectangle);
        }

        return bitmap;
    }
}
