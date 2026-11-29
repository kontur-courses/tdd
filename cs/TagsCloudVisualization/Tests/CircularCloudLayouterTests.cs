using System;
using System.Drawing;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public sealed class CircularCloudLayouterTests
{
    private static readonly Point DefaultCenter = new(400, 300);

    private CircularCloudLayouter layouter;

    [SetUp]
    public void SetUp()
    {
        layouter = new CircularCloudLayouter(DefaultCenter);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void PutNextRectangle_ShouldThrow_WhenWidthIsNotPositive(int width)
    {
        var act = () => layouter.PutNextRectangle(new Size(width, 10));

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("rectangleSize")
            .WithMessage("Rectangle width must be positive*");
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void PutNextRectangle_ShouldThrow_WhenHeightIsNotPositive(int height)
    {
        var act = () => layouter.PutNextRectangle(new Size(10, height));

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("rectangleSize")
            .WithMessage("Rectangle height must be positive*");
    }

    [TestCase(0, 0)]
    [TestCase(150, 80)]
    [TestCase(-150, -80)]
    public void PutNextRectangle_ShouldPlaceFirstRectangleCenterAtCloudCenter(int centerX,
        int centerY)
    {
        layouter = new CircularCloudLayouter(new Point(centerX, centerY));

        var expected = new Rectangle(centerX - 15, centerY - 10, 30, 20);

        var rectangle = layouter.PutNextRectangle(new Size(30, 20));

        rectangle.Should().Be(expected);
    }

    [Test]
    public void PutNextRectangle_ShouldReturnRectanglesOfRequestedSizes()
    {
        Size[] sizes = [new(30, 20), new(1, 1), new(5, 40), new(25, 25)];

        var rectangles = sizes.Select(layouter.PutNextRectangle).ToList();

        rectangles.Select(rectangle => rectangle.Size).Should().Equal(sizes);
    }
}
