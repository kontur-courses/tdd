using System;
using System.Drawing;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public sealed class UnwindingSpiralTests
{
    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    public void Constructor_ShouldThrow_WhenDistanceBetweenTurnsIsNotPositive(double distanceBetweenTurns)
    {
        var act = () => new UnwindingSpiral(distanceBetweenTurns: distanceBetweenTurns);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("distanceBetweenTurns")
            .WithMessage("distanceBetweenTurns must be positive*");
    }

    [TestCase(0)]
    [TestCase(-1)]
    [TestCase(double.NaN)]
    public void Constructor_ShouldThrow_WhenAngleStepIsNotPositive(double angleStep)
    {
        var act = () => new UnwindingSpiral(angleStep: angleStep);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("angleStep")
            .WithMessage("angleStep must be positive*");
    }

    [TestCase(0, 0)]
    [TestCase(-20, 35)]
    public void GeneratePoints_ShouldStartAtCenter(int centerX, int centerY)
    {
        var center = new Point(centerX, centerY);
        var spiral = new UnwindingSpiral();

        var firstPoint = spiral
            .GeneratePoints(center)
            .First();

        firstPoint
            .Should()
            .Be(center);
    }

    [Test]
    public void GeneratePoints_ShouldMoveAwayFromCenterByDistanceBetweenTurnsEachTurn()
    {
        var center = new Point(10, 20);

        var spiral = new UnwindingSpiral(distanceBetweenTurns: 8, angleStep: Math.PI / 2);
        Size[] expectedOffsetsFromCenter =
        [
            new(0, 0), new(0, 2), new(-4, 0), new(0, -6),
            new(8, 0), new(0, 10), new(-12, 0), new(0, -14),
            new(16, 0)
        ];

        var expectedPoints = expectedOffsetsFromCenter.Select(offset => center + offset);

        var points = spiral
            .GeneratePoints(center)
            .Take(expectedOffsetsFromCenter.Length);

        points
            .Should()
            .Equal(expectedPoints);
    }
}
