using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using TagCloudVisualization.Layout;

namespace TagCloudVisualization.Tests;

[TestFixture]
public class CloudCompactor_Should
{
    private static readonly Point Center = new(0, 0);

    private RectangleCollisionIndex index = null!;
    private CloudCompactor compactor = null!;

    [SetUp]
    public void SetUp()
    {
        index = new RectangleCollisionIndex();
        compactor = new CloudCompactor(Center, index);
    }

    [Test]
    public void MoveTowardsCenter_NoObstacles_CentersRectangleOnCloudCenter()
    {
        var farRectangle = new Rectangle(100, -5, 10, 10);

        var result = compactor.MoveTowardsCenter(farRectangle);

        result.Should().Be(
            new Rectangle(-5, -5, 10, 10),
            because: "без препятствий прямоугольник должен сдвинуться так, чтобы его центр совпал с центром облака");
    }

    [Test]
    public void MoveTowardsCenter_RectangleAlreadyAtCenter_StaysInPlace()
    {
        var centered = new Rectangle(-5, -5, 10, 10);

        var result = compactor.MoveTowardsCenter(centered);

        result.Should().Be(
            centered,
            because: "прямоугольник, уже отцентрированный относительно центра облака, должен остаться на месте");
    }

    [Test]
    public void MoveTowardsCenter_ObstacleOnTheWay_StopsRightNextToObstacle()
    {
        index.Add(new Rectangle(-5, -5, 10, 10));
        var farRectangle = new Rectangle(100, -5, 10, 10);

        var result = compactor.MoveTowardsCenter(farRectangle);

        result.Should().Be(
            new Rectangle(5, -5, 10, 10),
            because: "при встрече с препятствием прямоугольник должен остановиться вплотную к нему без пересечения");
    }
    
    [Test]
    public void MoveTowardsCenter_OddSizedRectangle_StopsAtHalfPixelFromCenter()
    {
        var oddRectangle = new Rectangle(50, 0, 11, 11);

        var result = compactor.MoveTowardsCenter(oddRectangle);

        result.Should().Be(
            new Rectangle(-5, -5, 11, 11),
            because: "для сторон нечётной длины округление до целых координат должно ставить прямоугольник в ближайшую к центру позицию");
    }
}
