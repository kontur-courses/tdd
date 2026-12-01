using System.Collections;
using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using SkiaSharp;
using TagsCloudVisualization;
using TagsCloudVisualization.Interfaces;
using TagsCloudVisualization.Visualizer;
using System.Runtime.CompilerServices;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class CircularCloudLayouterTests
{
    private readonly IRectangleVisualizer visualizer = new SkiaRectangleVisualizer();
    private List<MarkedRectangle> markedRectangles;

    private enum RectangleStatus
    {
        Actual,
        Expected
    }

    private MarkedRectangle MarkRectangle(Rectangle rectangle, RectangleStatus status) => status switch
    {
        RectangleStatus.Actual => new MarkedRectangle(rectangle, SKColors.PaleVioletRed),
        RectangleStatus.Expected => new MarkedRectangle(rectangle, SKColors.Aquamarine),
        _ => throw new ArgumentOutOfRangeException(nameof(status), status, null),
    };

    [SetUp]
    public void SetUp()
    {
        markedRectangles = [];
    }

    [TestCase(0, 0, 1, 1, 0, 0)]
    [TestCase(100, 200, 35, 8, 82, 196)]
    public void CircularCloudLayouter_PlacesFirstRectangle(int centerX, int centerY, int width, int height,
        int expectedRectangleX, int expectedRectangleY)
    {
        //Arrange
        var zeroCenter = new Point(centerX, centerY);
        var layouter = new CircularCloudLayouter(zeroCenter, 5);
        var size = new Size(width, height);

        //Act
        var rectangle = layouter.PutNextRectangle(size);
        markedRectangles.Add(MarkRectangle(rectangle, RectangleStatus.Actual));

        //Assert
        var expected = new Rectangle(expectedRectangleX, expectedRectangleY, width, height);
        markedRectangles.Add(MarkRectangle(expected, RectangleStatus.Expected));
        rectangle.Should().Be(expected);
    }

    private static IEnumerable TwoRectanglesCases
    {
        get { yield return new TestCaseData(new Size(3, 3), new Size(3, 3)).SetName("Two simple rectangles"); }
    }

    [TestCaseSource(nameof(TwoRectanglesCases))]
    public void PutNextRectangle_DoesNotOverlapsFirstRectangle(Size size1, Size size2)
    {
        //Arrange
        var zeroCenter = new Point();
        var layouter = new CircularCloudLayouter(zeroCenter, 5);
        var firstRectangle = layouter.PutNextRectangle(size1);
        markedRectangles.Add(MarkRectangle(firstRectangle, RectangleStatus.Expected));

        //Act
        var secondRectangle = layouter.PutNextRectangle(size2);
        markedRectangles.Add(MarkRectangle(secondRectangle, RectangleStatus.Actual));

        firstRectangle.IntersectsWith(secondRectangle).Should().Be(false);
    }

    [Test]
    public void PutNextRectangle_FormsApproximatelyCircularCloud()
    {
        //Arrange
        var center = new Point(0, 0);
        var layouter = new CircularCloudLayouter(center);
        var size = new Size(10, 10);
        const int count = 100;

        //Act
        var actualRectangles = Enumerable.Range(0, count).Select(_ => layouter.PutNextRectangle(size)).ToArray();
        markedRectangles.AddRange(actualRectangles.Select(r => MarkRectangle(r, RectangleStatus.Actual)));

        //Assert
        var bounds = actualRectangles.Aggregate(Rectangle.Union);
        var aspectRatio = bounds.Width / (double)bounds.Height;
        aspectRatio.Should().BeInRange(0.9, 1.1);

        var expectedRadius = Math.Sqrt(actualRectangles.Sum(r => r.Width * r.Height) / Math.PI);
        var maxRadius = actualRectangles.Max(r => GetFarthestCornerDistance(center, r));

        maxRadius.Should().BeInRange(expectedRadius, expectedRadius * 1.3);
    }

    private static double GetFarthestCornerDistance(Point center, Rectangle rectangle)
    {
        var dx = Math.Max(Math.Abs((double)rectangle.Left - center.X), Math.Abs((double)rectangle.Right - center.X));
        var dy = Math.Max(Math.Abs((double)rectangle.Top - center.Y), Math.Abs((double)rectangle.Bottom - center.Y));

        return Math.Sqrt(dx * dx + dy * dy);
    }

    [TearDown]
    public void AttachPictureOnFailure()
    {
        var context = TestContext.CurrentContext;
        if (context.Result.Outcome.Status != TestStatus.Failed) return;

        var imagesDirectory = GetImagesDirectory();
        Directory.CreateDirectory(imagesDirectory);

        var fileName = $"visualization-{context.Test.Name}-{Guid.NewGuid():N}.png";
        var path = Path.Combine(imagesDirectory, fileName);
        TestContext.Out.WriteLine($"Картинку можно посмотреть здесь: {path}");
        visualizer.VisualizeMarkedRectangles(path, markedRectangles);
    }

    private static string GetImagesDirectory([CallerFilePath] string sourceFile = "")
        => Path.Combine(Path.GetDirectoryName(sourceFile)!, "Images");
}