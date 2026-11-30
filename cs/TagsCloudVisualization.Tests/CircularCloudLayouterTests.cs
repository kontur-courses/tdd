using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using TagsCloudVisualization;

namespace TagsCloudVisualization.Tests;

public class CircularCloudLayouterTests
{
    private readonly List<Rectangle> placedRectangles = new();

    [SetUp]
    public void ResetPlacedRectangles()
    {
        placedRectangles.Clear();
    }

    private Rectangle PlaceRectangle(CircularCloudLayouter layouter, Size size)
    {
        var rectangle = layouter.PutNextRectangle(size);
        placedRectangles.Add(rectangle);

        return rectangle;
    }

    [Test]
    public void ShouldCenterFirstRectangle_WhenFirstRectangleIsPlaced()
    {
        var rectangleSize = new Size(40, 20);
        var expectedRectangle = new Rectangle(80, 90, 40, 20);
        var layouter = CreateLayouter();

        var rectangle = PlaceRectangle(layouter, rectangleSize);

        Assert.That(rectangle, Is.EqualTo(expectedRectangle));
    }

    [Test]
    public void ShouldNotIntersectFirstRectangle_WhenSecondRectangleIsPlaced()
    {
        var layouter = CreateLayouter();

        var first = PlaceRectangle(layouter, new Size(40, 20));
        var second = PlaceRectangle(layouter, new Size(30, 10));

        Assert.That(second.IntersectsWith(first), Is.False);
    }

    [Test]
    public void ShouldNotIntersectPreviouslyPlacedRectangles_WhenSeveralArePlaced()
    {
        var layouter = CreateLayouter();

        var sizes = new[]
        {
            new Size(40, 20),
            new Size(30, 10),
            new Size(25, 30),
            new Size(15, 15),
            new Size(50, 10)
        };

        var rectangles = new List<Rectangle>();

        foreach (var size in sizes)
            rectangles.Add(PlaceRectangle(layouter, size));

        AssertNoIntersections(rectangles);
    }

    [Test]
    public void ShouldProduceApproximatelySquareCloud_WhenEqualSquaresArePlaced()
    {
        const int rectangleCount = 50;
        var rectangleSize = new Size(20, 20);
        var center = new Point(500, 500);
        var layouter = CreateLayouter(center);

        var rectangles = PlaceRectangles(
            layouter,
            rectangleSize,
            rectangleCount);

        var bounds = GetBoundingRectangle(rectangles);
        var aspectRatio = (double)bounds.Width / bounds.Height;
        var cloudCenterX = bounds.Left + bounds.Width / 2.0;
        var cloudCenterY = bounds.Top + bounds.Height / 2.0;

        // Допускается небольшая асимметрия из-за дискретного размещения на спирали, но не явно вытянутые облака
        Assert.That(aspectRatio, Is.InRange(0.85, 1.18));
        Assert.That(cloudCenterX, Is.EqualTo(center.X).Within(rectangleSize.Width));
        Assert.That(cloudCenterY, Is.EqualTo(center.Y).Within(rectangleSize.Height));
    }

    [Test]
    public void ShouldKeepCloudDense_WhenEqualSquaresArePlaced()
    {
        const int rectangleCount = 50;
        var rectangleSize = new Size(20, 20);
        var layouter = CreateLayouter(new Point(500, 500));

        var rectangles = PlaceRectangles(
            layouter,
            rectangleSize,
            rectangleCount);

        AssertNoIntersections(rectangles);

        var bounds = GetBoundingRectangle(rectangles);
        var occupiedArea = rectangles.Sum(
            rectangle => (long)rectangle.Width * rectangle.Height);

        var boundingArea = (long)bounds.Width * bounds.Height;
        var density = (double)occupiedArea / boundingArea;

        // Раскладка из 50 квадратов имеет плотность примерно 0.69, поэтому поставил порог в 0.55 как запас
        Assert.That(density, Is.GreaterThanOrEqualTo(0.55));
    }

