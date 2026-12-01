using FluentAssertions;
using System.Drawing;
using TagsCloudVisualization.Models;

namespace CircularCloudLayouterTests
{
    [TestFixture]
    public class CircularCloudLayouterUnitTests
    {
        [TestCase(0, 50)]
        [TestCase(-100, 50)]
        [TestCase(100, 0)]
        [TestCase(100, -50)]
        [TestCase(0, 0)]
        public void PutNextRectangle_ThrowsArgumentOutOfRangeException_WhenSizeIsInvalid(int width, int height)
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var size = new Size(width, height);

            Action action = () => layouter.PutNextRectangle(size);

            action.Should().Throw<ArgumentOutOfRangeException>();
        }

        [TestCase(100, 50, TestName = "FirstRectangle_100x50")]
        [TestCase(50, 50, TestName = "FirstRectangle_Square")]
        [TestCase(20, 200, TestName = "FirstRectangle_Vertical")]
        [TestCase(200, 20, TestName = "FirstRectangle_Horizontal")]
        public void PutNextRectangle_ReturnsFirstRectangle_AtCenter(int width, int height)
        {
            var center = new Point(0, 0);
            var layouter = new CircularCloudLayouter(center);
            var size = new Size(width, height);
            var expectedRectangle = new Rectangle(-50, -25,
                                                  size.Width, size.Height);

            var rectangle = layouter.PutNextRectangle(size);

            rectangle.Should()
                .BeEquivalentTo(expectedRectangle);
        }

        //замечание принято, меняю тест который возвращает Correct rectangle на два теста,
        //которые проверяют размер и координаты. Так полегче из тестов понять требования
        [TestCase(100, 50, TestName = "FirstRectangle_HasExpectedSize")]
        [TestCase(50, 50, TestName = "FirstRectangle_IsSquare")]
        [TestCase(20, 200, TestName = "FirstRectangle_IsVertical")]
        [TestCase(200, 20, TestName = "FirstRectangle_IsHorizontal")]
        public void PutNextRectangle_ReturnsRectangleWithRequestedSize(int width, int height)
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var size = new Size(width, height);

            var rectangle = layouter.PutNextRectangle(size);

            rectangle.Size.Should().Be(size);
        }

        [TestCase(0, 0, 100, 50, TestName = "FirstRectangle_StartPointAtOrigin_100x50")]
        [TestCase(100, 100, 50, 50, TestName = "FirstRectangle_StartPointAt100x100_Square")]
        [TestCase(300, 200, 20, 200, TestName = "FirstRectangle_StartPointAt300x200_Vertical")]
        public void PutNextRectangle_StartPointIsCorrect_WhenFirstRectangle(int centerX, int centerY,
                                                                    int width, int height)
        {
            var center = new Point(centerX, centerY);
            var size = new Size(width, height);
            var layouter = new CircularCloudLayouter(center);

            var rectangle = layouter.PutNextRectangle(size);

            var expectedLocation = new Point(
                centerX - width / 2,
                centerY - height / 2);

            rectangle.Location.Should().Be(expectedLocation);
        }

        [Test]
        public void PutNextRectangle_ReturnsNonIntersectingRectangles_WhenManyRectanglesPlaced()
        {
            var center = new Point(0, 0);
            var layouter = new CircularCloudLayouter(center);
            var sizes = new[]
            {
                new Size(50, 50),
                new Size(100, 50),
                new Size(50, 100),
                new Size(10, 1000),
                new Size(1000, 10),
                new Size(20, 200),
                new Size(200, 20),
                new Size(80, 80)
            };

            var rectangles = new List<Rectangle>();

            foreach (var size in sizes)
            {
                rectangles.Add(layouter.PutNextRectangle(size));
            }

            for (var i = 0; i < rectangles.Count; i++)
            {
                for (var j = i + 1; j < rectangles.Count; j++)
                {
                    rectangles[i].IntersectsWith(rectangles[j]).Should().BeFalse();
                }
            }
        }

        [Test]
        public void PutNextRectangle_CreatesDenseCloud_WhenManyEqualRectanglesPlaced()
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var sizes = Enumerable.Repeat(new Size(40, 40), 20);
            var rectangles = new List<Rectangle>();

            foreach (var size in sizes)
                rectangles.Add(layouter.PutNextRectangle(size));

            var bounds = rectangles[0];

            foreach (var rectangle in rectangles.Skip(1))
                bounds = Rectangle.Union(bounds, rectangle);

            var totalArea = rectangles.Sum(rectangle =>
                (long)rectangle.Width * rectangle.Height);

            var boundsArea = (long)bounds.Width * bounds.Height;

            var density = (double)totalArea / boundsArea;

            density.Should().BeGreaterThan(0.25);
        }

        [Test]
        public void PutNextRectangle_CreatesApproximatelyCircularCloud_WhenManyEqualRectanglesPlaced()
        {
            var layouter = new CircularCloudLayouter(new Point(0, 0));
            var sizes = Enumerable.Repeat(new Size(40, 40), 20);
            var rectangles = new List<Rectangle>();

            foreach (var size in sizes)
                rectangles.Add(layouter.PutNextRectangle(size));

            var bounds = rectangles[0];

            foreach (var rectangle in rectangles.Skip(1))
                bounds = Rectangle.Union(bounds, rectangle);

            var aspectRatio = (double)Math.Max(bounds.Width, bounds.Height)
                             / Math.Min(bounds.Width, bounds.Height);

            aspectRatio.Should().BeLessThan(1.5);
        }
    }
}
