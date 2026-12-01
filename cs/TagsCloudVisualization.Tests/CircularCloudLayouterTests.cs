using System.Drawing;
using AwesomeAssertions;
using FakeItEasy;
using NUnit.Framework.Interfaces;

namespace TagsCloudVisualization.Tests;

using TagsCloudVisualization;

public class CircularCloudLayouterTests
{
    private readonly Size defaultSize = new Size(4, 2);
    private CircularCloudLayouter? layouter;

    [TestCase(6, 10, 3, 3, TestName = "Even sides")]
    [TestCase(5, 7, 0, 0, TestName = "Odd sides")]
    public void CircularCloudLayouter_PutsFirstRectangleInCenter(
        int width, int height, int centerX, int centerY)
        => AssertFirstRectangleInCenter(width, height, centerX, centerY);
    
    [TestCase(-10, 10, "rectangleSize.Width")]
    [TestCase(10, -10, "rectangleSize.Height")]
    [TestCase(10, 0, "rectangleSize.Height")]
    [TestCase(0, 10, "rectangleSize.Width")]
    public void CircularCloudLayouter_ThrowsArgumentException_IfSideIsNotPositive(
        int width, int height, string expectedParamName)
    {
        var provider = A.Fake<ICenterPointProvider>();
        layouter = new CircularCloudLayouter(provider);

        var action = () => layouter.PutNextRectangle(new Size(width, height));

        action.Should().Throw<ArgumentOutOfRangeException>()
            .Which.ParamName.Should().Be(expectedParamName);
    }

    [Test]
    public void CircularCloudLayouter_CallsProviderForFirstRectangle()
    {
        var provider = A.Fake<ICenterPointProvider>();
        layouter = new CircularCloudLayouter(provider);

        layouter.PutNextRectangle(defaultSize);

        A.CallTo(() => provider.GetNextCenterPosition()).MustHaveHappenedOnceExactly();
    }

    [Test]
    public void CircularCloudLayouter_PutsSecondRectangleAtProviderPoint_WhenNoIntersection()
    {
        var provider = A.Fake<ICenterPointProvider>();
        var firstCenter = new Point(5, 5);
        var size = new Size(4, 4);
        var farawayPoint = new Point(100, 100);
        A.CallTo(() => provider.GetNextCenterPosition())
            .ReturnsNextFromSequence(
                firstCenter,
                farawayPoint
            );
        layouter = new CircularCloudLayouter(provider);

        _ = layouter.PutNextRectangle(size);
        var secondRectangle = layouter.PutNextRectangle(size);

        secondRectangle.GetCenter().Should().Be(farawayPoint);
        A.CallTo(() => provider.GetNextCenterPosition()).MustHaveHappenedTwiceExactly();
    }

    [Test]
    public void CircularCloudLayouter_PutsRectanglesWithoutIntersection()
    {
        layouter = new CircularCloudLayouter(new Point(0, 0));
        var smallSize = new Size(50, 50);
        var bigSize = new Size(200, 200);
        var rectanglesAmount = 100;

        var rectangles = new List<Rectangle>();
        for (var i = 0; i < rectanglesAmount * 2; i++)
        {
            rectangles.Add(layouter.PutNextRectangle(smallSize));
            rectangles.Add(layouter.PutNextRectangle(bigSize));
        }

        for (var i = 0; i < rectangles.Count; i++)
            for (var j = i + 1; j < rectangles.Count; j++)
                rectangles[i].IntersectsWith(rectangles[j]).Should().BeFalse();
    }

    [TearDown]
    public void TearDown()
    {
        var context = TestContext.CurrentContext;
        
        if (layouter == null)
            return;
        
        if (context.Result.Outcome.Status != TestStatus.Failed) 
            return;
        
        var directory = TestContext.CurrentContext.WorkDirectory;
        var testImagesDirectory = "failed-layouts";
        var testName = TestContext.CurrentContext.Test.Name;
        var path = Path.Combine(directory, testImagesDirectory, testName + ".png");
        var renderer = new TagCloudRenderer();
        if (renderer.TryDraw(layouter.GetInsertedRectangles(), path))
            TestContext.Progress.WriteLine($"Tag cloud visualization saved to file {path}");
    }

    private static void AssertFirstRectangleInCenter(
        int width, int height, int centerX, int centerY)
    {
        var provider = A.Fake<ICenterPointProvider>();
        A.CallTo(() => provider.GetNextCenterPosition()).Returns(new Point(centerX, centerY));
        var layouter = new CircularCloudLayouter(provider);
        var expectedRect = new Rectangle(centerX - width / 2, centerY - height / 2, width, height);

        var actualRect = layouter.PutNextRectangle(new Size(width, height));

        actualRect.Should().Be(expectedRect);
    }
}