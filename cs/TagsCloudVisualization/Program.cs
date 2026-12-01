using System.Drawing;

namespace TagsCloudVisualization;

public static class Program
{
    private const float PenWidth = 2.25f;
    private static readonly Color PenColor = Color.FromArgb(56, 102, 65);
    private static readonly Color BackgroundColor = Color.FromArgb(253, 240, 213);
    
    private const int RectanglesAmount = 200;
    private const int MinRandomWidth = 5;
    private const int MinRandomHeight = 5;
    private const int MaxRandomHeight = 50;
    private const int MaxRandomWidth = 50;
    
    private const int RandomSeed = 42;
    
    private static readonly string SquaresImageFilename = "images/squares.png";
    private static readonly string RectanglesImageFilename = "images/long_rects.png";
    private static readonly string RandomRectanglesImageFilename = "images/random_rects.png";
    
    private static readonly Size SquareSize = new Size(35, 35);
    
    private static readonly Size RectangleSize = new Size(100, 20);
    
    public static void Main(string[] args)
    {
        var renderer = new TagCloudRenderer(PenWidth, PenColor, BackgroundColor);
        renderer
            .SetPenColor(Color.Crimson)
            .SetBackgroundColor(Color.Wheat)
            .SetPenWidth(2f);
        
        var rnd = new Random(RandomSeed);

        DrawCloud(renderer, () => SquareSize, SquaresImageFilename);
        DrawCloud(renderer, () => RectangleSize, RectanglesImageFilename);
        DrawCloud(renderer, () => new Size(
            rnd.Next(MinRandomWidth, MaxRandomWidth + 1),
            rnd.Next(MinRandomHeight, MaxRandomHeight + 1)
        ), RandomRectanglesImageFilename);
    }

    private static void DrawCloud(
        TagCloudRenderer renderer,
        Func<Size> createSize,
        string filename)
    {
        var layouter = new CircularCloudLayouter(new Point(0, 0));

        for (var i = 0; i < RectanglesAmount; i++)
            layouter.PutNextRectangle(createSize());

        var rectangles = layouter.GetInsertedRectangles();
        renderer.TryDraw(rectangles, filename);
    }
}
