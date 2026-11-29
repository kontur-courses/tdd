using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Examples;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public sealed class CircularCloudLayouterTests
{
    private const int Seed = 2026;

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

    [TestCaseSource(nameof(ManyRectanglesCases))]
    public void PutNextRectangle_ShouldPlaceRectanglesWithoutIntersections(IReadOnlyList<Size> sizes)
    {
        var rectangles = sizes.Select(layouter.PutNextRectangle).ToList();

        var intersectingPairs = rectangles
            .SelectMany((first, index) => rectangles
                .Skip(index + 1)
                .Where(second => first.IntersectsWith(second))
                .Select(second => (first, second)));
        intersectingPairs.Should().BeEmpty();
    }

    private static IEnumerable<TestCaseData> ManyRectanglesCases()
    {
        var randomSizes = new RandomSizeGenerator(new Size(10, 10), new Size(100, 60),
            Seed).Generate(300);

        yield return new TestCaseData(Enumerable.Repeat(new Size(20, 20), 200).ToList())
            .SetName("{m}(200 equal squares)");
        yield return new TestCaseData(Enumerable.Repeat(new Size(60, 20), 200).ToList())
            .SetName("{m}(200 equal horizontal rectangles)");
        yield return new TestCaseData(Enumerable.Repeat(new Size(20, 60), 200).ToList())
            .SetName("{m}(200 equal vertical rectangles)");
        yield return new TestCaseData(randomSizes)
            .SetName("{m}(300 random rectangles)");
        yield return new TestCaseData(randomSizes.OrderByDescending(size => size.Width * size.Height).ToList())
            .SetName("{m}(300 random rectangles from largest to smallest)");
    }
}
