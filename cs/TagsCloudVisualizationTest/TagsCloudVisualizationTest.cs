using FluentAssertions;
using System.Drawing;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTest
{
    public partial class TagsCloudVisualizationTest
    {
        private Point center = new(10, 20);

        [Test]
        public void GetPoints_FirstPoint_IsSpiralCenter()
        {
            var spiral = new ArchimedeanSpiral(center);

            var firstPoint = spiral.GetPoints().First();

            firstPoint.Should().Be(center);
        }

        [Test]
        public void GetPoints_ReturnsPointsLyingOnArchimedeanSpiral()
        {

            var spiral = new ArchimedeanSpiral(center, radiusStep: 4, angleStep: Math.PI / 2);
            var expectedPoints = new[]
            {
                new Point(10, 20),
                new Point(10, 21), 
                new Point(8, 20),  
                new Point(10, 17), 
                new Point(14, 20)  
            };

            var actualPoints = spiral.GetPoints().Take(5);

            actualPoints.Should().Equal(expectedPoints);
        }

        [Test]
        public void GetPoints_PointsMoveAwayFromCenter()
        {
            var center = new Point(0, 0);
            var spiral = new ArchimedeanSpiral(center);
            var points = spiral.GetPoints().Take(5_000).ToList();

            var earlyDistance = DistanceBetween(center, points[100]);
            var lateDistance = DistanceBetween(center, points[4_999]);

            lateDistance.Should().BeGreaterThan(earlyDistance);
        }

        [Test]
        public void GetPoints_IsEndless()
        {
            var spiral = new ArchimedeanSpiral(new Point(0, 0));

            var points = spiral.GetPoints().Take(10_000).ToList();

            points.Should().HaveCount(10_000);
        }

        [Test]
        public void GetPoints_CalledTwice_ReturnsSameSequence()
        {
            var spiral = new ArchimedeanSpiral(new Point(5, 5));
            var firstCall = spiral.GetPoints().Take(100).ToList();

            var secondCall = spiral.GetPoints().Take(100).ToList();

            secondCall.Should().Equal(firstCall);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_NonPositiveRadiusStep_Throws(double radiusStep)
        {
            Action create = () => new ArchimedeanSpiral(new Point(0, 0), radiusStep: radiusStep);

            create.Should().Throw<ArgumentOutOfRangeException>();
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_NonPositiveAngleStep_Throws(double angleStep)
        {
            Action create = () => new ArchimedeanSpiral(new Point(0, 0), angleStep: angleStep);

            create.Should().Throw<ArgumentOutOfRangeException>();
        }

        private static double DistanceBetween(Point a, Point b)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }

        [Test]
        public void PutNextRectangle_FirstRectangle_IsCenteredAtCloudCenter()
        {
            var center = new Point(100, 100);
            var layouter = new CircularCloudLayouter(center);

            var rectangle = layouter.PutNextRectangle(new Size(20, 10));

            rectangle.Should().Be(new Rectangle(90, 95, 20, 10));
        }

        [Test]
        public void PutNextRectangle_ReturnsRectangleOfRequestedSize()
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var requestedSize = new Size(30, 12);

            var rectangle = layouter.PutNextRectangle(requestedSize);

            rectangle.Size.Should().Be(requestedSize);
        }

        [Test]
        public void PutNextRectangle_SecondRectangle_DoesNotIntersectFirst()
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var size = new Size(20, 10);
            var first = layouter.PutNextRectangle(size);

            var second = layouter.PutNextRectangle(size);

            second.IntersectsWith(first).Should().BeFalse();
        }

        [Test]
        public void FindPosition_EmptyCloud_CentersRectangleAtFirstSpiralPoint()
        {
            var strategy = new PlacementStrategy();
            var placed = new List<Rectangle>();
            var spiral = new FakeSpiral(new Point(100, 100));

            var position = strategy.FindPosition(new Size(20, 10), placed, spiral);

            position.Should().Be(new Rectangle(90, 95, 20, 10));
        }

        [Test]
        public void FindPosition_OddSize_RoundsLocationTowardsZeroOfHalfSize()
        {
            var strategy = new PlacementStrategy();
            var placed = new List<Rectangle>();
            var spiral = new FakeSpiral(new Point(10, 10));

            var position = strategy.FindPosition(new Size(5, 3), placed, spiral);

            position.Should().Be(new Rectangle(8, 9, 5, 3));
        }

        [Test]
        public void FindPosition_FirstPointIsOccupied_ReturnsNextFreePoint()
        {
            var strategy = new PlacementStrategy();
            var placed = new List<Rectangle> { new(-10, -10, 20, 20) };
            var occupiedPoint = new Point(0, 0);
            var freePoint = new Point(100, 0);
            var spiral = new FakeSpiral(occupiedPoint, freePoint);

            var position = strategy.FindPosition(new Size(10, 10), placed, spiral);

            position.Should().Be(new Rectangle(95, -5, 10, 10));
        }

        [Test]
        public void FindPosition_RectangleOnlyTouchesPlacedOne_IsAllowed()
        {
            var strategy = new PlacementStrategy();
            var placed = new List<Rectangle> { new(0, 0, 10, 10) };
            var spiral = new FakeSpiral(new Point(14, 5), new Point(15, 5));

            var position = strategy.FindPosition(new Size(10, 10), placed, spiral);

            position.Should().Be(new Rectangle(10, 0, 10, 10));
        }

        [Test]
        public void FindPosition_FreePointBeyondStepLimit_Throws()
        {
            var strategy = new PlacementStrategy(maxSpiralSteps: 2);
            var placed = new List<Rectangle> { new(-10, -10, 20, 20) };
            var spiral = new FakeSpiral(
                new Point(0, 0),     
                new Point(1, 1),     
                new Point(100, 100)
            );

            Action find = () => strategy.FindPosition(new Size(10, 10), placed, spiral);

            find.Should().Throw<ArgumentOutOfRangeException>();
        }

        [Test]
        public void FindPosition_DoesNotModifyPlacedRectangles()
        {
            var strategy = new PlacementStrategy();
            var placed = new List<Rectangle> { new(-10, -10, 20, 20) };
            var placedBefore = placed.ToList();
            var spiral = new FakeSpiral(new Point(100, 100));

            strategy.FindPosition(new Size(10, 10), placed, spiral);

            placed.Should().Equal(placedBefore);
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void Constructor_NonPositiveMaxSpiralSteps_Throws(int maxSpiralSteps)
        {
            Action create = () => new PlacementStrategy(maxSpiralSteps);

            create.Should().Throw<ArgumentOutOfRangeException>();
        }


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
            var compactor = new CentripetalCompactor(step: 5);
            var candidate = new Rectangle(-2, -5, 10, 10);

            var compacted = compactor.Compact(candidate, new List<Rectangle>(), new Point(0, 0));

            compacted.Should().Be(new Rectangle(-5, -5, 10, 10));
        }

        [Test]
        public void Compact_StopsAfterMaxIterations()
        {
            // Один шаг на итерацию, 10 итераций: прямоугольник проходит ровно 10 пикселей.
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


        [TestCase(0, 10)]
        [TestCase(10, 0)]
        [TestCase(-5, 10)]
        [TestCase(10, -5)]
        public void PutNextRectangle_NonPositiveSize_Throws(int width, int height)
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));

            Action put = () => layouter.PutNextRectangle(new Size(width, height));

            put.Should().Throw<ArgumentException>();
        }

    }
}


