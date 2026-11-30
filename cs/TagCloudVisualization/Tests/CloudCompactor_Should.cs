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

        result.Should().Be(new Rectangle(-5, -5, 10, 10));
    }

    [Test]
    public void MoveTowardsCenter_RectangleAlreadyAtCenter_StaysInPlace()
    {
        var centered = new Rectangle(-5, -5, 10, 10);

        var result = compactor.MoveTowardsCenter(centered);

        result.Should().Be(centered);
    }

    [Test]
    public void MoveTowardsCenter_ObstacleOnTheWay_StopsRightNextToObstacle()
    {
        index.Add(new Rectangle(-5, -5, 10, 10));
        var farRectangle = new Rectangle(100, -5, 10, 10);

        var result = compactor.MoveTowardsCenter(farRectangle);

        result.Should().Be(new Rectangle(5, -5, 10, 10));
    }
    
    [Test]
    public void MoveTowardsCenter_OddSizedRectangle_StopsAtHalfPixelFromCenter()
    {
        var oddRectangle = new Rectangle(50, 0, 11, 11);

        var result = compactor.MoveTowardsCenter(oddRectangle);

        result.Should().Be(new Rectangle(-5, -5, 11, 11));
    }
}
