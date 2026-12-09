using FluentAssertions;
using NUnit.Framework.Interfaces;
using System.Drawing;
using TagsCloudVisualization.Models;
using CircularCloudLayouterTests;
using System.Linq;
namespace CircularCloudLayouterTests
{
    [TestFixture]
    public class CircularCloudLayouterUnitTests
    {
        private CircularCloudLayouter layouter = null;
        private Point center;
        private readonly List<Rectangle> placedRectangles = new();

        [SetUp]
        public void SetUp()
        {
            this.center = Point.Empty;
            layouter = new CircularCloudLayouter(center);
            placedRectangles.Clear();
        }

        [Test]
        [Explicit]
        public void TestVisualization_WhenAssertionFails()
        {

            var size = new Size(100, 50);

            PutNextRectangle(size);

            placedRectangles.Count.Should().Be(100);
        }

        [TestCase(0, 50)]
        [TestCase(-100, 50)]
        [TestCase(100, 0)]
        [TestCase(100, -50)]
        [TestCase(0, 0)]
        public void PutNextRectangle_ThrowsArgumentOutOfRangeException_WhenSizeIsInvalid(int width, int height)
        {
            var size = new Size(width, height);

            Action action = () => PutNextRectangle(size);;

            action.Should().Throw<ArgumentOutOfRangeException>();
        }

        //замечание принято, меняю тест который возвращает Correct rectangle на два теста,
        //которые проверяют размер и координаты. Так полегче из тестов понять требования
        [TestCase(100, 50, TestName = "FirstRectangle_HasExpectedSize")]
        [TestCase(50, 50, TestName = "FirstRectangle_IsSquare")]
        [TestCase(20, 200, TestName = "FirstRectangle_IsVertical")]
        [TestCase(200, 20, TestName = "FirstRectangle_IsHorizontal")]
        public void PutNextRectangle_ReturnsRectangleWithRequestedSize(int width, int height)
        { 
            var size = new Size(width, height);

            var rectangle = PutNextRectangle(size);

            rectangle.Size.Should().Be(size);
        }

        [TestCase(0, 0, 100, 50, TestName = "FirstRectangle_StartPointAtOrigin_100x50")]
        [TestCase(100, 100, 50, 50, TestName = "FirstRectangle_StartPointAt100x100_Square")]
        [TestCase(300, 200, 20, 200, TestName = "FirstRectangle_StartPointAt300x200_Vertical")]
        public void PutNextRectangle_StartPointIsCorrect_WhenFirstRectangle(int centerX, int centerY,
                                                                    int width, int height)
        {
            center = new Point(centerX, centerY);
            var size = new Size(width, height);
            layouter = new CircularCloudLayouter(center);

            var rectangle = PutNextRectangle(size);

            var expectedLocation = new Point(
                centerX - width / 2,
                centerY - height / 2);

            rectangle.Location.Should().Be(expectedLocation);
        }

        [Test]
        public void PutNextRectangle_ReturnsNonIntersectingRectangles_WhenManyRectanglesPlaced()
        {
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
                rectangles.Add(PutNextRectangle(size));
            }

            for (var i = 0; i < rectangles.Count; i++)
            {
                for (var j = i + 1; j < rectangles.Count; j++)
                {
                    rectangles[i].IntersectsWith(rectangles[j]).Should().BeFalse();
                }
            }
        }

        private static IEnumerable<TestCaseData> GiveTestCaseForDensityTest()
        {
            for (var i = 2; i < 10; i++) //10 не беру, слишком мало для такого строгого теста
            {
                var rectangleCount = 10 * i;

                var sizes = Enumerable
                    .Repeat(new Size(40, 40), rectangleCount)
                    .ToArray();

                yield return new TestCaseData(sizes)
                    .SetName($"DensityTest_{rectangleCount}_Rectangles");
            }
        }

