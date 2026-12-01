using System.Drawing;
using SkiaSharp;

namespace TagsCloudVisualization;

public class Program
{
    public static void Main()
    {
        const string pathSquares = "Images/squares.png";
        MakeCloudPicture(pathSquares, 60, () => new Size(40, 40));

        const string pathMixed = "Images/mixed.png";
        MakeCloudPicture(pathMixed, 60, () => new Size(Random.Shared.Next(10, 40), Random.Shared.Next(10, 40)));
    }

    private static void MakeCloudPicture(string path, int count, Func<Size> generateSize)
    {
        var layouter = new CircularCloudLayouter(new Point(0, 0), 40);
        var rectangles = new List<Rectangle>();

        for (var i = 0; i < count; i++)
            rectangles.Add(layouter.PutNextRectangle(generateSize()));

        var bounds = rectangles.Aggregate(Rectangle.Union);

        using var bitmap = new SKBitmap(bounds.Width, bounds.Height);
        using var canvas = new SKCanvas(bitmap);
        using var strokePaint = new SKPaint();
        strokePaint.Color = SKColors.Aquamarine;
        strokePaint.Style = SKPaintStyle.Stroke;
        strokePaint.StrokeWidth = 2;

        using var fillPaint = new SKPaint();
        fillPaint.Color = SKColors.DarkSlateGray;
        fillPaint.Style = SKPaintStyle.Fill;

        canvas.Clear(SKColors.White);

        foreach (var rect in rectangles.Select(rectangle =>
                     SKRect.Create(rectangle.X - bounds.X, rectangle.Y - bounds.Y, rectangle.Width, rectangle.Height)))
        {
            canvas.DrawRect(rect, fillPaint);
            canvas.DrawRect(rect, strokePaint);
        }

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.OpenWrite(path);
        data.SaveTo(stream);
    }
}