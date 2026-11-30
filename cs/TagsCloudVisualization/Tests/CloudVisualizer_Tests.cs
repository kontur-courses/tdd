using System.Drawing;
using System.Drawing.Imaging;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class CloudVisualizer_Tests
{
    private CloudVisualizer visualizer = null!;
    private string tempDirectory = null!;

    [SetUp]
    public void SetUp()
    {
        visualizer = new CloudVisualizer();
        tempDirectory = Path.Combine(Path.GetTempPath(), $"TagsCloudVisualizerTests_{Guid.NewGuid():N}");
    }

    [TearDown]
    public void TearDown()
    {
        if (Directory.Exists(tempDirectory))
        {
            Directory.Delete(tempDirectory, recursive: true);
        }
    }

    [Test]
    public void Draw_EmptyRectangles_ReturnsBitmapFilledWithBackgroundColor()
    {
        var backgroundColor = Color.FromArgb(15, 25, 35);
        var settings = new VisualizationSettings
        {
            Padding = 20,
            BackgroundColor = backgroundColor,
            DrawCenterMarker = false
        };

        using var bitmap = visualizer.Draw([], new Point(0, 0), settings);

        bitmap.Width.Should().Be(40);
        bitmap.Height.Should().Be(40);
        bitmap.GetPixel(0, 0).ToArgb().Should().Be(backgroundColor.ToArgb());
        bitmap.GetPixel(bitmap.Width / 2, bitmap.Height / 2).ToArgb().Should().Be(backgroundColor.ToArgb());
    }

    [Test]
    public void Draw_SingleRectangleAtNegativeCoordinates_FitsRectangleAndPadding()
    {
        var center = new Point(-100, -50);
        var rectangle = new Rectangle(-120, -60, 40, 20);
        var fillColor = Color.FromArgb(255, 80, 120);
        var settings = new VisualizationSettings
        {
            Padding = 10,
            BorderWidth = 0,
            DrawCenterMarker = false,
            RectangleColors = [fillColor]
        };

        using var bitmap = visualizer.Draw([rectangle], center, settings);

        bitmap.Width.Should().Be(60);
        bitmap.Height.Should().Be(40);
        bitmap.GetPixel(bitmap.Width / 2, bitmap.Height / 2).ToArgb().Should().Be(fillColor.ToArgb());
    }

    [Test]
    public void Draw_WithCenterMarkerEnabled_DrawsMarkerAtCenter()
    {
        var markerColor = Color.FromArgb(255, 255, 0);
        var settings = new VisualizationSettings
        {
            Padding = 20,
            BackgroundColor = Color.Black,
            DrawCenterMarker = true,
            CenterMarkerColor = markerColor
        };

        using var bitmap = visualizer.Draw([], new Point(0, 0), settings);

        bitmap.GetPixel(bitmap.Width / 2, bitmap.Height / 2).ToArgb().Should().Be(markerColor.ToArgb());
    }

    [Test]
    public void Draw_WithEnclosingCircleEnabled_ExpandsCanvasToFitCircle()
    {
        var center = new Point(0, 0);
        var rectangle = new Rectangle(0, -10, 100, 20);
        var settings = new VisualizationSettings
        {
            Padding = 10,
            DrawEnclosingCircle = true
        };

        using var bitmap = visualizer.Draw([rectangle], center, settings);

        var expectedRadius = (int)Math.Ceiling(CloudGeometry.GetEnclosingRadius([rectangle], center));
        var expectedDimension = expectedRadius * 2 + settings.Padding * 2;
        bitmap.Width.Should().Be(expectedDimension);
        bitmap.Height.Should().Be(expectedDimension);
    }

    [Test]
    public void Draw_NegativePadding_ThrowsArgumentOutOfRangeException()
    {
        var settings = new VisualizationSettings { Padding = -1 };

        var act = () => visualizer.Draw([], new Point(0, 0), settings);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void Draw_NegativeBorderWidth_ThrowsArgumentOutOfRangeException()
    {
        var settings = new VisualizationSettings { BorderWidth = -0.5f };

        var act = () => visualizer.Draw([], new Point(0, 0), settings);

        act.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void Draw_EmptyRectangleColors_ThrowsArgumentException()
    {
        var settings = new VisualizationSettings { RectangleColors = [] };

        var act = () => visualizer.Draw([], new Point(0, 0), settings);

        act.Should().Throw<ArgumentException>();
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    public void SaveToFile_NullOrWhitespacePath_ThrowsArgumentException(string? invalidPath)
    {
        var act = () => visualizer.SaveToFile([], new Point(0, 0), invalidPath!);

        act.Should().Throw<ArgumentException>();
    }

    [Test]
    public void SaveToFile_ValidPathInNonExistentDirectory_CreatesValidPngFile()
    {
        var filePath = Path.Combine(tempDirectory, "nested", "cloud.png");
        var rectangles = new[] { new Rectangle(-20, -10, 40, 20) };

        visualizer.SaveToFile(rectangles, new Point(0, 0), filePath);

        File.Exists(filePath).Should().BeTrue();
        using var loaded = new Bitmap(filePath);
        loaded.RawFormat.Should().Be(ImageFormat.Png);
        loaded.Width.Should().BeGreaterThan(40);
        loaded.Height.Should().BeGreaterThan(20);
    }
}