        [TestCaseSource(nameof(GiveTestCaseForDensityTest))]
        public void PutNextRectangle_CreatesDenseCloud_WhenManyEqualRectanglesPlaced(Size[] sizes)
        {
            var rectangles = new List<Rectangle>();

            foreach (var size in sizes)
                rectangles.Add(PutNextRectangle(size));

            var bounds = rectangles.Aggregate(Rectangle.Union);

            var totalArea = rectangles.Sum(rectangle =>
                (long)rectangle.Width * rectangle.Height);

            var boundsArea = (long)bounds.Width * bounds.Height;

            var density = (double)totalArea / boundsArea;

            density.Should().BeGreaterOrEqualTo(0.8);
        }

        [Test]
        public void PutNextRectangle_CreatesApproximatelyCircularCloud_WhenManyEqualRectanglesPlaced()
        {
            var sizes = Enumerable.Repeat(new Size(40, 40), 20);
            var rectangles = new List<Rectangle>();

            foreach (var size in sizes)
                rectangles.Add(PutNextRectangle(size));

            var bounds = rectangles[0];

            foreach (var rectangle in rectangles.Skip(1))
                bounds = Rectangle.Union(bounds, rectangle);

            var aspectRatio = (double)Math.Max(bounds.Width, bounds.Height)
                             / Math.Min(bounds.Width, bounds.Height);

            aspectRatio.Should().BeLessOrEqualTo(1.5);
        }

        [TearDown]
        public void SavePng_IfTestFailded()
        {
            var testResult = TestContext.CurrentContext.Result;

            if (testResult.Outcome.Status != TestStatus.Failed) //если тест прошел нормально
                return;

            if (placedRectangles.Count == 0) //если рисовать нечего
            {
                TestContext.Progress.WriteLine($"No drown rectangles.");
                return;
            }

            var projectDirectory = FindTestProjectDirectory();

            var directory = Path.Combine(
            projectDirectory,
            "FailedTests");

            Directory.CreateDirectory(directory);

            var testName = TestContext.CurrentContext.Test.Name;
            var invalidCharacters = Path.GetInvalidFileNameChars();
            var safeTestName = new string(testName
                                                .Select(c =>
                                                invalidCharacters.Contains(c) ? '_' : c)
                                                .ToArray());

            var filePath = Path.Combine(directory,
                $"{safeTestName}{DateTime.UtcNow.Hour}_{DateTime.UtcNow.Minute}_{DateTime.UtcNow.Second}.png");

            TagCloudRenderer.Save(placedRectangles, center, filePath);

            TestContext.Progress.WriteLine($"Tag cloud visualization saved to file {filePath}");
            TestContext.Out.WriteLine($"Tag cloud visualization saved to file {filePath}");
        }
        private static string FindTestProjectDirectory()
        {
            var directory = new DirectoryInfo(
                TestContext.CurrentContext.TestDirectory);

            while (directory != null)
            {
                var projectFiles = directory.GetFiles("*.csproj");

                if (projectFiles.Length > 0)
                    return directory.FullName;

                directory = directory.Parent;
            }

            throw new DirectoryNotFoundException(
                "Could not find test project directory.");
        }

        private Rectangle PutNextRectangle(Size size)
        {
            var rectangle = layouter.PutNextRectangle(size); ;

            placedRectangles.Add(rectangle);

            return rectangle;
        }

        [Test]
        public void PutNextRectangle_SearchesNearCenter_WhenSmallRectanglesFollowLargeOnes()
        {
            var center = Point.Empty;
            var layouter = new CircularCloudLayouter(center);

            var largeSize = new Size(200, 200);
            var smallSize = new Size(10, 10);

            var largeRectangles = new List<Rectangle>();
            for (var i = 0; i < 3; i++)
            {
                largeRectangles.Add(
                    layouter.PutNextRectangle(largeSize));
            }

            var smallRectangle = layouter.PutNextRectangle(smallSize);

            var smallRectangleCenter = 
                new Point
                (
                smallRectangle.Left + smallRectangle.Width / 2,
                smallRectangle.Top + smallRectangle.Height / 2
                );


            var distanceFromCenter = Math.Sqrt(
                Math.Pow(smallRectangleCenter.X - center.X, 2) +
                Math.Pow(smallRectangleCenter.Y - center.Y, 2));

            distanceFromCenter.Should().BeLessThan(150);
        }
    }
}
