using FluentAssertions;
using NUnit.Framework;
using System.Drawing;
using System.Runtime.CompilerServices;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class TagsCloudVisualizationTests
{
    private CircularCloudLayouter layouter;
    private readonly Point center = new(50, 50);
    private readonly string testImageDir = GetTestImageDirectory();

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        Directory.CreateDirectory(testImageDir);
    }

    [SetUp]
    public void Setup()
    {
        layouter = new CircularCloudLayouter(center);
    }

    [TearDown]
    public void SaveTagCloudWhenTestFailed()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            var testName = TestContext.CurrentContext.Test.Name;
            var path = Path.Combine(testImageDir, $"Failed_{testName}.png");
            TagCloudRender.Save(layouter, path, 200, 200);
            TestContext.Progress.WriteLine($"Tag cloud visualization saved to file {path}");
        }
    }

    [Test]
    public void PutNextRectangle_ReturnsFirstRectangleInCenter()
    {
        var size = new Size(10, 16);
        var rect = layouter.PutNextRectangle(size);

        (rect.X + rect.Width / 2.0).Should().Be(center.X);
        (rect.Y + rect.Height / 2.0).Should().Be(center.Y);
        rect.Size.Should().Be(size);
    }

    [Test]
    public void PutNextRectangle_WhenSecondRectangle_ReturnsRectangleNotIntersectsWithFirst()
    {
        var rect1 = layouter.PutNextRectangle(new Size(10, 16));
        var rect2 = layouter.PutNextRectangle(new Size(12, 8));

        rect1.IntersectsWith(rect2).Should().BeFalse();
    }

    [Test]
    public void PutNextRectangle_WhenManyRectangles_ReturnsRectanglesNotIntersects()
    {
        var sizes = new[]
        {
            new Size(10, 16),
            new Size(12, 8),
            new Size(6, 6),
            new Size(20, 10),
            new Size(8, 12),
            new Size(2, 2),
            new Size(4, 4)
        };
        var rectangles = sizes.Select(layouter.PutNextRectangle).ToList();

        for (var i = 0; i < rectangles.Count; i++)
            for (var j = i + 1; j < rectangles.Count; j++)
                rectangles[i].IntersectsWith(rectangles[j]).Should().BeFalse();
    }

    [Test]
    public void PutNextRectangle_NewRectangleNearbyToCloud()
    {
        var sizes = new[]
        {
            new Size(10, 16),
            new Size(12, 8),
            new Size(6, 6),
            new Size(20, 10),
            new Size(8, 12),
            new Size(2, 2),
            new Size(4, 4)
        };
        var rects = new List<Rectangle>();

        foreach (var size in sizes)
        {
            var rect = layouter.PutNextRectangle(size);
            if (rects.Count == 0)
            {
                rects.Add(rect);
                continue;
            }

            rects.Should().Contain(
                cloudRect => IsNearbyWithNext(rect, cloudRect),
                "a new rectangle must be adjacent to at least one already placed");
            rects.Add(rect);
        }
    }

    [Test]
    public void PutNextRectangle_ReturnsRectangleWithRequestedSize()
    {
        var sizes = new[]
        {
            new Size(10, 16),
            new Size(12, 8),
            new Size(6, 6),
            new Size(20, 10),
            new Size(8, 12),
            new Size(2, 2),
            new Size(4, 4)
        };

        foreach (var size in sizes)
        {
            var rect = layouter.PutNextRectangle(size);
            rect.Size.Should().Be(size);
        }
    }

    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(-1, 10)]
    [TestCase(10, -1)]
    public void PutNextRectangle_WhenInvalidRectangleSize_ThrowArgumentException(int width, int height)
    {
        Action action = () => layouter.PutNextRectangle(new Size(width, height));
        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void Constructor_WhenNegativeIndent_Throws()
    {
        Action action = () => new CircularCloudLayouter(new Point(0, 0), indent: -1);
        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void Constructor_WhenCustomComponents_Works()
    {
        var grid = new RectangleGrid(16);
        var spiral = new ArchimedeanSpiral(center);
        var layouter = new CircularCloudLayouter(center, indent: 0, grid, spiral);

        var rect = layouter.PutNextRectangle(new Size(10, 16));

        (rect.X + rect.Width / 2.0).Should().Be(center.X);
        (rect.Y + rect.Height / 2.0).Should().Be(center.Y);
    }

    [Test]
    public void Center_And_Indent_AreExposed()
    {
        var layouter = new CircularCloudLayouter(new Point(10, 20), indent: 3);

        layouter.Center.Should().Be(new Point(10, 20));
        layouter.Indent.Should().Be(3);
    }

    [Test]
    public void CloudRectangles_IsEmpty_AfterConstruction()
    {
        layouter.CloudRectangles.Should().BeEmpty();
    }

    [Test]
    public void CloudRectangles_AccumulatesRectangles()
    {
        layouter.PutNextRectangle(new Size(10, 16));
        layouter.PutNextRectangle(new Size(12, 8));
        layouter.PutNextRectangle(new Size(6, 6));

        layouter.CloudRectangles.Should().HaveCount(3);
    }

    [Test]
    public void CloudRectangles_IsReadOnly()
    {
        layouter.PutNextRectangle(new Size(10, 16));

        layouter.CloudRectangles.Should().BeAssignableTo<IReadOnlyList<Rectangle>>();
        (layouter.CloudRectangles as List<Rectangle>).Should().BeNull();
    }

    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(-1, 10)]
    [TestCase(10, -1)]
    public void SizeExtensions_EnsureValid_InvalidSize_Throws(int width, int height)
    {
        Action action = () => new Size(width, height).EnsureValid();
        action.Should().Throw<ArgumentException>();
    }

    [Test]
    public void ArchimedeanSpiral_FirstCall_ReturnsCenterPosition()
    {
        var spiral = new ArchimedeanSpiral(center);
        var grid = new RectangleGrid(32);
        var size = new Size(10, 16);

        var position = spiral.GetNextRectanglePosition(size, grid);

        var rect = new Rectangle(position, size);
        (rect.X + rect.Width / 2.0).Should().Be(center.X);
        (rect.Y + rect.Height / 2.0).Should().Be(center.Y);
    }

    [Test]
    public void ArchimedeanSpiral_WhenCenterBlocked_ReturnsFreePosition()
    {
        var spiral = new ArchimedeanSpiral(center);
        var grid = new RectangleGrid(32);
        grid.Add(new Rectangle(center.X - 10, center.Y - 10, 20, 20));

        var size = new Size(10, 10);
        var position = spiral.GetNextRectanglePosition(size, grid);

        grid.IntersectsAny(new Rectangle(position, size)).Should().BeFalse();
    }

    [Test]
    public void ArchimedeanSpiral_MultipleCalls_DoNotReturnSamePosition()
    {
        var spiral = new ArchimedeanSpiral(center);
        var grid = new RectangleGrid(32);
        var size = new Size(10, 10);

        var first = spiral.GetNextRectanglePosition(size, grid);
        grid.Add(new Rectangle(first, size));

        var second = spiral.GetNextRectanglePosition(size, grid);

        first.Should().NotBe(second);
        grid.IntersectsAny(new Rectangle(second, size)).Should().BeFalse();
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void RectangleGrid_Constructor_InvalidCellSize_Throws(int cellSize)
    {
        Action action = () => new RectangleGrid(cellSize);
        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void RectangleGrid_Empty_IntersectsAny_ReturnsFalse()
    {
        var grid = new RectangleGrid(10);

        grid.IntersectsAny(new Rectangle(0, 0, 100, 100)).Should().BeFalse();
    }

    [Test]
    public void RectangleGrid_AddedRectangle_IsDetected()
    {
        var grid = new RectangleGrid(10);
        grid.Add(new Rectangle(0, 0, 20, 20));

        grid.IntersectsAny(new Rectangle(5, 5, 10, 10)).Should().BeTrue();
    }

    [Test]
    public void RectangleGrid_TouchingRectangles_DoNotIntersect()
    {
        var grid = new RectangleGrid(10);
        grid.Add(new Rectangle(0, 0, 20, 20));

        grid.IntersectsAny(new Rectangle(20, 0, 10, 10)).Should().BeFalse();
    }

    [Test]
    public void RectangleGrid_NegativeCoordinates_Detected()
    {
        var grid = new RectangleGrid(10);
        grid.Add(new Rectangle(-25, -25, 10, 10));

        grid.IntersectsAny(new Rectangle(-25, -25, 10, 10)).Should().BeTrue();
        grid.IntersectsAny(new Rectangle(-15, -15, 10, 10)).Should().BeFalse();
    }

    [Test]
    public void RectangleGrid_LargeRectangleAcrossManyCells_Detected()
    {
        var grid = new RectangleGrid(5);
        grid.Add(new Rectangle(0, 0, 100, 100));

        grid.IntersectsAny(new Rectangle(50, 50, 5, 5)).Should().BeTrue();
        grid.IntersectsAny(new Rectangle(200, 200, 5, 5)).Should().BeFalse();
    }

    private bool IsNearbyWithNext(Rectangle newRect, Rectangle cloudRect)
    {
        var inaccuracy = layouter.Indent + 2;
        var copyNewRect = newRect;
        copyNewRect.Inflate(inaccuracy, inaccuracy);
        return copyNewRect.IntersectsWith(cloudRect);
    }

    private static string GetTestImageDirectory([CallerFilePath] string sourceFile = "")
    {
        return Path.Combine(Path.GetDirectoryName(sourceFile)!, "TestImages");
    }
}