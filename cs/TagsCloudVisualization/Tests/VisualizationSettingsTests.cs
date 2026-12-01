using System;
using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public sealed class VisualizationSettingsTests
{
    private const int Padding = 5;

    private static readonly Color[] FillColors = [Color.Red, Color.Blue];

    [TestCase(-1)]
    [TestCase(int.MinValue)]
    public void Constructor_ShouldThrow_WhenPaddingIsNegative(int padding)
    {
        var act = () => new VisualizationSettings(Color.White, Color.Black, FillColors, padding);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("padding")
            .WithMessage("Padding must not be negative*");
    }

    [Test]
    public void Constructor_ShouldAllowZeroPadding()
    {
        var act = () => new VisualizationSettings(Color.White, Color.Black, FillColors, 0);

        act.Should().NotThrow();
    }

    [Test]
    public void Constructor_ShouldThrow_WhenThereAreNoFillColors()
    {
        var act = () => new VisualizationSettings(Color.White, Color.Black, [], Padding);

        act.Should()
            .ThrowExactly<ArgumentException>()
            .WithParameterName("fillColors")
            .WithMessage("Fill colors must not be empty*");
    }

    [Test]
    public void Constructor_ShouldThrow_WhenFillColorsAreNull()
    {
        var act = () => new VisualizationSettings(Color.White, Color.Black, null, Padding);

        act.Should()
            .Throw<ArgumentNullException>()
            .WithParameterName("fillColors");
    }
}
