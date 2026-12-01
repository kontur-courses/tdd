using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagCloudVisualization.Geometry;

namespace TagCloudVisualization.Tests;

[TestFixture]
public class ArchimedeanSpiral_Should
{
    private static readonly Point Center = new(10, 20);

    [Test]
    public void GetPoints_FirstPoint_IsSpiralCenter()
    {
        var spiral = new ArchimedeanSpiral(Center);

        var first = spiral.GetPoints().First();

        first.Should().Be(Center, because: "первая точка спирали должна совпадать с её центром");
    }

    [Test]
    public void GetPoints_FarPoints_AreFurtherFromCenterThanNearPoints()
    {
        var spiral = new ArchimedeanSpiral(Center);

        var points = spiral.GetPoints().Take(5000).ToArray();

        Distance(points[4999]).Should().BeGreaterThan(
            Distance(points[100]),
            because: "далёкие точки спирали должны находиться дальше от центра, чем ближние");
    }

    [TestCase(0, 1, TestName = "RadiusStepEqualsZero")]
    [TestCase(-1, 1, TestName = "RadiusStepEqualsNegative")]
    [TestCase(1, 0, TestName = "ArcStepEqualsZero")]
    [TestCase(1, -1, TestName = "ArcStepEqualsNegative")]
    public void Constructor_NonPositiveStep_Throws(double radiusStep, double arcStep)
    {
        var act = () => new ArchimedeanSpiral(Center, radiusStep, arcStep);

        act.Should().Throw<ArgumentException>(
            because: "неположительные шаги радиуса или дуги недопустимы для построения спирали");
    }

    private static double Distance(Point p) =>
        Math.Sqrt(Math.Pow(p.X - Center.X, 2) + Math.Pow(p.Y - Center.Y, 2));
}