    [Test]
    public void ShouldPlaceSecondRectangleAdjacentToFirst_WhenFreeSpaceIsAvailable()
    {
        var layouter = CreateLayouter();

        var first = PlaceRectangle(layouter, new Size(40, 20));
        var second = PlaceRectangle(layouter, new Size(30, 10));

        var shareHorizontalEdge =
            (first.Bottom == second.Top || second.Bottom == first.Top) &&
            first.Left < second.Right &&
            first.Right > second.Left;

        var shareVerticalEdge =
            (first.Right == second.Left || second.Right == first.Left) &&
            first.Top < second.Bottom &&
            first.Bottom > second.Top;

        Assert.That(shareHorizontalEdge || shareVerticalEdge, Is.True);
    }

    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(-1, 10)]
    [TestCase(10, -1)]
    public void ShouldThrowArgumentOutOfRangeException_WhenRectangleDimensionsAreNotPositive(int width, int height)
    {
        var layouter = CreateLayouter();

        var exception = Assert.Throws<ArgumentOutOfRangeException>(() => PlaceRectangle(layouter, new Size(width, height)));

        Assert.That(exception!.ParamName, Is.EqualTo("rectangleSize"));
        Assert.That(exception.Message, Does.Contain("Rectangle dimensions must be positive."));
    }

    [Test]
    public void ShouldNotChangeLayout_WhenRectangleSizeIsInvalid()
    {
        var layouter = CreateLayouter();

        Assert.Throws<ArgumentOutOfRangeException>(
            () => PlaceRectangle(layouter, new Size(0, 20)));

        var rectangle = PlaceRectangle(layouter, new Size(40, 20));

        Assert.That(rectangle, Is.EqualTo(new Rectangle(80, 90, 40, 20)));
    }

    [Test]
    public void ShouldNotIntersectPreviouslyPlacedRectangles_WhenCenterIsNegativeAndSizesVary()
    {
        var layouter = CreateLayouter(new Point(-100, -100));

        var sizes = new[]
        {
            new Size(20, 20),
            new Size(80, 40),
            new Size(140, 30),
            new Size(15, 90),
            new Size(48, 48),
            new Size(200, 100)
        };

        var rectangles = new List<Rectangle>();

        foreach (var size in sizes)
            rectangles.Add(PlaceRectangle(layouter, size));

        AssertNoIntersections(rectangles);
    }

    [Test]
    public void ShouldNotIntersectPreviouslyPlacedRectangles_WhenManyArePlaced()
    {
        const int rectangleCount = 240;
        var layouter = CreateLayouter(new Point(-500, -500));

        var rectangles = PlaceRectangles(
            layouter,
            new Size(20, 20),
            rectangleCount);

        AssertNoIntersections(rectangles);
    }
    
    [Test]
    public void ShouldThrowArgumentException_WhenFirstRectangleCannotBeRepresentedAtCenter()
    {
        var layouter = CreateLayouter(new Point(int.MinValue, 0));

        var exception = Assert.Throws<ArgumentException>(
            () => PlaceRectangle(layouter, new Size(2, 2)));

        Assert.That(exception!.ParamName, Is.EqualTo("rectangleSize"));
        Assert.That(exception.Message, Does.Contain("The rectangle cannot be represented at the specified center"));
    }

    [Test]
    [Timeout(10000)]
    public void ShouldPlaceSmallRectangleWithoutIntersection_WhenExistingRectangleIsMuchLarger()
    {
        var layouter = CreateLayouter(new Point(0, 0));

        var largeRectangle = PlaceRectangle(layouter, new Size(10_000_000, 10_000_000));
        var smallRectangle = PlaceRectangle(layouter, new Size(1, 1));

        Assert.That(smallRectangle.IntersectsWith(largeRectangle), Is.False);
    }

    [TearDown]
    public void SaveVisualizationWhenTestFails()
    {
        var context = TestContext.CurrentContext;

        if (context.Result.Outcome.Status != TestStatus.Failed ||
            placedRectangles.Count == 0)
            return;

        var fileName = $"{MakeSafeFileName(context.Test.Name)}.svg";
        var directory = Path.Combine(
            context.WorkDirectory,
            "TagCloudVisualizations");

        var filePath = Path.Combine(directory, fileName);

        try
        {
            TagCloudSvgRenderer.Save(
                placedRectangles,
                filePath,
                context.Test.Name);

            TestContext.Progress.WriteLine(
                $"Tag cloud visualization saved to file {filePath}");
        }
        catch (Exception exception)
        {
            TestContext.Progress.WriteLine(
                $"Failed to save tag cloud visualization: {exception.Message}");
        }
    }

    private static string MakeSafeFileName(string name)
    {
        var invalidCharacters = Path.GetInvalidFileNameChars();

        return string.Concat(name.Select(
            character => Array.IndexOf(invalidCharacters, character) >= 0
                ? '_'
                : character));
    }

    private static CircularCloudLayouter CreateLayouter(Point? center = null)
    {
        return new CircularCloudLayouter(center ?? new Point(100, 100));
    }

    private Rectangle[] PlaceRectangles(CircularCloudLayouter layouter, Size size, int count)
    {
        var rectangles = new Rectangle[count];

        for (var i = 0; i < count; i++)
            rectangles[i] = PlaceRectangle(layouter, size);

        return rectangles;
    }

    private static Rectangle GetBoundingRectangle(IReadOnlyCollection<Rectangle> rectangles)
    {
        var left = rectangles.Min(rectangle => rectangle.Left);
        var top = rectangles.Min(rectangle => rectangle.Top);
        var right = rectangles.Max(rectangle => rectangle.Right);
        var bottom = rectangles.Max(rectangle => rectangle.Bottom);

        return Rectangle.FromLTRB(left, top, right, bottom);
    }

    private static void AssertNoIntersections(IReadOnlyList<Rectangle> rectangles)
    {
        for (var i = 0; i < rectangles.Count; i++)
        {
            for (var j = i + 1; j < rectangles.Count; j++)
            {
                Assert.That(rectangles[i].IntersectsWith(rectangles[j]), Is.False, $"Rectangles {i} and {j} intersect.");
            }
        }
    }
}
