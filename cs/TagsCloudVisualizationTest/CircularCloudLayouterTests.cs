using System.Drawing;
using System.Drawing.Imaging;
using FluentAssertions;
using NUnit.Framework.Interfaces;
using TagsCloudVisualization;
using TagsCloudVisualization.Abstractions;
using TagsCloudVisualization.Extentsions;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public partial class CircularCloudLayouterTests
    {
        private const int ManyRectanglesCount = 100;

        private readonly List<Rectangle> placedRectangles = new();

        [SetUp]
        public void ClearPlacedRectangles() => placedRectangles.Clear();

        [TearDown]
        public void SaveVisualizationIfTestFailed()
        {
            var context = TestContext.CurrentContext;
            if (context.Result.Outcome.Status != TestStatus.Failed || placedRectangles.Count == 0)
                return;

            var path = Path.Combine(context.WorkDirectory, ToSafeFileName(context.Test.Name) + ".png");

            using var bitmap = new Visualisator().Render(placedRectangles);
            bitmap.Save(path, ImageFormat.Png);

            TestContext.Out.WriteLine($"Tag cloud visualization saved to file {path}");
        }

        [Test]
        public void PutNextRectangle_FirstRectangle_IsCenteredAtCloudCenter()
        {
            var center = new Point(100, 100);
            var layouter = new CircularCloudLayouter(center);

            var rectangle = Put(layouter, new Size(20, 10));

            rectangle.Should().Be(new Rectangle(90, 95, 20, 10));
        }

        [Test]
        public void PutNextRectangle_ReturnsRectangleOfRequestedSize()
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var requestedSize = new Size(30, 12);

            var rectangle = Put(layouter, requestedSize);

            rectangle.Size.Should().Be(requestedSize);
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

        [Test]
        public void PutNextRectangle_SecondRectangle_DoesNotIntersectFirst()
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var size = new Size(20, 10);
            var first = Put(layouter, size);

            var second = Put(layouter, size);

            second.IntersectsWith(first).Should().BeFalse();
        }

        [Test]
        public void PutNextRectangle_ManyRectangles_DoNotIntersect()
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var sizes = CreateSizes(ManyRectanglesCount);

            var rectangles = PutAll(layouter, sizes);

            FindIntersectingPairs(rectangles).Should().BeEmpty();
        }

        [Test]
        public void PutNextRectangle_ManyRectangles_CloudIsDense()
        {
            var center = new Point(300, -200);
            var layouter = new CircularCloudLayouter(center);
            var sizes = CreateSizes(ManyRectanglesCount);

            var rectangles = PutAll(layouter, sizes);

            CalculateDensity(rectangles, center).Should().BeGreaterThan(0.6);
        }

        [Test]
        public void PutNextRectangle_ManyRectangles_CloudIsNotStretchedAlongAnyAxis()
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var sizes = CreateSizes(ManyRectanglesCount);

            var rectangles = PutAll(layouter, sizes);

            var bounds = rectangles.Aggregate(Rectangle.Union);
            ((double)bounds.Width / bounds.Height).Should().BeInRange(0.85, 1.15);
        }

        [Test]
        public void PutNextRectangle_ManyRectangles_CloudIsCenteredAtCloudCenter()
        {
            var center = new Point(300, -200);
            var layouter = new CircularCloudLayouter(center);
            var sizes = CreateSizes(ManyRectanglesCount);

            var rectangles = PutAll(layouter, sizes);

            var bounds = rectangles.Aggregate(Rectangle.Union);
            var boundsCenter = new Point(bounds.X + bounds.Width / 2, bounds.Y + bounds.Height / 2);
            boundsCenter.DistanceBetween(center)
                .Should().BeLessThan(0.1 * Math.Max(bounds.Width, bounds.Height));
        }

        [Test]
        public void PutNextRectangle_ReturnsRectangleAfterCompaction()
        {
            var foundPosition = new Rectangle(50, 50, 10, 10);
            var compactedPosition = new Rectangle(20, 20, 10, 10);
            var layouter = CreateLayouter(
                new StubPlacementStrategy(foundPosition),
                new StubCompactor(compactedPosition));

            var rectangle = layouter.PutNextRectangle(new Size(10, 10));

            rectangle.Should().Be(compactedPosition);
        }

        [Test]
        public void PutNextRectangle_SecondCall_PassesFirstRectangleToStrategyAsPlaced()
        {
            var compactedPosition = new Rectangle(20, 20, 10, 10);
            var strategy = new StubPlacementStrategy(new Rectangle(50, 50, 10, 10));
            var layouter = CreateLayouter(strategy, new StubCompactor(compactedPosition));
            layouter.PutNextRectangle(new Size(10, 10));

            layouter.PutNextRectangle(new Size(10, 10));

            strategy.PlacedOnEachCall[1].Should().Equal(compactedPosition);
        }

        private Rectangle Put(CircularCloudLayouter layouter, Size size)
        {
            var rectangle = layouter.PutNextRectangle(size);
            placedRectangles.Add(rectangle);
            return rectangle;
        }

        private List<Rectangle> PutAll(CircularCloudLayouter layouter, IEnumerable<Size> sizes) =>
            sizes.Select(size => Put(layouter, size)).ToList();

        private static CircularCloudLayouter CreateLayouter(
            IPlacementStrategy strategy,
            ICentripetalCompactor compactor)
        {
            var center = new Point(0, 0);
            return new CircularCloudLayouter(center, new ArchimedeanSpiral(center), strategy, compactor);
        }


        private static List<Size> CreateSizes(int count) =>
            Enumerable.Range(0, count)
                .Select(i => new Size(10 + i * 7 % 31, 10 + i * 13 % 21))
                .ToList();

        private static List<(Rectangle First, Rectangle Second)> FindIntersectingPairs(List<Rectangle> rectangles) =>
            rectangles
                .SelectMany((first, i) => rectangles.Skip(i + 1), (first, second) => (first, second))
                .Where(pair => pair.first.IntersectsWith(pair.second))
                .ToList();


        private static double CalculateDensity(List<Rectangle> rectangles, Point center)
        {
            var totalArea = rectangles.Sum(r => r.Width * r.Height);
            var radius = rectangles
                .SelectMany(Corners)
                .Max(corner => corner.DistanceBetween(center));

            return totalArea / (Math.PI * radius * radius);
        }

        private static IEnumerable<Point> Corners(Rectangle r)
        {
            yield return new Point(r.Left, r.Top);
            yield return new Point(r.Right, r.Top);
            yield return new Point(r.Left, r.Bottom);
            yield return new Point(r.Right, r.Bottom);
        }



        private static string ToSafeFileName(string name)
        {
            var invalidChars = Path.GetInvalidFileNameChars();
            return string.Concat(name.Select(c => invalidChars.Contains(c) ? '_' : c));
        }
    }
}
