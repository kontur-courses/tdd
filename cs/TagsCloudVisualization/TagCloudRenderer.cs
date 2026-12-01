using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization;

public sealed class TagCloudRenderer(
    Color penColor,
    float penWidth,
    Color backgroundColor)
{
    private const int DefaultPadding = 20;
    private const float DefaultPenWidth = 2f;
    private static readonly Color DefaultPenColor = Color.Red;

    private Color penColor = penColor;
    private float penWidth = penWidth;
    private Color backgroundColor = backgroundColor;

    public bool TryDraw(IEnumerable<Rectangle> rectangles, string path)
    {
        var rectanglesList = rectangles.ToList();
        
        return TryRenderToFile(
            rectanglesList,
            penColor,
            penWidth,
            backgroundColor,
            DefaultPadding,
            path
        );
    }

    public static bool TryDrawWithDefaultSettings(IEnumerable<Rectangle> rectangles, string path)
    {
        var rectanglesList = rectangles.ToList();
        
        return TryRenderToFile(
            rectanglesList,
            DefaultPenColor,
            DefaultPenWidth,
            Color.White,
            DefaultPadding, 
            path
        );
    }

    public void SetPenColor(Color color) => penColor = color;

    public void SetPenWidth(float width) => penWidth = width;

    public void SetBackgroundColor(Color color) => backgroundColor = color;
    
    private static Rectangle GetBoundingRectangle(IReadOnlyList<Rectangle> rectangles)
    {
        var leftX = rectangles.Min(r => r.X);
        var rightX = rectangles.Max(r => r.X + r.Width);
        var topY = rectangles.Min(r => r.Y);
        var bottomY = rectangles.Max(r => r.Y + r.Height);
        return new Rectangle(new Point(leftX, topY), new Size(rightX - leftX, bottomY - topY));
    }

    private static bool TryRenderToFile(
        IReadOnlyList<Rectangle> rectangles,
        Color penColor,
        float penWidth,
        Color background,
        int padding,
        string path)
    {
        if (rectangles.Count == 0)
            return false;

        var bound = GetBoundingRectangle(rectangles);

        using var bitmap = new Bitmap(
            bound.Width + padding * 2,
            bound.Height + padding * 2);
        using var graphics = Graphics.FromImage(bitmap);
        using var pen = new Pen(penColor, penWidth);
        graphics.Clear(background);

        foreach (var rect in rectangles)
        {
            graphics.DrawRectangle(
                pen,
                rect.X - bound.Left + padding,
                rect.Y - bound.Top + padding,
                rect.Width,
                rect.Height);
        }

        var directory = Path.GetDirectoryName(Path.GetFullPath(path));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        bitmap.Save(path, ImageFormat.Png);
        return true;
    }
}