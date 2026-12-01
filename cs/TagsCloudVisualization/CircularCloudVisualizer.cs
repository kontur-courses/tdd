using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization;
public class CircularCloudVisualizer
{
    public Color RectangleBorderColor;
    public Color RectangleFillColor;

    public CircularCloudVisualizer(Color rectangleBorderColor, Color rectangleFillColor)
    {
        RectangleBorderColor = rectangleBorderColor;
        RectangleFillColor = rectangleFillColor;
    }

    public void Save(
        IEnumerable<Rectangle> rectangles,
        string path,
        ImageFormat format,
        Size imageSize,
        Point? cloudCenter = null)
    {
        using var bitmap = new Bitmap(imageSize.Width, imageSize.Height);
        using var graphics = Graphics.FromImage(bitmap);

        DrawRectangles(rectangles, graphics);
        DrawCenterMark(cloudCenter, bitmap, Color.Red);
        SaveBitmapToDisk(path, format, bitmap);
    }

    private void DrawRectangles(IEnumerable<Rectangle> rectangles, Graphics graphics)
    {
        using SolidBrush fillBrush = new(RectangleFillColor);
        using Pen borderPen = new(RectangleBorderColor);
        graphics.Clear(Color.White);
        foreach (var rectangle in rectangles)
        {
            graphics.FillRectangle(fillBrush, rectangle);
            graphics.DrawRectangle(borderPen, rectangle);
        }
    }

    private static void SaveBitmapToDisk(string path, ImageFormat format, Bitmap bitmap)
    {
        var directory = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var pathWithExtension = Path.ChangeExtension(path, format.ToString().ToLower());
        bitmap.Save(pathWithExtension, format);
    }

    private static void DrawCenterMark(Point? cloudCenter, Bitmap bitmap, Color color)
    {
        if (cloudCenter is Point center)
            bitmap.SetPixel(center.X, center.Y, color);
    }
}
