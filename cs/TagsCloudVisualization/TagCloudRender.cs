using SkiaSharp;
using System.Drawing;

namespace TagsCloudVisualization;

public static class TagCloudRender
{
    public static void Save(CircularCloudLayouter tagCloud, string path, int width, int height)
    {
        using var bitmap = new SKBitmap(width, height);
        using var canvas = new SKCanvas(bitmap);
        canvas.Clear(SKColors.White);

        using var strokePaint = new SKPaint
        {
            Color = SKColors.Green,
            Style = SKPaintStyle.Stroke,
            StrokeWidth = 1,
            IsAntialias = false
        };

        using var fillPaint = new SKPaint
        {
            Color = SKColors.Green,
            Style = SKPaintStyle.Fill,
            IsAntialias = false
        };

        foreach (var rectangle in tagCloud.CloudRectangles)
        {
            if (rectangle.Width >= 2 && rectangle.Height >= 2)
            {
                canvas.DrawRect(
                    rectangle.X,
                    rectangle.Y,
                    rectangle.Width - 1,
                    rectangle.Height - 1,
                    strokePaint);
            }
            else
            {
                canvas.DrawRect(
                    rectangle.X,
                    rectangle.Y,
                    rectangle.Width,
                    rectangle.Height,
                    fillPaint);
            }
        }

        using var centerPaint = new SKPaint
        {
            Color = SKColors.Red,
            Style = SKPaintStyle.Fill,
            IsAntialias = false
        };
        canvas.DrawRect(tagCloud.Center.X, tagCloud.Center.Y, 1, 1, centerPaint);

        using var image = SKImage.FromBitmap(bitmap);
        using var data = image.Encode(SKEncodedImageFormat.Png, 100);
        using var stream = File.OpenWrite(path);
        data.SaveTo(stream);
    }
}