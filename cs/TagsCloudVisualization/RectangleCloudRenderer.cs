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
    
    public void Dispose() => pen.Dispose();
    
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
}