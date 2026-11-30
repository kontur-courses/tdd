using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization.Examples;

public static class Program
{
    private const string DefaultImagesDirectory = "Images";
    private const int Seed = 2026;
    private const int RectanglesCount = 300;

    private static readonly Point CloudCenter = new(0, 0);
    private static readonly Size MinWordSize = new(20, 10);
    private static readonly Size MaxWordSize = new(120, 40);
    private static readonly TagCloudVisualizer Visualizer = new(VisualizationSettings.Default);

    public static void Main(string[] args)
    {
        var imagesDirectory = args.Length > 0 ? args[0] : DefaultImagesDirectory;
        Directory.CreateDirectory(imagesDirectory);

        var wordSizes = new RandomSizeGenerator(MinWordSize, MaxWordSize, Seed)
            .Generate(RectanglesCount);
        var wordSizesFromLargest = wordSizes.OrderByDescending(GetArea).ToList();
        var sparseSpiral = new UnwindingSpiral(distanceBetweenTurns: 50, angleStep: 0.5);

        GenerateExample(Path.Combine(imagesDirectory, "изображение1.png"), new UnwindingSpiral(),
            wordSizes);
        GenerateExample(Path.Combine(imagesDirectory, "изображение2.png"), new UnwindingSpiral(), wordSizesFromLargest);

        GenerateExample(Path.Combine(imagesDirectory, "изображение3.png"), sparseSpiral,
            wordSizes);
    }

    private static void GenerateExample(string filePath, UnwindingSpiral spiral,
        IEnumerable<Size> rectangleSizes)
    {
        var layouter = new CircularCloudLayouter(CloudCenter, spiral);
        var rectangles = rectangleSizes.Select(layouter.PutNextRectangle).ToList();

        using var image = Visualizer.Draw(rectangles);
        image.Save(filePath, ImageFormat.Png);

        Console.WriteLine($"Layout of {rectangles.Count} rectangles saved to {Path.GetFullPath(filePath)}");
    }

    private static int GetArea(Size size)
    {
        return size.Width * size.Height;
    }
}
