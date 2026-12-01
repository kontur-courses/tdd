using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization;

public class CircularCloudVisualizer(CircularCloudVisualizerOptions? options = null)
{
    private const int Seed = 452;
    private const float CenterMarkerHalfSize = 8f;

    private readonly CircularCloudVisualizerOptions options = ValidateOptions(options ?? new());

    public Bitmap Render(CircularCloudLayouter layouter)
    {
        ArgumentNullException.ThrowIfNull(layouter);
        return Render(layouter.PlacedRectangles, layouter.Center);
    }

    public Bitmap Render(IEnumerable<Rectangle> rectangles, Point? center = null)
    {
        ArgumentNullException.ThrowIfNull(rectangles);

        var rectangleList = rectangles as IReadOnlyList<Rectangle> ?? [.. rectangles];

        if (rectangleList.Count == 0)
            throw new ArgumentException("Rectangles collection must not be empty.", nameof(rectangles));
        if (rectangleList.Any(r => r.Width <= 0 || r.Height <= 0))
            throw new ArgumentException("Rectangle dimensions must be positive.", nameof(rectangles));

        var viewport = CreateViewport(rectangleList, options.ShowCenter ? center : null);
        var bitmap = new Bitmap(options.ImageWidth, options.ImageHeight);

        using var graphics = Graphics.FromImage(bitmap);
        graphics.Clear(options.BackgroundColor);

        DrawRectangles(graphics, rectangleList, viewport);

        if (options.ShowCenter && center is Point cloudCenter)
            DrawCenterMarker(graphics, viewport.MapPoint(cloudCenter));

        return bitmap;
    }

    public void SaveToFile(CircularCloudLayouter layouter, string filePath)
    {
        ArgumentNullException.ThrowIfNull(layouter);
        SaveToFile(layouter.PlacedRectangles, filePath, layouter.Center);
    }

    public void SaveToFile(IEnumerable<Rectangle> rectangles, string filePath, Point? center = null)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        using var bitmap = Render(rectangles, center);

        var directory = Path.GetDirectoryName(Path.GetFullPath(filePath));
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        bitmap.Save(filePath, ImageFormat.Png);
    }

    private void DrawRectangles(Graphics graphics, IReadOnlyList<Rectangle> rectangles, Viewport viewport)
    {
        using var brush = new SolidBrush(options.Palette[0]);
        using var borderPen = new Pen(options.BorderColor);

        var rnd = new Random(Seed);
        var previousColorIndex = -1;

        foreach (var rect in rectangles)
        {
            var mappedRect = viewport.MapRectangle(rect);
            var colorIndex = rnd.Next(options.Palette.Count);
            if (options.Palette.Count > 1 && colorIndex == previousColorIndex)
                colorIndex = (colorIndex + 1) % options.Palette.Count;
            previousColorIndex = colorIndex;

            brush.Color = options.Palette[colorIndex];
            graphics.FillRectangle(brush, mappedRect);
            graphics.DrawRectangle(borderPen, mappedRect.X, mappedRect.Y, mappedRect.Width, mappedRect.Height);
        }
    }

    private static void DrawCenterMarker(Graphics graphics, PointF center)
    {
        using var pen = new Pen(Color.Crimson, 2f);

        graphics.DrawLine(pen, center.X - CenterMarkerHalfSize, center.Y, center.X + CenterMarkerHalfSize, center.Y);
        graphics.DrawLine(pen, center.X, center.Y - CenterMarkerHalfSize, center.X, center.Y + CenterMarkerHalfSize);
    }

    private Viewport CreateViewport(IReadOnlyList<Rectangle> rectangles, Point? trackedPoint)
    {
        var minX = rectangles.Min(r => r.Left);
        var minY = rectangles.Min(r => r.Top);
        var maxX = rectangles.Max(r => r.Right);
        var maxY = rectangles.Max(r => r.Bottom);

        if (trackedPoint is Point point)
        {
            minX = Math.Min(minX, point.X);
            minY = Math.Min(minY, point.Y);
            maxX = Math.Max(maxX, point.X);
            maxY = Math.Max(maxY, point.Y);
        }

        var contentWidth = (double)maxX - minX;
        var contentHeight = (double)maxY - minY;
        var availableWidth = options.ImageWidth - 2.0 * options.Padding;
        var availableHeight = options.ImageHeight - 2.0 * options.Padding;

        var scale = (float)Math.Min(availableWidth / contentWidth, availableHeight / contentHeight);
        var offsetX = (float)(options.Padding + (availableWidth - contentWidth * scale) / 2.0);
        var offsetY = (float)(options.Padding + (availableHeight - contentHeight * scale) / 2.0);

        return new(minX, minY, scale, offsetX, offsetY);
    }

    private static CircularCloudVisualizerOptions ValidateOptions(CircularCloudVisualizerOptions options)
    {
        if (options.ImageWidth <= 0 || options.ImageHeight <= 0)
            throw new ArgumentException("Image dimensions must be positive.", nameof(options));
        if (options.Padding < 0 || options.Padding * 2 >= options.ImageWidth || options.Padding * 2 >= options.ImageHeight)
            throw new ArgumentException("Padding is invalid for image dimensions.", nameof(options));
        if (options.Palette is null || options.Palette.Count == 0)
            throw new ArgumentException("Palette must not be empty.", nameof(options));

        return options;
    }

    private readonly record struct Viewport(int OriginX, int OriginY, float Scale, float OffsetX, float OffsetY)
    {
        public RectangleF MapRectangle(Rectangle rectangle) =>
            new(MapPoint(rectangle.Location), new SizeF(rectangle.Width * Scale, rectangle.Height * Scale));

        public PointF MapPoint(Point point) =>
            new(OffsetX + (point.X - OriginX) * Scale,
                OffsetY + (point.Y - OriginY) * Scale);
    }
}
