using System;
using System.Drawing;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Examples;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public sealed class RandomSizeGeneratorTests
{
    private const int Seed = 42;

    private static readonly Size MinSize = new(10, 20);
    private static readonly Size MaxSize = new(30, 40);

    [TestCase(0)]
    [TestCase(-10)]
    public void Generate_ShouldThrow_WhenMinWidthIsNotPositive(int minWidth)
    {
        var act = () => RandomSizeGenerator.Generate(1, MinSize with { Width = minWidth }, MaxSize, Seed);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("minSize")
            .WithMessage("Min width must be positive*");
    }

    [TestCase(0)]
    [TestCase(-20)]
    public void Generate_ShouldThrow_WhenMinHeightIsNotPositive(int minHeight)
    {
        var act = () => RandomSizeGenerator.Generate(1, MinSize with { Height = minHeight }, MaxSize, Seed);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("minSize")
            .WithMessage("Min height must be positive*");
    }

    [Test]
    public void Generate_ShouldThrow_WhenMaxWidthIsLessThanMinWidth()
    {
        var maxSize = MaxSize with { Width = MinSize.Width - 1 };

        var act = () => RandomSizeGenerator.Generate(1, MinSize, maxSize, Seed);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("maxSize")
            .WithMessage("Max width must not be less than min width*");
    }

    [Test]
    public void Generate_ShouldThrow_WhenMaxHeightIsLessThanMinHeight()
    {
        var maxSize = MaxSize with { Height = MinSize.Height - 1 };

        var act = () => RandomSizeGenerator.Generate(1, MinSize, maxSize, Seed);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("maxSize")
            .WithMessage("Max height must not be less than min height*");
    }

    [Test]
    public void Generate_ShouldThrow_WhenCountIsNegative()
    {
        var act = () => RandomSizeGenerator.Generate(-1, MinSize, MaxSize, Seed);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("count")
            .WithMessage("Count must not be negative*");
    }

    [TestCase(0)]
    [TestCase(5)]
    public void Generate_ShouldReturnRequestedNumberOfSizes(int count)
    {
        var sizes = RandomSizeGenerator.Generate(count, MinSize, MaxSize, Seed);

        sizes.Should().HaveCount(count);
    }

    [Test]
    public void Generate_ShouldReturnSizesWithinRange()
    {
        var sizes = RandomSizeGenerator.Generate(1000, MinSize, MaxSize, Seed);

        sizes.Should().OnlyContain(size =>
            size.Width >= MinSize.Width && size.Width <= MaxSize.Width
            && size.Height >= MinSize.Height && size.Height <= MaxSize.Height);
    }

    [Test]
    public void Generate_ShouldIncludeRangeBounds()
    {
        var sizes = RandomSizeGenerator.Generate(100, new Size(1, 1), new Size(2, 2), Seed);

        sizes.Select(size => size.Width).Distinct().Should().BeEquivalentTo([1, 2]);

        sizes.Select(size => size.Height).Distinct().Should().BeEquivalentTo([1, 2]);
    }

    [Test]
    public void Generate_ShouldReturnSameSizes_WhenSeedsAreEqual()
    {
        var firstSizes = RandomSizeGenerator.Generate(10, MinSize, MaxSize, Seed);

        var secondSizes = RandomSizeGenerator.Generate(10, MinSize, MaxSize, Seed);

        firstSizes.Should().Equal(secondSizes);
    }
}
