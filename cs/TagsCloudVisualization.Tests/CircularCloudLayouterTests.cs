using System.Drawing;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace TagsCloudVisualization.Tests;

public class CircularCloudLayouterTests
{
    [TestCase(100, 100, 90, 95)]
    [TestCase(0, 0, -10, -5)]
    [TestCase(-30, 40, -40, 35)]
    public void PlacesFirstRectangleAtCloudCenter(
        int centerX, int centerY, int expectedX, int expectedY)
    {
        var layouter = new CircularCloudLayouter(new Point(centerX, centerY));
        var rectangle = Place(layouter, new Size(20, 10));
        var expected = new Rectangle(expectedX, expectedY, 20, 10);

        Assert.That(rectangle, Is.EqualTo(expected));
    }

    [TestCase(20, 10)]
    [TestCase(60, 30)]
    public void PlacesSecondRectangleWithoutOverlap(int width, int height)
    {
        var layouter = new CircularCloudLayouter(new Point(100, 100));
        var rectangle1 = Place(layouter, new Size(20, 10));
        var rectangle2 = Place(layouter, new Size(width, height));
        Assert.That(rectangle1.IntersectsWith(rectangle2), Is.False);
        // Assert.Fail("Проверка сохранения картинки при падении теста");
    }
    
    [TestCase(0, 10)]
    [TestCase(-1, 10)]
    [TestCase(20, 0)]
    [TestCase(20, -1)]
    public void RejectsNonPositiveRectangleDimensions(int width, int height)
    {
        var layouter = new CircularCloudLayouter(new Point(100, 100));
        
        Assert.Throws<ArgumentOutOfRangeException>(() => Place(layouter, new Size(width, height)));
    }
    
    [Test]
    public void SpreadsRectanglesAlongBothAxes()
    {
        var layouter = new CircularCloudLayouter(new Point(100, 100));

        var rectangles = new Rectangle[8];
        for (var i = 0; i < 8; i++)
        {
            rectangles[i] = Place(layouter, new Size(100, 100));
        }
        
        Assert.That(rectangles.Select(r => r.X).Distinct().Count(), Is.GreaterThan(1));
        Assert.That(rectangles.Select(r => r.Y).Distinct().Count(), Is.GreaterThan(1));
    }
    
    [Test]
    public void KeepsGapBetweenAllRectangles()
    {
        var layouter = new CircularCloudLayouter(new Point(100, 100));
        Size[] sizes = [new(20, 10), new(60, 30), new(10, 40), new(30, 20)];
        var rectangles = new Rectangle[sizes.Length];

        for (var i = 0; i < sizes.Length; i++)
            rectangles[i] = Place(layouter, sizes[i]);

        for (var i = 0; i < rectangles.Length; i++)
        {
            for (var j = i + 1; j < rectangles.Length; j++)
            {
                var first = rectangles[i];
                var second = rectangles[j];

                var horizontalGap = Math.Max(first.Left, second.Left)
                                    - Math.Min(first.Right, second.Right);
                var verticalGap = Math.Max(first.Top, second.Top)
                                  - Math.Min(first.Bottom, second.Bottom);

                Assert.That(Math.Max(horizontalGap, verticalGap), Is.GreaterThanOrEqualTo(2),
                    $"Rectangles {i + 1} and {j + 1} are too close.");
            }
        }
    }
    
    [TestCase(20, 10)]
    [TestCase(13, 27)]
    public void PreservesRectangleSizeWhenPlacingAwayFromCenter(int width, int height)
    {
        var layouter = new CircularCloudLayouter(new Point(100, 100));
        Place(layouter, new Size(20, 20));
        
        var size = new Size(width, height);
        var rectangle = Place(layouter, size);

        Assert.That(rectangle.Size, Is.EqualTo(size));
    }
    
    [Test]
    public void FormsBalancedCloudAroundCenter()
    {
        var layouter = new CircularCloudLayouter(new Point(100, 100));
        var size = new Size(20, 20);
        var rectangles = new Rectangle[25];

        for (var i = 0; i < rectangles.Length; i++)
            rectangles[i] = Place(layouter, size);

        var first = rectangles[0];
        var left = rectangles.Min(r => r.Left);
        var right = rectangles.Max(r => r.Right);
        var top = rectangles.Min(r => r.Top);
        var bottom = rectangles.Max(r => r.Bottom);
        var width = right - left;
        var height = bottom - top;

        Assert.Multiple(() =>
        {
            Assert.That(left, Is.LessThan(first.Left));
            Assert.That(right, Is.GreaterThan(first.Right));
            Assert.That(top, Is.LessThan(first.Top));
            Assert.That(bottom, Is.GreaterThan(first.Bottom));
            Assert.That(Math.Max(width, height), Is.LessThanOrEqualTo(1.5 * Math.Min(width, height)));
        });
    }
    
    private readonly List<Rectangle> placedRectangles = new();

    [SetUp]
    public void ClearLayout()
    {
        placedRectangles.Clear();
    }

    private Rectangle Place(CircularCloudLayouter layouter, Size size)
    {
        var rectangle = layouter.PutNextRectangle(size);
        placedRectangles.Add(rectangle);
        return rectangle;
    }
    
    [TearDown]
    public void SaveLayoutOnFailure()
    {
        var context = TestContext.CurrentContext;

        if (context.Result.Outcome.Status != TestStatus.Failed)
            return;

        var directory = Path.Combine(context.WorkDirectory, "failed-layouts");
        Directory.CreateDirectory(directory);

        var path = Path.Combine(directory, $"tag-cloud-{Guid.NewGuid():N}.png");

        CloudRenderer.RenderPng(placedRectangles, path);
        TestContext.Out.WriteLine($"Tag cloud visualization saved to file {path}");
    }
}
