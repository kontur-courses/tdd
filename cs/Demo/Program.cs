using SixLabors.ImageSharp;
using TagsCloudVisualization.Density;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Spiral;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization.Demo;

public static class Program
{
    public static void Main()
    {
        var imagesDir = ResolveImagesDirectory();
        Directory.CreateDirectory(imagesDir);

        GenerateLayout(
            outputPath: Path.Combine(imagesDir, "layout-1.png"),
            center: new PointF(0, 0),
            count: 50,
            minSize: new SizeF(30, 15),
            maxSize: new SizeF(120, 60),
            colorSeed: 1,
            sizeSeed: 1);

        GenerateLayout(
            outputPath: Path.Combine(imagesDir, "layout-2.png"),
            center: new PointF(0, 0),
            count: 200,
            minSize: new SizeF(30, 15),
            maxSize: new SizeF(120, 60),
            colorSeed: 2,
            sizeSeed: 2);

        GenerateLayout(
            outputPath: Path.Combine(imagesDir, "layout-3.png"),
            center: new PointF(0, 0),
            count: 100,
            minSize: new SizeF(30, 15),
            maxSize: new SizeF(120, 60),
            colorSeed: 3,
            sizeSeed: 3);

        Console.WriteLine($"Images saved to: {imagesDir}");
    }

    private static void GenerateLayout(
        string outputPath,
        PointF center,
        int count,
        SizeF minSize,
        SizeF maxSize,
        int colorSeed,
        int sizeSeed)
    {
        var layouter = new CircularCloudLayouter(center);

        var sizeRandom = new Random(sizeSeed);
        for (var i = 0; i < count; i++)
        {
            var width = minSize.Width + (float)sizeRandom.NextDouble() * (maxSize.Width - minSize.Width);
            var height = minSize.Height + (float)sizeRandom.NextDouble() * (maxSize.Height - minSize.Height);
            layouter.PutNextRectangle(new SizeF(width, height));
        }

        var renderer = new ImageCloudRenderer();
        renderer.Render(
            layouter.PlacedRectangles,
            new RenderSettings
            {
                Padding = 30,
                ColorSeed = colorSeed,
            },
            outputPath);

        Console.WriteLine($"Saved: {outputPath} ({layouter.PlacedRectangles.Count} rectangles)");
    }

    private static string ResolveImagesDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (dir.GetFiles("*.csproj").Length > 0)
                return Path.Combine(dir.FullName, "Images");
            dir = dir.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "Images");
    }
}