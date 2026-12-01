using System.Drawing;
using AwesomeAssertions;

namespace TagsCloudVisualization.Tests;

public class ArchimedeanSpiralTests
{
    private readonly Point defaultCenterPoint = new Point(5, 10);
    
    [TestCase(0,0)]
    [TestCase(10,20)]
    [TestCase(-10,-20)]
    public void ArchimedeanSpiral_ReturnsCenter_WhenGettingFirstPoint(int centerX, int centerY)
    {
        var spiral = CreateSpiral(centerX, centerY);

        var firstPoint = spiral.GetNextCenterPosition();

        firstPoint.Should().Be(new Point(centerX, centerY));
    }

    [Test]
    public void ArchimedeanSpiral_ChangesSecondPoint_AfterGettingFirstPoint()
    {
        var spiral = CreateSpiral(defaultCenterPoint);
        
        var firstPoint = spiral.GetNextCenterPosition();
        var secondPoint = spiral.GetNextCenterPosition();

        secondPoint.Should().NotBe(firstPoint);
    }

    [TestCase(-1, 5, 0)]
    [TestCase(1, -5, 0)]
    [TestCase(1, 5, -1)]
    public void Constructor_ThrowsArgumentOutOfRangeException_WhenArgumentIsNegative(
        double angleStep,
        double radiusCoefficient,
        double startRadius)
    {
        var action = () => new ArchimedeanSpiral(
            defaultCenterPoint, angleStep, radiusCoefficient, startRadius);

        action.Should().Throw<ArgumentOutOfRangeException>();
    }
    
    private static IEnumerable<TestCaseData> PointCases()
    {
        yield return new TestCaseData(
            new ArchimedeanSpiral(new Point(5, 6)),
            new List<Point>
            {
                new Point(5, 6),
                new Point(5, 13)
            }
        ).SetName("StartRadius = 0, AngleStep = PI/2, RadiusCoefficient = 5, Center = (5, 6)");
        
        yield return new TestCaseData(
            new ArchimedeanSpiral(new Point(5, 6), startRadius: 1, radiusCoefficient: 2),
            new List<Point>
            {
                new Point(6, 6),
                new Point(5, 10),
                new Point(-2, 6)
            }
        ).SetName("StartRadius = 1, AngleStep = PI/2, RadiusCoefficient = 2, Center = (5, 6)");
    }
    
    [TestCaseSource(nameof(PointCases))]
    public void ArchimedeanSpiral_CalculatesPointsCorrectly(
        ArchimedeanSpiral spiral, List<Point> expectedPoints)
    {
        foreach (var expectedPoint in expectedPoints)
        {
            var actualPoint = spiral.GetNextCenterPosition();
            actualPoint.Should().Be(expectedPoint);
        }
    }

    private static ArchimedeanSpiral CreateSpiral(int centerX, int centerY)
    {
        var center = new Point(centerX, centerY);
        return ArchimedeanSpiral.CreateDefault(center);
    }

    private static ArchimedeanSpiral CreateSpiral(Point center) => CreateSpiral(center.X, center.Y);
}