using System.Drawing;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization;

public static class Program
{
    public static void Main()
    {
        const int rectanglesCount = 500;

        var directory = Path.GetFullPath(
            Path.Combine(AppContext.BaseDirectory,
                "..", "..", "..", "ImageExamples"));

        Directory.CreateDirectory(directory);

        var random = new Random(42);

        SaveCloud(
            Enumerable.Repeat(new Size(30, 30), rectanglesCount),
            Path.Combine(directory, "EqualSquares.png"));

        SaveCloud(
            Enumerable.Range(0, rectanglesCount)
                .Select(_ => new Size(
                    random.Next(10, 100),
                    random.Next(10, 100))),
            Path.Combine(directory, "RandomRectangles.png"));

        SaveCloud(
            Enumerable.Range(0, rectanglesCount)
                .Select(_ => new Size(
                    random.Next(30, 150),
                    random.Next(10, 30))),
            Path.Combine(directory, "HorizontalRectangles.png"));

        SaveCloud([],
            Path.Combine(directory, "NoRectangles.png"));
    }

    private static void SaveCloud(IEnumerable<Size> sizes, string path)
    {
        var layouter = new CircularCloudLayouter(Point.Empty);

        foreach (var size in sizes)
            layouter.PutNextRectangle(size);

        CloudVisualizer.SaveImage(layouter.Rectangles, path);

        Console.WriteLine($"Saved: {path}");
    }
}
