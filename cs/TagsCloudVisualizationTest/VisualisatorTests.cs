using System.Drawing;
using FluentAssertions;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public class VisualisatorTests
    {
        private static readonly int BackgroundArgb = Color.White.ToArgb();

        [Test]
        public void Render_ImageSize_IsBoundingBoxOfRectanglesPlusPaddingOnEachSide()
        {
            var rectangles = new List<Rectangle> { new(-50, -20, 100, 40), new(40, 10, 30, 30) };
            var visualizer = new Visualisator(padding: 10);

            using var bitmap = visualizer.Render(rectangles);

            bitmap.Size.Should().Be(new Size(140, 80));
        }

        [Test]
        public void Render_PaddingArea_IsBackgroundColor()
        {
            var rectangles = new List<Rectangle> { new(100, 100, 20, 10) };
            var visualizer = new Visualisator(padding: 5);

            using var bitmap = visualizer.Render(rectangles);

            ArgbAt(bitmap, 0, 0).Should().Be(BackgroundArgb);
        }

        [Test]
        public void Render_RectangleInterior_IsNotBackgroundColor()
        {
            var rectangles = new List<Rectangle> { new(100, 100, 20, 10) };
            var visualizer = new Visualisator(padding: 5);

            using var bitmap = visualizer.Render(rectangles);

            ArgbAt(bitmap, 15, 10).Should().NotBe(BackgroundArgb);
        }

        [Test]
        public void Render_TwoRectangles_AreDrawnAtTheirRelativePositions()
        {
            var rectangles = new List<Rectangle> { new(0, 0, 10, 10), new(50, 0, 10, 10) };
            var visualizer = new Visualisator(padding: 0);

            using var bitmap = visualizer.Render(rectangles);

            ArgbAt(bitmap, 5, 5).Should().NotBe(BackgroundArgb);
            ArgbAt(bitmap, 30, 5).Should().Be(BackgroundArgb);
            ArgbAt(bitmap, 55, 5).Should().NotBe(BackgroundArgb);
        }

        [Test]
        public void Render_RectangleWithNegativeCoordinates_IsDrawnInsideImage()
        {
            var rectangles = new List<Rectangle> { new(-50, -20, 100, 40) };
            var visualizer = new Visualisator(padding: 10);

            using var bitmap = visualizer.Render(rectangles);

            ArgbAt(bitmap, 60, 30).Should().NotBe(BackgroundArgb);
        }

        [Test]
        public void Render_NoRectangles_Throws()
        {
            var visualizer = new Visualisator();

            Action render = () => visualizer.Render(new List<Rectangle>());

            render.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Constructor_NegativePadding_Throws()
        {
            Action create = () => new Visualisator(padding: -1);

            create.Should().Throw<ArgumentOutOfRangeException>();
        }

        private static int ArgbAt(Bitmap bitmap, int x, int y) => bitmap.GetPixel(x, y).ToArgb();
    }
}
