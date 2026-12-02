using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagsCloudVisualization.Layout;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public class ArchimedeanSpiralGenerator_Tests
{
    [TestCase(0)]
    [TestCase(-0.5)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    [TestCase(double.NegativeInfinity)]
    public void Constructor_InvalidSpiralStep_ThrowsArgumentOutOfRangeException(double invalidSpiralStep)
    {
        var act = () => new ArchimedeanSpiralGenerator(new Point(0, 0), spiralStep: invalidSpiralStep);

        act.Should().Throw<ArgumentOutOfRangeException>()
            .Where(ex => ex.ParamName == "spiralStep"
                         && Equals(ex.ActualValue, invalidSpiralStep)
                         && ex.Message.Contains(invalidSpiralStep.ToString()));
    }

    [TestCase(0)]
    [TestCase(-0.05)]
    [TestCase(double.NaN)]
    [TestCase(double.PositiveInfinity)]
    [TestCase(double.NegativeInfinity)]
    public void Constructor_InvalidAngleStep_ThrowsArgumentOutOfRangeException(double invalidAngleStep)
    {
        var act = () => new ArchimedeanSpiralGenerator(new Point(0, 0), angleStep: invalidAngleStep);

        act.Should().Throw<ArgumentOutOfRangeException>()
            .Where(ex => ex.ParamName == "angleStep"
                         && Equals(ex.ActualValue, invalidAngleStep)
                         && ex.Message.Contains(invalidAngleStep.ToString()));
    }

    [TestCase(0, 0)]
    [TestCase(100, -50)]
    public void GetPoints_FirstPoint_ReturnsCenter(int centerX, int centerY)
    {
        var center = new Point(centerX, centerY);
        var spiral = new ArchimedeanSpiralGenerator(center);

        var firstPoint = spiral.GetPoints().First();

        firstPoint.Should().Be(center);
    }

    [Test]
    public void GetPoints_ConsecutivePoints_DoesNotRepeat()
    {
        var spiral = new ArchimedeanSpiralGenerator(new Point(0, 0));

        var points = spiral.GetPoints().Take(200).ToList();

        for (var i = 1; i < points.Count; i++)
        {
            points[i].Should().NotBe(points[i - 1]);
        }
    }

    [Test]
    public void GetPoints_MultipleTurns_VisitsAllQuadrantsAroundCenter()
    {
        var center = new Point(50, -30);
        var spiral = new ArchimedeanSpiralGenerator(center);

        var points = spiral.GetPoints().Take(500).ToList();

        points.Should().Contain(p => p.X > center.X && p.Y > center.Y);
        points.Should().Contain(p => p.X < center.X && p.Y > center.Y);
        points.Should().Contain(p => p.X < center.X && p.Y < center.Y);
        points.Should().Contain(p => p.X > center.X && p.Y < center.Y);
    }

    [Test]
    public void GetPoints_MultiplePoints_ExpandsFromCenter()
    {
        var center = new Point(0, 0);
        var spiral = new ArchimedeanSpiralGenerator(center);
        // Округление координат до целых (Point) может давать отклонение расстояния до центра не более sqrt(2).
        var maxRoundingError = Math.Sqrt(2);

        var points = spiral.GetPoints().Take(1000).ToList();

        var maxDistance = 0.0;
        foreach (var point in points)
        {
            var distance = CloudGeometry.Distance(point, center);
            distance.Should().BeGreaterOrEqualTo(maxDistance - maxRoundingError);
            maxDistance = Math.Max(maxDistance, distance);
        }

        maxDistance.Should().BeGreaterThan(0);
    }
}