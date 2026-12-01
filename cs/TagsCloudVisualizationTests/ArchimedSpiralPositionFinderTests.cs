using System.Drawing;
using NUnit.Framework;
using TagsCloudVisualization;
using FluentAssertions;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualizationTests;

[TestFixture]
public class ArchimedSpiralPositionFinderTests
{
    private const int GridSellSize = 5;
    private static readonly Point Center = new(100, 100);

    private ArchimedSpiralPositionFinder finder;
    private IRectangleGrid grid;

    [SetUp]
    public void SetUp()
    {
        finder = new ArchimedSpiralPositionFinder(Center);
        grid = new RectangleGrid(GridSellSize);
    }

    [Test]
    public void Constructor_ShouldStoreSpiralCenter()
    {
        finder.SpiralCenter.Should().Be(new PointF(Center.X, Center.Y));
    }

    [TestCase(0, 10, TestName = "Zero Width")]
    [TestCase(10, 0, TestName = "Zero Height")]
    [TestCase(0, 0, TestName = "Zero Sides")]
    [TestCase(-1, -1, TestName = "Negative Sides")]
    [TestCase(-1, 10, TestName = "Negative Width")]
    [TestCase(10, -1, TestName = "Negative Height")]
    public void GetNextRectanglePosition_ShouldThrow_WhenSizeIsInvalid(int width, int height)
    {
        //Arrange
        var action = () => finder.GetNextRectanglePosition(new Size(width, height), grid);

        //Act+Assert
        action.Should().Throw<ArgumentOutOfRangeException>();
    }

    [TestCase(10, 6, 95, 97, TestName = "Even size")]
    [TestCase(20, 20, 90, 90, TestName = "Square")]
    [TestCase(5, 3, 98, 98, TestName = "Odd size")]
    public void GetNextRectanglePosition_ShouldPlaceFirstRectangleCenteredOnSpiralCenter_WhenGridIsEmpty(
        int width, int height, int expectedX, int expectedY)
    {
        //Act
        var position = finder.GetNextRectanglePosition(new Size(width, height), grid);

        //Assert
        position.Should().Be(new Point(expectedX, expectedY));
    }

    [TestCase(0, 0, TestName = "Zero")]
    [TestCase(-300, -200, TestName = "Negative center")]
    [TestCase(500, 10, TestName = "Positive center")]
    public void GetNextRectanglePosition_ShouldPlaceFirstRectangleAtCenter_ForAnySpiralCenter(int x, int y)
    {
        //Arrange
        var customFinder = new ArchimedSpiralPositionFinder(new Point(x, y));
        var size = new Size(20, 10);

        //Act
        var position = customFinder.GetNextRectanglePosition(size, grid);

        //Assert
        position.Should().Be(new Point(x - 10, y - 5));
    }

    [Test]
    public void GetNextRectanglePosition_ShouldNotIntersectExistingRectangle()
    {
        //Arrange
        var size = new Size(20, 10);
        var first = new Rectangle(finder.GetNextRectanglePosition(size, grid), size);
        grid.Add(first);

        //Act
        var second = new Rectangle(finder.GetNextRectanglePosition(size, grid), size);

        //Assert
        second.IntersectsWith(first).Should().BeFalse();
    }

    [Test]
    public void GetNextRectanglePosition_ShouldPlaceSecondRectangleNearFirst()
    {
        //Arrange
        var size = new Size(10, 10);
        grid.Add(new Rectangle(finder.GetNextRectanglePosition(size, grid), size));

        //Act
        var position = finder.GetNextRectanglePosition(size, grid);

        //Assert
        var rectangleCenter = new PointF(position.X + size.Width / 2f, position.Y + size.Height / 2f);
        Distance(rectangleCenter, Center).Should().BeLessThan(15);
    }

    private static double Distance(PointF a, PointF b) =>
        Math.Sqrt(Math.Pow(a.X - b.X, 2) + Math.Pow(a.Y - b.Y, 2));
}