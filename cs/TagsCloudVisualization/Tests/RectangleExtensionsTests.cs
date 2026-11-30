using System;
using System.Drawing;
using FluentAssertions;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public sealed class RectangleExtensionsTests
{
    [Test]
    public void GetCenter_ShouldReturnMiddlePointOfRectangle()
    {
        var rectangle = new Rectangle(-10, 20, 30, 40);

        var center = rectangle.GetCenter();

        center
            .Should()
            .Be(new Point(5, 40));
    }

    [Test]
    public void GetCenter_ShouldRoundCoordinatesDown_WhenSidesAreOdd()
    {
        var rectangle = new Rectangle(0, 0, 5, 7);

        var center = rectangle.GetCenter();

        center
            .Should()
            .Be(new Point(2, 3));
    }

    [Test]
    public void GetBoundingBox_ShouldReturnSmallestRectangleContainingAllRectangles()
    {
        Rectangle[] rectangles = [new(0, 0, 10, 10), new(-5, 20, 10, 5), new(30, -10, 5, 5)];

        var expected = Rectangle.FromLTRB(-5, -10, 35, 25);

        var boundingBox = rectangles.GetBoundingBox();

        boundingBox
            .Should()
            .Be(expected);
    }

    [Test]
    public void GetBoundingBox_ShouldReturnSameRectangle_WhenThereIsOnlyOne()
    {
        var rectangle = new Rectangle(3, 4, 5, 6);

        var boundingBox = new[] { rectangle }.GetBoundingBox();

        boundingBox.Should().Be(rectangle);
    }

    [Test]
    public void GetBoundingBox_ShouldThrow_WhenThereAreNoRectangles()
    {
        var act = () => Array.Empty<Rectangle>().GetBoundingBox();

        act.Should()
            .ThrowExactly<ArgumentException>()
            .WithParameterName("rectangles")
            .WithMessage("Bounding box of no rectangles is undefined*");
    }
}
