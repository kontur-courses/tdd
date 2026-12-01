using System.Drawing;
using FluentAssertions;
using Moq;
using Moq.Language.Flow;
using NUnit.Framework.Interfaces;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTests;

public class CircularCloudLayouterTests
{
    private ISetup<IPointGenerator, IEnumerable<Point>> pointGeneratorSetup;
    private Mock<IPointGenerator> pointGenerator;
    private readonly List<Rectangle> placedRectangles = new();

    [SetUp]
    public void Setup()
    {
        pointGenerator = new Mock<IPointGenerator>();
        pointGeneratorSetup = pointGenerator.Setup(p => p.Generate(It.IsAny<Point>()));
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

        var path = Path.Combine(context.WorkDirectory, $"cloud-{context.Test.ID}.png");
        new CloudRenderer().Save(placedRectangles, path);
        TestContext.Progress.WriteLine($"Tag cloud visualization saved to file {path}");
    }

    [Test]
    public void PutNextRectangle_ShouldCenterRectangleOnFirstCandidate_WhenLayoutIsEmpty()
    {
        var center = new Point(100, 80);
        var size = new Size(20, 10);
        pointGeneratorSetup.Returns(new[] { center });
        var expected = new Rectangle(90, 75, 20, 10);
        var sut = new CircularCloudLayouter(center, pointGenerator.Object);

        var actual = Place(sut, size);

        actual.Should().Be(expected);
    }

    [Test]
    public void PutNextRectangle_ShouldSkipCandidate_WhenOverlap()
    {
        var center = new Point(100, 80);
        var size = new Size(10, 10);
        pointGeneratorSetup.Returns(new[] { center, new Point(105, 80), new Point(120, 80) });
        var expected = new Rectangle(115, 75, 10, 10);
        var sut = new CircularCloudLayouter(center, pointGenerator.Object);
        Place(sut, size);

        var actual = Place(sut, size);

        actual.Should().Be(expected);
    }

    [Test]
    public void PutNextRectangle_ShouldPutRectangle_WhenTouchEdges()
    {
        var center = new Point(100, 80);
        var size = new Size(10, 10);
        pointGeneratorSetup.Returns(new[]
        {
            center,
            new Point(110, 80)
        });
        var expected = new Rectangle(105, 75, 10, 10);
        var sut = new CircularCloudLayouter(center, pointGenerator.Object);
        Place(sut, size);

        var actual = Place(sut, size);

        actual.Should().Be(expected);
    }
    
    [Test]
    public void PutNextRectangle_ShouldSkipCandidate_WhenItOverlapsTheFirstRectangle()
    {
        var center = new Point(100, 80);
        var size = new Size(10, 10);
        pointGeneratorSetup.Returns(new[]
        {
            center,
            new Point(120, 80),
            new Point(140, 80)
        });

        var sut = new CircularCloudLayouter(center, pointGenerator.Object);
        Place(sut, size);
        Place(sut, size);
        var expected = new Rectangle(135, 75, 10, 10);

        var actual = Place(sut, size);

        actual.Should().Be(expected);
    }
    
    [Test]
    public void PutNextRectangle_ShouldPickFirst_WhenTwoFree()
    {
        var center = new Point(100, 80);
        var size = new Size(10, 10);
        pointGeneratorSetup.Returns(new[]
        {
            center,
            new Point(130, 80),
            new Point(120, 80)
        });

        var sut = new CircularCloudLayouter(center, pointGenerator.Object);
        Place(sut, size);
        var expected = new Rectangle(125, 75, 10, 10);

        var actual = Place(sut, size);

        actual.Should().Be(expected);
    }
}