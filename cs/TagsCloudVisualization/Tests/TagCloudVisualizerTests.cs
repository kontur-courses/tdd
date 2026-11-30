using System;
using System.Drawing;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public sealed class TagCloudVisualizerTests
{
    private const int Padding = 5;

    private static readonly VisualizationSettings Settings = new(
        BackgroundColor: Color.White,
        BorderColor: Color.Black,
        FillColors: [Color.Red, Color.Blue],
        Padding: Padding);

    private TagCloudVisualizer visualizer;

    [SetUp]
    public void SetUp()
    {
        visualizer = new TagCloudVisualizer(Settings);
    }

    [Test]
    public void Constructor_ShouldThrow_WhenPaddingIsNegative()
    {
        var settings = Settings with { Padding = -1 };

        var act = () => new TagCloudVisualizer(settings);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("settings")
            .WithMessage("Padding must not be negative*");
    }

    [Test]
    public void Constructor_ShouldThrow_WhenThereAreNoFillColors()
    {
        var settings = Settings with { FillColors = [] };

        var act = () => new TagCloudVisualizer(settings);

        act.Should()
            .ThrowExactly<ArgumentException>()
            .WithParameterName("settings")
            .WithMessage("Fill colors must not be empty*");
    }

    [Test]
    public void Draw_ShouldThrow_WhenThereAreNoRectangles()
    {
        var act = () => visualizer.Draw([]);

        act.Should()
            .ThrowExactly<ArgumentException>()
            .WithParameterName("rectangles")
            .WithMessage("There are no rectangles to draw*");
    }

    [Test]
    public void Draw_ShouldCreateImageOfCloudSizeWithPadding()
    {
        Rectangle[] rectangles = [new(-10, -10, 20, 30), new(10, 0, 15, 10)];

        var cloudSize = new Size(35, 30);
        var expectedSize = cloudSize + new Size(2 * Padding, 2 * Padding);

        using var image = visualizer.Draw(rectangles);

        image.Size
            .Should()
            .Be(expectedSize);
    }

    [Test]
    public void Draw_ShouldFillBackgroundWithBackgroundColor()
    {
        var rectangle = new Rectangle(0, 0, 10, 10);

        using var image = visualizer.Draw([rectangle]);

        image
            .GetPixel(0, 0)
            .ToArgb()
            .Should()
            .Be(Settings.BackgroundColor.ToArgb());
    }

    [Test]
    public void Draw_ShouldFillRectanglesWithFillColorsInTurn()
    {
        Rectangle[] rectangles = [new(0, 0, 10, 10), new(10, 0, 10, 10), new(20, 0, 10, 10)];

        var expectedColors = new[] { Color.Red, Color.Blue, Color.Red }.Select(color => color.ToArgb());

        using var image = visualizer.Draw(rectangles);

        var colors = rectangles.Select(rectangle => GetCloudPixel(image, rectangle.GetCenter()).ToArgb());

        colors
            .Should()
            .Equal(expectedColors);
    }

    [Test]
    public void Draw_ShouldOutlineRectanglesWithBorderColor()
    {
        var rectangle = new Rectangle(0, 0, 10, 10);
        Point[] corners = [new(0, 0), new(9, 0), new(0, 9), new(9, 9)];

        using var image = visualizer.Draw([rectangle]);

        var cornerColors = corners.Select(corner => GetCloudPixel(image, corner).ToArgb());

        cornerColors
            .Should()
            .OnlyContain(color => color == Settings.BorderColor.ToArgb());
    }

    private static Color GetCloudPixel(Bitmap image, Point cloudPoint)
    {
        return image.GetPixel(cloudPoint.X + Padding, cloudPoint.Y + Padding);
    }
}
