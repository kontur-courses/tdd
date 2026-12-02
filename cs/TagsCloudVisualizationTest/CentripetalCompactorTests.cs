using System.Drawing;
using FluentAssertions;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public class CentripetalCompactorTests
    {
        [TestCase(50, 30)]
        [TestCase(-50, 30)]
        [TestCase(50, -30)]
        [TestCase(-50, -30)]
        public void Compact_EmptyCloud_MovesRectangleToCenterFromAnyDirection(int offsetX, int offsetY)
        {
            var compactor = new CentripetalCompactor();
            var cloudCenter = new Point(100, 100);
            var candidate = new Rectangle(
                cloudCenter.X + offsetX - 5,
                cloudCenter.Y + offsetY - 5,
                10, 10);

            var compacted = compactor.Compact(candidate, new List<Rectangle>(), cloudCenter);

            compacted.Should().Be(new Rectangle(95, 95, 10, 10));
        }

        [Test]
        public void Compact_RectangleAlreadyAtCenter_StaysInPlace()
        {
            var compactor = new CentripetalCompactor();
            var candidate = new Rectangle(-5, -5, 10, 10);

            var compacted = compactor.Compact(candidate, new List<Rectangle>(), new Point(0, 0));

            compacted.Should().Be(candidate);
        }

        [Test]
        public void Compact_BlockedByPlacedRectangle_StopsRightNextToIt()
        {
            
            var compactor = new CentripetalCompactor();
            var placed = new List<Rectangle> { new(-5, -5, 10, 10) };
            var candidate = new Rectangle(45, -5, 10, 10);

            var compacted = compactor.Compact(candidate, placed, new Point(0, 0));

            compacted.Should().Be(new Rectangle(5, -5, 10, 10));
        }

        [Test]
        public void Compact_BlockedAlongOneAxis_KeepsMovingAlongOtherAxis()
        {

            var compactor = new CentripetalCompactor();
            var wall = new Rectangle(20, 0, 10, 100);
            var candidate = new Rectangle(30, 25, 10, 10);

            var compacted = compactor.Compact(candidate, new List<Rectangle> { wall }, new Point(0, 0));

            compacted.Should().Be(new Rectangle(30, -5, 10, 10));
        }

        [Test]
        public void Compact_StepLargerThanRemainingDistance_DoesNotOvershootCenter()
        {
            // До центра по X осталось 3, а шаг равен 5.
            var compactor = new CentripetalCompactor(step: 5);
            var candidate = new Rectangle(-2, -5, 10, 10);

            var compacted = compactor.Compact(candidate, new List<Rectangle>(), new Point(0, 0));

            compacted.Should().Be(new Rectangle(-5, -5, 10, 10));
        }

        [Test]
        public void Compact_StopsAfterMaxIterations()
        {
            var compactor = new CentripetalCompactor(step: 1, maxIterations: 10);
            var candidate = new Rectangle(45, -5, 10, 10);

            var compacted = compactor.Compact(candidate, new List<Rectangle>(), new Point(0, 0));

            compacted.Should().Be(new Rectangle(35, -5, 10, 10));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_NonPositiveStep_Throws(int step)
        {
            Action create = () => new CentripetalCompactor(step: step);

            create.Should().Throw<ArgumentOutOfRangeException>();
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_NonPositiveMaxIterations_Throws(int maxIterations)
        {
            Action create = () => new CentripetalCompactor(maxIterations: maxIterations);

            create.Should().Throw<ArgumentOutOfRangeException>();
        }
    }
}
