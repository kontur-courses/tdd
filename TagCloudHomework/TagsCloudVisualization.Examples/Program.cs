using System.Drawing;

namespace TagsCloudVisualization.Examples;

internal static class Program
{
    /// <summary>
    /// Создаёт и сохраняет примеры раскладок с разными наборами размеров.
    /// </summary>
    private static int Main()
    {
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
        {
            Console.Error.WriteLine("PNG-рендерер использует System.Drawing.Common и работает на Windows.");
            return 1;
        }

        var outputDirectory = Directory.CreateDirectory("Images").FullName;
        var renderer = new PngCloudLayoutRenderer();

        SaveExample(renderer, Path.Combine(outputDirectory, "mixed-rectangles.png"),
            80, new Size(12, 10), new Size(42, 30), seed: 42);

        SaveExample(renderer, Path.Combine(outputDirectory, "wide-rectangles.png"),
            60, new Size(30, 8), new Size(72, 18), seed: 43);

        SaveExample(renderer, Path.Combine(outputDirectory, "small-rectangles.png"),
            120, new Size(5, 5), new Size(18, 18), seed: 44);

        return 0;
    }

    /// <summary>
    /// Генерирует случайные размеры в пределах заданных границ включительно.
    /// </summary>
    private static IEnumerable<Size> CreateRandomSizes(int count, Size minSize, Size maxSize, int seed)
    {
        var random = new Random(seed);
        for (var i = 0; i < count; i++)
        {
            yield return new Size(
                random.Next(minSize.Width, maxSize.Width + 1),
                random.Next(minSize.Height, maxSize.Height + 1));
        }
    }

    /// <summary>
    /// Генерирует и сохраняет раскладку с заданным числом прямоугольников и диапазоном размеров.
    /// </summary>
    private static void SaveExample(
        ICloudLayoutRenderer renderer,
        string outputPath,
        int count,
        Size minSize,
        Size maxSize,
        int seed)
    {
        var layouter = new CircularCloudLayouter(Point.Empty);
        var rectangleSizes = CreateRandomSizes(count, minSize, maxSize, seed);
        var rectangles = rectangleSizes.Select(layouter.PutNextRectangle).ToArray();
        renderer.Save(rectangles, outputPath);
        Console.WriteLine($"Изображение раскладки сохранено в файл {outputPath}");
    }
}
