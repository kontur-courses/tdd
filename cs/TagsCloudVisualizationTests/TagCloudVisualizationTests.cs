using FluentAssertions;
using NUnit.Framework;
using System.Drawing;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class TagsCloudVisualizationTests
{
    private CircularCloudLayouter _layouter;
    private readonly Point _center = new(50, 50);
    private readonly string _testImageDir = Path.Combine(ProjectPaths.ProjectDirectory(), "TestImages");

    [OneTimeSetUp]
    public void OneTimeSetup()
    {
        Directory.CreateDirectory(_testImageDir);
    }

    [SetUp]
    public void Setup()
    {
        _layouter = new CircularCloudLayouter(_center);
    }

    [TearDown]
    public void SaveTagCloudWhenTestFailed()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status == NUnit.Framework.Interfaces.TestStatus.Failed)
        {
            var testName = TestContext.CurrentContext.Test.Name;
            var path = Path.Combine(_testImageDir, $"Failed_{testName}.png");
            TagCloudRender.Save(_layouter, path, 200, 200);
            TestContext.Progress.WriteLine($"Tag cloud visualization saved to file {path}");
        }
    }

    [Test]
    public void PutNextRectangle_ReturnsFirstRectangleInCenter()
    {
        var size = new Size(10, 16);
        var rect = _layouter.PutNextRectangle(size);

        (rect.X + rect.Width / 2.0).Should().Be(_center.X);
        (rect.Y + rect.Height / 2.0).Should().Be(_center.Y);
        rect.Size.Should().Be(size);
    }

    [Test]
    public void PutNextRectangle_WhenSecondRectangle_ReturnsRectangleNotIntersectsWithFirst()
    {
        var rect1 = _layouter.PutNextRectangle(new Size(10, 16));
        var rect2 = _layouter.PutNextRectangle(new Size(12, 8));

        rect1.IntersectsWith(rect2).Should().BeFalse();
    }

    [Test]
    public void AddRectangle_ReturnsSameLayouter()
    {
        var layouter = _layouter.AddRectangle(new Size(10, 16));
        layouter.Should().BeSameAs(_layouter);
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
        var rectangles = sizes.Select(_layouter.PutNextRectangle).ToList();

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
            var rect = _layouter.PutNextRectangle(size);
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
            var rect = _layouter.PutNextRectangle(size);
            rect.Size.Should().Be(size);
        }
    }

    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(-1, 10)]
    [TestCase(10, -1)]
    public void PutNextRectangle_WhenInvalidRectangleSize_ThrowArgumentException(int width, int height)
    {
        Action action = () => _layouter.PutNextRectangle(new Size(width, height));
        action.Should().Throw<ArgumentException>();
    }

    [TestCase(0.0, 3.0, 0)]
    [TestCase(0.05, 0.0, 0)]
    [TestCase(0.05, 3.0, -1)]
    public void CircularCloudLayouter_WhenInvalidArgs_Throws(double spiralStep, double radiusOffset, int indent)
    {
        Action action = () => new CircularCloudLayouter(new Point(0, 0), spiralStep, radiusOffset, indent);
        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [Test]
    public void RectangleFactory_CenteredAt_EvenSize_ReturnsExactlyCenteredRectangle()
    {
        var rect = RectangleFactory.CenteredAt(new Size(10, 16), new Point(50, 50));

        rect.Should().Be(new Rectangle(45, 42, 10, 16));
        (rect.X + rect.Width / 2.0).Should().Be(50);
        (rect.Y + rect.Height / 2.0).Should().Be(50);
    }

    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(-1, 10)]
    [TestCase(10, -1)]
    public void RectangleFactory_EnsureValid_InvalidSize_Throws(int width, int height)
    {
        var act = () => RectangleFactory.EnsureValid(new Size(width, height));
        act.Should().Throw<ArgumentException>();
    }

    [Test]
    public void ArchimedSpiral_Generate_StartsAtCenter_AndRespectsMaxCandidates()
    {
        var center = new Point(100, 100);
        var spiral = new ArchimedeanSpiral(center, spiralStep: 0.05, radiusOffset: 3.0, maxCandidates: 50);

        var points = spiral.Generate().ToList();

        points.Should().HaveCount(50);
        points[0].Should().Be(center);
    }

    [Test]
    public void RectangleCompactor_Compact_MovesTowardCenter_WhenPathIsFree()
    {
        var compactor = new RectangleCompactor(indent: 0);
        var placed = new[] { RectangleFactory.CenteredAt(new Size(10, 10), new Point(0, 0)) };
        var candidate = RectangleFactory.CenteredAt(new Size(5, 5), new Point(50, 0));

        var compacted = compactor.Compact(candidate, new Point(0, 0), placed);

        var originalCenterX = candidate.X + candidate.Width / 2.0;
        var compactedCenterX = compacted.X + compacted.Width / 2.0;
        compactedCenterX.Should().BeLessThan(originalCenterX);
    }

    [Test]
    public void RectangleExtensions_IntersectsAny_RespectsIndent()
    {
        var placed = new[] { new Rectangle(0, 0, 10, 10) };
        var touching = new Rectangle(10, 0, 10, 10);

        touching.IntersectsAny(placed, indent: 0).Should().BeFalse();
        touching.IntersectsAny(placed, indent: 2).Should().BeTrue();
    }

    private bool IsNearbyWithNext(Rectangle newRect, Rectangle cloudRect)
    {
        var inaccuracy = _layouter.Indent + 2;
        var copyNewRect = newRect;
        copyNewRect.Inflate(inaccuracy, inaccuracy);
        return copyNewRect.IntersectsWith(cloudRect);
    }
}