using System.Drawing;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization;

public static class Program
{
    public static void Main(string[] args)
    {
        var outputDirectory = args.Length > 0
            ? args[0]
            : Path.Combine(Directory.GetCurrentDirectory(), "Images");

        var visualizer = new CloudVisualizer();

        foreach (var preset in CloudPresets.All)
        {
            GeneratePreset(visualizer, preset, outputDirectory);
        }
    }

    private static void GeneratePreset(CloudVisualizer visualizer, CloudPreset preset, string outputDirectory)
    {
        var layouter = preset.CreateLayouter();
        foreach (var size in preset.GenerateSizes())
        {
            layouter.PutNextRectangle(size);
        }

        var filePath = Path.Combine(outputDirectory, preset.FileName);
        visualizer.SaveToFile(layouter.Rectangles, layouter.Center, filePath, preset.Settings);
        PrintSummary(preset.Name, filePath, layouter.Rectangles, layouter.Center);
    }

    private static void PrintSummary(
        string name,
        string filePath,
        IReadOnlyCollection<Rectangle> rectangles,
        Point center)
    {
        var boundingBox = CloudGeometry.GetBoundingBox(rectangles);
        var aspectRatio = CloudGeometry.GetAspectRatio(boundingBox);
        var density = CloudGeometry.GetCirclePackingDensity(rectangles, center);

        Console.WriteLine(
            $"{name}: saved to {filePath} | count={rectangles.Count}, bbox={boundingBox.Width}x{boundingBox.Height}, aspect={aspectRatio:F3}, density={density:F3}");
    }
}
