using System.Collections;
using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class CircularCloudLayouterTests
{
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

        //Assert
        rectangle.Should().Be(new Rectangle(expectedRectangleX, expectedRectangleY, width, height));
    }

    private static IEnumerable TwoRectanglesCases
    {
        get { yield return new TestCaseData(new Size(1, 1), new Size(1, 1)).SetName("Two simple rectangles"); }
    }

    [TestCaseSource(nameof(TwoRectanglesCases))]
    public void PutNextRectangle_DoesNotOverlapsFirstRectangle(Size size1, Size size2)
    {
        //Arrange
        var zeroCenter = new Point();
        var layouter = new CircularCloudLayouter(zeroCenter, 5);
        var firstRectangle = layouter.PutNextRectangle(size1);

        //Act
        var secondRectange = layouter.PutNextRectangle(size2);

        firstRectangle.IntersectsWith(secondRectange).Should().Be(false);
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
        var rectangles = Enumerable.Range(0, count).Select(_ => layouter.PutNextRectangle(size)).ToArray();

        //Assert
        var left = rectangles.Min(r => r.Left);
        var right = rectangles.Max(r => r.Right);
        var top = rectangles.Min(r => r.Top);
        var bottom = rectangles.Max(r => r.Bottom);

        var aspectRatio = (right - left) / (double)(bottom - top);
        aspectRatio.Should().BeInRange(0.9, 1.1);

        var expectedRadius = Math.Sqrt(rectangles.Sum(r => r.Width * r.Height) / Math.PI);
        var maxRadius = rectangles.Max(r => GetFarthestCornerDistance(center, r));

        maxRadius.Should().BeInRange(expectedRadius, expectedRadius * 1.3);
    }

    private static double GetFarthestCornerDistance(Point center, Rectangle rectangle)
    {
        var dx = Math.Max(Math.Abs((double)rectangle.Left - center.X), Math.Abs((double)rectangle.Right - center.X));
        var dy = Math.Max(Math.Abs((double)rectangle.Top - center.Y), Math.Abs((double)rectangle.Bottom - center.Y));

        return Math.Sqrt(dx * dx + dy * dy);
    }
}