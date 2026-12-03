using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

[TestFixture]
[SupportedOSPlatform("windows6.1")]
public class PngCloudLayoutRendererTests
{
    private ICloudLayoutRenderer renderer = null!;
    private string outputPath = null!;

    [SetUp]
    public void SetUp()
    {
        outputPath = Path.Combine(Path.GetTempPath(), $"cloud-layout-{Guid.NewGuid():N}.png");
        if (!OperatingSystem.IsWindowsVersionAtLeast(6, 1))
        {
            Assert.Ignore("PNG-рендерер использует System.Drawing.Common и работает на Windows.");
        }

        renderer = new PngCloudLayoutRenderer();
    }

    [TearDown]
    public void TearDown()
    {
        File.Delete(outputPath);
    }

    [Test]
    public void Save_LayoutWithNegativeCoordinates_SavesPaddedPngWithDistinctColors()
    {
        var rectangles = new[] { new Rectangle(-20, -10, 10, 8), new Rectangle(5, 10, 15, 12) };
        var expectedSize = new Size(60, 52); // Рамка 40 × 32 и поля по 10 пикселей с каждой стороны

        renderer.Save(rectangles, outputPath);

        using var bitmap = new Bitmap(outputPath);
        var background = bitmap.GetPixel(0, 0);
        var firstColor = bitmap.GetPixel(11, 11);
        var secondColor = bitmap.GetPixel(36, 31);
        Assert.That(bitmap.RawFormat.Guid, Is.EqualTo(ImageFormat.Png.Guid));
        Assert.That(bitmap.Size, Is.EqualTo(expectedSize));
        Assert.That(firstColor, Is.Not.EqualTo(background), "Первый прямоугольник должен быть виден.");
        Assert.That(secondColor, Is.Not.EqualTo(background), "Второй прямоугольник должен быть виден.");
        Assert.That(secondColor, Is.Not.EqualTo(firstColor), "Прямоугольники должны быть разных цветов.");
    }

    [Test]
    public void Save_Rectangle_DrawsOutlineInsideBounds()
    {
        var rectangles = new[] { new Rectangle(0, 0, 10, 8) };

        renderer.Save(rectangles, outputPath);

        using var bitmap = new Bitmap(outputPath);
        var background = bitmap.GetPixel(0, 0);
        var fillColor = bitmap.GetPixel(14, 14);
        var rightBorder = bitmap.GetPixel(19, 14);
        Assert.That(rightBorder, Is.Not.EqualTo(fillColor), "Контур должен отличаться от заливки.");
        Assert.That(rightBorder, Is.Not.EqualTo(background), "Контур должен отличаться от фона.");
        Assert.That(bitmap.GetPixel(14, 17), Is.EqualTo(rightBorder), "Нижняя граница должна быть видна.");
        Assert.That(bitmap.GetPixel(20, 14), Is.EqualTo(background), "Справа за границей должен быть фон.");
        Assert.That(bitmap.GetPixel(14, 18), Is.EqualTo(background), "Снизу за границей должен быть фон.");
    }

    [Test]
    public void Save_OnePixelWideRectangle_DrawsItInOutlineColor()
    {
        var rectangles = new[] { new Rectangle(0, 0, 4, 4), new Rectangle(6, 0, 1, 4) };

        renderer.Save(rectangles, outputPath);

        using var bitmap = new Bitmap(outputPath);
        var outlineColor = bitmap.GetPixel(13, 12);
        var thinRectangleColor = bitmap.GetPixel(16, 12);
        Assert.That(thinRectangleColor, Is.Not.EqualTo(bitmap.GetPixel(0, 0)), "Тонкий прямоугольник должен быть виден.");
        Assert.That(thinRectangleColor, Is.EqualTo(outlineColor));
    }
}
