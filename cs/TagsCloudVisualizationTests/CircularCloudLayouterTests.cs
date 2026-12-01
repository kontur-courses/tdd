using System.Drawing;
using FluentAssertions;
using NUnit.Framework.Interfaces;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTests;

file static class Sources
{
    public static IEnumerable<IEnumerable<Size>> ShouldPutUncollidingRectangles()
    {
        yield return [new(5, 4)];
        yield return [new(1, 1), new(5, 4)];
        yield return [new(1, 1), new(5, 4), new(5, 3), new(12, 1), new(9, 3), new(27, 19)];
        yield return [new(3, 3), new(5, 5)];
        yield return Enumerable.Repeat(new Size(20, 20), 110);
    }
}

[TestFixture]
public class CircularCloudLayouterTests
{
    private const int ImageWidth = 800;
    private const int ImageHeight = 800;
    private static readonly Point _cloudCenter = Point.Empty;

    private CircularCloudLayouter _layouter = null!;
    private List<Rectangle> _placedRectangles = null!;

    [SetUp]
    public void Setup()
    {
        _layouter = new CircularCloudLayouter(new Point(0, 0));
        _placedRectangles = new List<Rectangle>();
    }

    [TearDown]
    public void TearDown()
    {
        if (TestContext.CurrentContext.Result.Outcome.Status != TestStatus.Failed)
            return;

        if (_placedRectangles.Count == 0)
            return;

        var testName = TestContext.CurrentContext.Test.Name;
        var path = Path.Combine(TestContext.CurrentContext.WorkDirectory, $"{testName}");

        new CircularCloudVisualizer(Color.Blue, Color.LightBlue).Save(
            _placedRectangles,
            path,
            System.Drawing.Imaging.ImageFormat.Png,
            new(ImageWidth, ImageHeight),
            _cloudCenter);

        TestContext.Progress.WriteLine($"Tag cloud visualization saved to file {path}");
    }


    [TestCaseSource(typeof(Sources), nameof(Sources.ShouldPutUncollidingRectangles))]
    public void ShouldPutUncollidingRectangles(IEnumerable<Size> sizes)
    {
        foreach (var size in sizes)
        {
            _placedRectangles.Add(_layouter.PutNextRectangle(size));
        }

        TestHelper.CheckIfRectanglesIntersect(_placedRectangles).Should().BeFalse("correctly put rectangles should not collide");
    }

    [Test]
    public void ShouldThrow_WhenRectangleSizeIsInvalid()
    {
        Size invalidSize = new(-1, -3);

        Action act = () => _layouter.PutNextRectangle(invalidSize);

        act.Should().Throw<ArgumentException>("invalid rectangle size was passed as an argument");
    }

    [TestCase(0.35)]
    public void Cloud_IsDense(double cloudDensity)
    {
        for (var i = 0; i < 110; i++)
            Put(new Size(20, 20));

        var totalRectanglesArea = _placedRectangles.Sum(r => (long)r.Width * r.Height);
        var cloudBoundingBox = GetBounds(_placedRectangles);
        var boundingBoxArea = (long)cloudBoundingBox.Width * cloudBoundingBox.Height;
        var density = (double)totalRectanglesArea / boundingBoxArea;

        density.Should().BeGreaterThan(cloudDensity, "cloud should be dense inside its bounding box.");
    }

    [Test]
    public void CloudIsCloseToCenter()
    {
        for (var i = 0; i < 80; i++)
            Put(new Size(20, 20));

        var totalArea = _placedRectangles.Sum(r => r.Width * r.Height);
        var idealRadius = Math.Sqrt(totalArea / Math.PI);
        var maxDistance = _placedRectangles.Max(r => GetDistance(GetCenter(r), _cloudCenter));

        maxDistance.Should().BeLessThanOrEqualTo(idealRadius * 2.0, "tag cloud should be close to center");
    }

    [Test]
    public void CloudHasApproximatelyCircularShape()
    {
        const int expectedQuadrantCount = 10;
        var quadrantCounts = new int[4];
        for (var i = 0; i < 110; i++)
            Put(new Size(20, 20));

        foreach (var rectangle in _placedRectangles)
        {
            var center = GetCenter(rectangle);
            int quadrant = GetQuadrant(center);

            quadrantCounts[quadrant]++;
        }

        quadrantCounts
            .Should()
            .AllSatisfy(x =>
            x.Should().BeGreaterThanOrEqualTo(expectedQuadrantCount), 
            "rectangles should be distributed around the center in all quadrants.");
    }

    private static int GetQuadrant(Point center)
    {
        if (center.X >= _cloudCenter.X)
            return center.Y < _cloudCenter.Y ? 0 : 3;
        else
            return center.Y < _cloudCenter.Y ? 1 : 2;
    }

    private Rectangle Put(Size size)
    {
        var rectangle = _layouter.PutNextRectangle(size);
        _placedRectangles.Add(rectangle);
        return rectangle;
    }

    private static Rectangle GetBounds(IReadOnlyCollection<Rectangle> rectangles)
    {
        var left = rectangles.Min(r => r.Left);
        var top = rectangles.Min(r => r.Top);
        var right = rectangles.Max(r => r.Right);
        var bottom = rectangles.Max(r => r.Bottom);

        return Rectangle.FromLTRB(left, top, right, bottom);
    }

    private static Point GetCenter(Rectangle rectangle)
    {
        return new Point(
            rectangle.Left + rectangle.Width / 2,
            rectangle.Top + rectangle.Height / 2);
    }

    private static double GetDistance(Point a, Point b)
    {
        var dx = a.X - b.X;
        var dy = a.Y - b.Y;
        return Math.Sqrt(dx * dx + dy * dy);
    }
}
