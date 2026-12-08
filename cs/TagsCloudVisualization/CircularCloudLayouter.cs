using System.Drawing;

namespace TagsCloudVisualization;

public sealed class CircularCloudLayouter
{
    private readonly RectangleGrid grid;
    private readonly ArchimedeanSpiral archimedeanSpiral;
    private readonly List<Rectangle> rectangles = new();

    public Point Center { get; }
    public int Indent { get; }
    public IReadOnlyList<Rectangle> CloudRectangles { get; }

    public CircularCloudLayouter(Point center, int indent = 0): this
        (center, indent, new RectangleGrid(EstimateCellSize(indent)), new ArchimedeanSpiral(center))
    { }

    public CircularCloudLayouter(Point center, int indent, RectangleGrid grid, ArchimedeanSpiral archimedeanSpiral)
    {
        if (indent < 0)
            throw new ArgumentOutOfRangeException(nameof(indent), indent, "Indent must be non-negative.");

        Center = center;
        Indent = indent;
        this.grid = grid ?? throw new ArgumentNullException(nameof(grid));
        this.archimedeanSpiral = archimedeanSpiral ?? throw new ArgumentNullException(nameof(archimedeanSpiral));
        CloudRectangles = rectangles.AsReadOnly();
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        rectangleSize.EnsureValid();

        var location = archimedeanSpiral.GetNextRectanglePosition(rectangleSize, grid);
        var rectangle = new Rectangle(location, rectangleSize);

        rectangles.Add(rectangle);
        grid.Add(Rectangle.Inflate(rectangle, Indent, Indent));
        return rectangle;
    }

    public CircularCloudLayouter AddRectangle(Size rectangleSize)
    {
        PutNextRectangle(rectangleSize);
        return this;
    }

    private static int EstimateCellSize(int indent) => Math.Max(32, indent * 2 + 16);
}