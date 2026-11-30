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

        center.Should().Be(new Point(5, 40));
    }

    [Test]
    public void GetCenter_ShouldRoundCoordinatesDown_WhenSidesAreOdd()
    {
        var rectangle = new Rectangle(0, 0, 5, 7);

        var center = rectangle.GetCenter();

        center.Should().Be(new Point(2, 3));
    }
}
