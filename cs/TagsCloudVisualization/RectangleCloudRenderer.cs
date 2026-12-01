using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization;

public sealed class RectangleCloudRenderer(
    Color penColor,
    float penWidth,
    Color backgroundColor)
    : IDisposable
{
    private readonly Pen pen = new(penColor, penWidth);
    
    private const int DefaultPadding = 20;
    private const float DefaultPenWidth = 2f;
    private static readonly Color DefaultPenColor = Color.Red;

    private static readonly Size _defaultBitmapSize = new Size(800, 800);
    
    public void Draw(
        Func<Size> createSize, Bitmap bitmap, Graphics graphics, int rectanglesAmount, string filename)
    {
        graphics.Clear(backgroundColor);
        var centerX = bitmap.Width / 2;
        var centerY = bitmap.Height / 2;
        var layouter = new CircularCloudLayouter(new Point(centerX, centerY));
        for (var i = 0; i < rectanglesAmount; i++)
        {
            var toDrawRectangle = layouter.PutNextRectangle(createSize());
            graphics.DrawRectangle(pen, toDrawRectangle);
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(filename));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        bitmap.Save(filename, ImageFormat.Png);
    }

    public static bool TryDrawWithDefaultSettings(CircularCloudLayouter layouter, string path)
    {
        var rectangles = layouter.GetInsertedRectangles();

        if (rectangles.Count == 0)
            return false;
        
        using var pen = new Pen(DefaultPenColor, DefaultPenWidth);
        var bound = GetBoundingRectangle(rectangles);
        using var bitmap = new Bitmap(bound.Right - bound.Left + DefaultPadding, bound.Bottom - bound.Top + DefaultPadding);
        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(Color.White);
        foreach (var rect in rectangles)
        {
            var shiftedRect = new Rectangle(
                rect.X - bound.Left + DefaultPadding / 2,
                rect.Y - bound.Top + DefaultPadding / 2,
                rect.Width,
                rect.Height);
            graphics.DrawRectangle(pen, shiftedRect);
        }
        var directory = Path.GetDirectoryName(Path.GetFullPath(path));

        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);
        bitmap.Save(path, ImageFormat.Png);

        return true;
    }
    
    private static Rectangle GetBoundingRectangle(IReadOnlyList<Rectangle> rectangles)
    {
        var leftX = rectangles.Min(r => r.X);
        var rightX = rectangles.Max(r => r.X + r.Width);
        var topY = rectangles.Min(r => r.Y);
        var bottomY = rectangles.Max(r => r.Y + r.Height);
        return new Rectangle(new Point(leftX, topY), new Size(rightX - leftX, bottomY - topY));
    }
    
    public void Dispose() => pen.Dispose();
}