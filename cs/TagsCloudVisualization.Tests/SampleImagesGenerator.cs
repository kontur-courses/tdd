using System.Drawing;
using System.Runtime.CompilerServices;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class SampleImagesGenerator
{
    [Test]
    [Explicit("Generates sample tag cloud visualizations for README.md")]
    public void GenerateReadmeSamples()
    {
        var imagesDirectory = GetImagesDirectory();

        SaveSample(
            Path.Combine(imagesDirectory, "cloud_horizontal.png"),
            Point.Empty,
            RectSizesGenerator.GenerateRandom(140, 140, 40, 180, 16, 50, seed: 42),
            new()
            {
                ImageWidth = 900,
                ImageHeight = 900,
                Padding = 25
            });

        SaveSample(
            Path.Combine(imagesDirectory, "cloud_uniform.png"),
            Point.Empty,
            RectSizesGenerator.GenerateRandom(250, 250, 25, 55, 18, 36, seed: 123),
            new()
            {
                ImageWidth = 900,
                ImageHeight = 900,
                Padding = 25,
                ShowCenter = true,
                Palette = [Color.Navy, Color.SteelBlue, Color.SkyBlue, Color.LightCyan]
            });

        SaveSample(
            Path.Combine(imagesDirectory, "cloud_mixed_dark.png"),
            new Point(200, -100),
            RectSizesGenerator.GenerateRandom(90, 90, 20, 220, 14, 70, seed: 777),
            new()
            {
                ImageWidth = 1000,
                ImageHeight = 700,
                Padding = 25,
                BackgroundColor = Color.Black,
                BorderColor = Color.Black,
                ShowCenter = true,
                Palette = [Color.OrangeRed, Color.DarkOrange, Color.Gold, Color.Khaki]
            });
    }

    private static void SaveSample(
        string outputPath,
        Point center,
        IEnumerable<Size> sizes,
        CircularCloudVisualizerOptions options)
    {
        var layouter = new CircularCloudLayouter(center);
        foreach (var size in sizes)
            layouter.PutNextRectangle(size);

        new CircularCloudVisualizer(options).SaveToFile(layouter, outputPath);
    }

    private static string GetImagesDirectory([CallerFilePath] string sourceFilePath = "")
    {
        var testsDirectory = Path.GetDirectoryName(sourceFilePath)!;
        return Path.GetFullPath(Path.Combine(testsDirectory, "..", "TagsCloudVisualization", "images"));
    }
}
