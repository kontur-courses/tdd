using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.Versioning;
using FluentAssertions;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class CircularCloudVisualizerTests
{
    [TestCase(0, 800, 10, TestName = "Width is zero")]
    [TestCase(-10, 800, 10, TestName = "Width is negative")]
    [TestCase(800, 0, 10, TestName = "Height is zero")]
    [TestCase(800, -10, 10, TestName = "Height is negative")]
    [TestCase(800, 800, -1, TestName = "Padding is negative")]
    [TestCase(800, 800, 400, TestName = "Padding is too large")]
    public void Constructor_ShouldThrowArgumentException_WhenDimensionsOrPaddingAreInvalid(int width, int height, int padding)
    {
        var options = new CircularCloudVisualizerOptions
        {
            ImageWidth = width,
            ImageHeight = height,
            Padding = padding
        };

        var action = () => new CircularCloudVisualizer(options);

        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Constructor_ShouldThrowArgumentException_WhenPaletteIsEmpty()
    {
        var action = () => new CircularCloudVisualizer(new() { Palette = [] });

        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Constructor_ShouldThrowArgumentException_WhenPaletteIsNull()
    {
        var action = () => new CircularCloudVisualizer(new() { Palette = null! });

        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Render_ShouldThrowArgumentNullException_WhenLayouterIsNull()
    {
        var visualizer = new CircularCloudVisualizer();

        var action = () => visualizer.Render(null!);

        action.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Render_ShouldThrowArgumentNullException_WhenRectanglesAreNull()
    {
        var visualizer = new CircularCloudVisualizer();

        var action = () => visualizer.Render((IEnumerable<Rectangle>)null!);

        action.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Render_ShouldThrowArgumentException_WhenRectanglesAreEmpty()
    {
        var visualizer = new CircularCloudVisualizer();

        var action = () => visualizer.Render([]);

        action.Should().Throw<ArgumentException>();
    }

    [TestCase(0, 10, TestName = "width is zero")]
    [TestCase(10, 0, TestName = "height is zero")]
    [TestCase(-5, 10, TestName = "width is negative")]
    [TestCase(10, -5, TestName = "height is negative")]
    public void Render_ShouldThrowArgumentException_WhenRectangleHasNonPositiveSize(int width, int height)
    {
        var visualizer = new CircularCloudVisualizer();

        var action = () => visualizer.Render([new Rectangle(0, 0, width, height)]);

        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Render_ShouldReturnBitmapWithConfiguredDimensions()
    {
        var visualizer = new CircularCloudVisualizer(new() { ImageWidth = 640, ImageHeight = 480 });

        using var bitmap = visualizer.Render([new Rectangle(0, 0, 100, 50)]);

        bitmap.Width.Should().Be(640);
        bitmap.Height.Should().Be(480);
    }

    [Test]
    public void Render_ShouldRespectPaddingAndFillRectangleWithinCanvas()
    {
        var fillColor = Color.SteelBlue;
        var backgroundColor = Color.White;
        var visualizer = new CircularCloudVisualizer(new()
        {
            ImageWidth = 200,
            ImageHeight = 200,
            Padding = 20,
            BackgroundColor = backgroundColor,
            Palette = [fillColor]
        });

        using var bitmap = visualizer.Render([new Rectangle(-50, -50, 100, 100)]);

        bitmap.GetPixel(10, 10).ToArgb().Should().Be(backgroundColor.ToArgb());
        bitmap.GetPixel(190, 190).ToArgb().Should().Be(backgroundColor.ToArgb());
        bitmap.GetPixel(100, 100).ToArgb().Should().Be(fillColor.ToArgb());
    }

    [Test]
    public void Render_ShouldPreserveAspectRatioAndCenterCloudWithNegativeCoordinates()
    {
        var fillColor = Color.Teal;
        var backgroundColor = Color.White;
        var visualizer = new CircularCloudVisualizer(new()
        {
            ImageWidth = 200,
            ImageHeight = 200,
            Padding = 20,
            BackgroundColor = backgroundColor,
            Palette = [fillColor]
        });

        using var bitmap = visualizer.Render([new Rectangle(-200, -50, 200, 100)]);

        bitmap.GetPixel(100, 40).ToArgb().Should().Be(backgroundColor.ToArgb());
        bitmap.GetPixel(100, 160).ToArgb().Should().Be(backgroundColor.ToArgb());
        bitmap.GetPixel(25, 100).ToArgb().Should().Be(fillColor.ToArgb());
        bitmap.GetPixel(175, 100).ToArgb().Should().Be(fillColor.ToArgb());
        bitmap.GetPixel(100, 65).ToArgb().Should().Be(fillColor.ToArgb());
        bitmap.GetPixel(100, 135).ToArgb().Should().Be(fillColor.ToArgb());
    }

    [Test]
    public void Render_ShouldDrawCenterMarker_WhenShowCenterIsEnabled()
    {
        var fillColor = Color.Navy;
        var visualizer = new CircularCloudVisualizer(new()
        {
            ImageWidth = 200,
            ImageHeight = 200,
            Padding = 10,
            ShowCenter = true,
            Palette = [fillColor]
        });

        using var bitmap = visualizer.Render([new Rectangle(-50, -50, 100, 100)], Point.Empty);

        bitmap.GetPixel(100, 100).ToArgb().Should().Be(Color.Crimson.ToArgb());
        bitmap.GetPixel(50, 50).ToArgb().Should().Be(fillColor.ToArgb());
    }

    [Test]
    public void Render_ShouldIncludeExternalCenterInViewport_WhenShowCenterIsEnabled()
    {
        var visualizer = new CircularCloudVisualizer(new()
        {
            ImageWidth = 200,
            ImageHeight = 200,
            Padding = 20,
            ShowCenter = true,
            Palette = [Color.SteelBlue]
        });

        using var bitmap = visualizer.Render([new Rectangle(0, 0, 100, 100)], new Point(-100, -100));

        bitmap.GetPixel(20, 20).ToArgb().Should().Be(Color.Crimson.ToArgb());
    }

    [Test]
    public void Render_ShouldScaleDownLargeCloudWithoutOverflow()
    {
        var fillColor = Color.DarkCyan;
        var visualizer = new CircularCloudVisualizer(new()
        {
            ImageWidth = 300,
            ImageHeight = 300,
            Padding = 15,
            Palette = [fillColor]
        });

        using var bitmap = visualizer.Render([new Rectangle(-10_000, -10_000, 20_000, 20_000)]);

        bitmap.Width.Should().Be(300);
        bitmap.Height.Should().Be(300);
        bitmap.GetPixel(150, 150).ToArgb().Should().Be(fillColor.ToArgb());
    }

    [Test]
    public void Render_ShouldRenderCircularCloudLayouterRectangles()
    {
        var layouter = new CircularCloudLayouter(new Point(50, -30));
        for (var i = 0; i < 15; i++)
            layouter.PutNextRectangle(new Size(40, 20));

        var options = new CircularCloudVisualizerOptions
        {
            ImageWidth = 400,
            ImageHeight = 400,
            ShowCenter = true
        };
        var visualizer = new CircularCloudVisualizer(options);

        using var bitmap = visualizer.Render(layouter);

        var backgroundArgb = options.BackgroundColor.ToArgb();
        var crimsonArgb = Color.Crimson.ToArgb();

        bitmap.Width.Should().Be(400);
        bitmap.Height.Should().Be(400);
        HasPixel(bitmap, argb => argb == crimsonArgb).Should().BeTrue();
        HasPixel(bitmap, argb => argb != backgroundArgb && argb != crimsonArgb).Should().BeTrue();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void SaveToFile_ShouldThrow_WhenFilePathIsNullOrWhitespace(string? filePath)
    {
        var visualizer = new CircularCloudVisualizer();

        var action = () => visualizer.SaveToFile([new Rectangle(0, 0, 20, 20)], filePath!);

        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void SaveToFile_ShouldCreateMissingDirectoryAndSaveValidPngFile()
    {
        var layouter = new CircularCloudLayouter();
        layouter.PutNextRectangle(new Size(80, 40));
        layouter.PutNextRectangle(new Size(60, 30));

        var tempDir = Path.Combine(Path.GetTempPath(), $"TagsCloudVisualizerTests_{Guid.NewGuid():N}");
        var outputPath = Path.Combine(tempDir, "nested", "cloud.png");
        var visualizer = new CircularCloudVisualizer(new() { ImageWidth = 320, ImageHeight = 240 });

        try
        {
            visualizer.SaveToFile(layouter, outputPath);

            File.Exists(outputPath).Should().BeTrue();
            using var loaded = new Bitmap(outputPath);
            loaded.Width.Should().Be(320);
            loaded.Height.Should().Be(240);
            loaded.RawFormat.Should().Be(ImageFormat.Png);
        }
        finally
        {
            if (Directory.Exists(tempDir))
                Directory.Delete(tempDir, recursive: true);
        }
    }

    private static bool HasPixel(Bitmap bitmap, Func<int, bool> predicate)
    {
        for (var y = 0; y < bitmap.Height; y++)
        {
            for (var x = 0; x < bitmap.Width; x++)
            {
                if (predicate(bitmap.GetPixel(x, y).ToArgb()))
                    return true;
            }
        }

        return false;
    }
}
