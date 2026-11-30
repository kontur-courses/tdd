using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using TagsCloudVisualization.Layout;

namespace TagsCloudVisualization.Visualization;

public class CloudVisualizer
{
    public Bitmap Draw(
        IReadOnlyCollection<Rectangle> rectangles,
        Point center,
        VisualizationSettings? settings = null)
    {
        ArgumentNullException.ThrowIfNull(rectangles);
        settings ??= VisualizationSettings.Default;
        ValidateSettings(settings);

        var enclosingRadius = CloudGeometry.GetEnclosingRadius(rectangles, center);
        var bounds = CalculateCanvasBounds(rectangles, center, enclosingRadius, settings);

        var width = Math.Max(1, bounds.Width);
        var height = Math.Max(1, bounds.Height);
        var bitmap = new Bitmap(width, height, PixelFormat.Format32bppArgb);

        try
        {
            using var graphics = Graphics.FromImage(bitmap);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
            graphics.Clear(settings.BackgroundColor);
            graphics.TranslateTransform(-bounds.Left, -bounds.Top);

            DrawRectangles(graphics, rectangles, settings);

            if (settings.DrawEnclosingCircle && enclosingRadius > 0)
            {
                DrawEnclosingCircle(graphics, center, enclosingRadius, settings);
            }

            if (settings.DrawCenterMarker)
            {
                DrawCenterMarker(graphics, center, settings);
            }

            return bitmap;
        }
        catch
        {
            bitmap.Dispose();
            throw;
        }
    }

    public void SaveToFile(
        IReadOnlyCollection<Rectangle> rectangles,
        Point center,
        string filePath,
        VisualizationSettings? settings = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var directory = Path.GetDirectoryName(filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        using var bitmap = Draw(rectangles, center, settings);
        bitmap.Save(filePath, GetImageFormat(filePath));
    }

    private static void ValidateSettings(VisualizationSettings settings)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(settings.Padding, nameof(settings.Padding));
        ArgumentOutOfRangeException.ThrowIfNegative(settings.BorderWidth, nameof(settings.BorderWidth));
        ArgumentNullException.ThrowIfNull(settings.RectangleColors, nameof(settings.RectangleColors));

        if (settings.RectangleColors.Count == 0)
        {
            throw new ArgumentException("At least one rectangle color must be provided.", nameof(settings));
        }
    }

    private static Rectangle CalculateCanvasBounds(
        IReadOnlyCollection<Rectangle> rectangles,
        Point center,
        double enclosingRadius,
        VisualizationSettings settings)
    {
        var minX = center.X;
        var minY = center.Y;
        var maxX = center.X;
        var maxY = center.Y;

        if (rectangles.Count > 0)
        {
            var boundingBox = CloudGeometry.GetBoundingBox(rectangles);
            minX = Math.Min(minX, boundingBox.Left);
            minY = Math.Min(minY, boundingBox.Top);
            maxX = Math.Max(maxX, boundingBox.Right);
            maxY = Math.Max(maxY, boundingBox.Bottom);
        }

        if (settings.DrawEnclosingCircle && enclosingRadius > 0)
        {
            var radiusCeil = (int)Math.Ceiling(enclosingRadius);
            minX = Math.Min(minX, center.X - radiusCeil);
            minY = Math.Min(minY, center.Y - radiusCeil);
            maxX = Math.Max(maxX, center.X + radiusCeil);
            maxY = Math.Max(maxY, center.Y + radiusCeil);
        }

        return Rectangle.FromLTRB(
            minX - settings.Padding,
            minY - settings.Padding,
            maxX + settings.Padding,
            maxY + settings.Padding);
    }

    private static void DrawRectangles(
        Graphics graphics,
        IReadOnlyCollection<Rectangle> rectangles,
        VisualizationSettings settings)
    {
        var random = new Random(settings.ColorSeed);
        var colors = settings.RectangleColors;

        using var fillBrush = new SolidBrush(Color.Empty);
        using var borderPen = settings.BorderWidth > 0
            ? new Pen(settings.BorderColor, settings.BorderWidth)
            : null;

        foreach (var rectangle in rectangles)
        {
            fillBrush.Color = colors[random.Next(colors.Count)];
            graphics.FillRectangle(fillBrush, rectangle);

            if (borderPen is not null)
            {
                graphics.DrawRectangle(borderPen, rectangle);
            }
        }
    }

    private static void DrawEnclosingCircle(
        Graphics graphics,
        Point center,
        double radius,
        VisualizationSettings settings)
    {
        using var circlePen = new Pen(settings.EnclosingCircleColor, 2f)
        {
            DashStyle = DashStyle.Dash
        };

        var diameter = (float)(radius * 2);
        graphics.DrawEllipse(
            circlePen,
            (float)(center.X - radius),
            (float)(center.Y - radius),
            diameter,
            diameter);
    }

    private static void DrawCenterMarker(Graphics graphics, Point center, VisualizationSettings settings)
    {
        const float markerRadius = 4f;
        const float crossSize = 8f;

        using var outlinePen = new Pen(settings.BackgroundColor, 3f);
        using var markerPen = new Pen(settings.CenterMarkerColor, 1.8f);
        using var markerBrush = new SolidBrush(settings.CenterMarkerColor);

        DrawCross(outlinePen);
        DrawCross(markerPen);

        graphics.FillEllipse(
            markerBrush,
            center.X - markerRadius,
            center.Y - markerRadius,
            markerRadius * 2,
            markerRadius * 2);

        void DrawCross(Pen pen)
        {
            graphics.DrawLine(pen, center.X - crossSize, center.Y, center.X + crossSize, center.Y);
            graphics.DrawLine(pen, center.X, center.Y - crossSize, center.X, center.Y + crossSize);
        }
    }

    private static ImageFormat GetImageFormat(string filePath)
    {
        return Path.GetExtension(filePath).ToLowerInvariant() switch
        {
            ".bmp" => ImageFormat.Bmp,
            ".jpg" or ".jpeg" => ImageFormat.Jpeg,
            ".gif" => ImageFormat.Gif,
            _ => ImageFormat.Png
        };
    }
}