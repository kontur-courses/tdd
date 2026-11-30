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

    [TestCase(0, 20)]
    [TestCase(10, 0)]
    [TestCase(-10, 20)]
    public void Constructor_ShouldThrow_WhenMinSizeIsNotPositive(int minWidth, int minHeight)
    {
        var act = () => new RandomSizeGenerator(new Size(minWidth, minHeight), MaxSize, Seed);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("minSize")
            .WithMessage("Min size must be positive*");
    }

    [TestCase(9, 40)]
    [TestCase(30, 19)]
    public void Constructor_ShouldThrow_WhenMaxSizeIsLessThanMinSize(int maxWidth, int maxHeight)
    {
        var act = () => new RandomSizeGenerator(MinSize, new Size(maxWidth, maxHeight), Seed);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("maxSize")
            .WithMessage("Max size must not be less than min size*");
    }

    [Test]
    public void Generate_ShouldThrow_WhenCountIsNegative()
    {
        var generator = new RandomSizeGenerator(MinSize, MaxSize, Seed);

        var act = () => generator.Generate(-1);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("count")
            .WithMessage("Count must not be negative*");
    }

    [TestCase(0)]
    [TestCase(5)]
    public void Generate_ShouldReturnRequestedNumberOfSizes(int count)
    {
        var generator = new RandomSizeGenerator(MinSize, MaxSize, Seed);

        var sizes = generator.Generate(count);

        sizes
            .Should()
            .HaveCount(count);
    }

    [Test]
    public void Generate_ShouldReturnSizesWithinRange()
    {
        var generator = new RandomSizeGenerator(MinSize, MaxSize, Seed);

        var sizes = generator.Generate(1000);

        sizes.Should().OnlyContain(size =>
            size.Width >= MinSize.Width && size.Width <= MaxSize.Width
            && size.Height >= MinSize.Height && size.Height <= MaxSize.Height);
    }

    [Test]
    public void Generate_ShouldIncludeRangeBounds()
    {
        var generator = new RandomSizeGenerator(new Size(1, 1), new Size(2, 2), Seed);

        var sizes = generator.Generate(100);

        sizes.Select(size => size.Width).Distinct().Should().BeEquivalentTo([1, 2]);

        sizes.Select(size => size.Height).Distinct().Should().BeEquivalentTo([1, 2]);
    }

    [Test]
    public void Generate_ShouldReturnSameSizes_WhenSeedsAreEqual()
    {
        var firstGenerator = new RandomSizeGenerator(MinSize, MaxSize, Seed);

        var secondGenerator = new RandomSizeGenerator(MinSize, MaxSize, Seed);

        var firstSizes = firstGenerator.Generate(10);

        var secondSizes = secondGenerator.Generate(10);

        firstSizes.Should().Equal(secondSizes);
    }
}
