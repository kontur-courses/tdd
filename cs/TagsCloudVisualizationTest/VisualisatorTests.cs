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
            // Объединение прямоугольников: x от -50 до 70 (ширина 120), y от -20 до 40 (высота 60).
            var rectangles = new List<Rectangle> { new(-50, -20, 100, 40), new(40, 10, 30, 30) };
            var visualizer = new CloudVisualizer(padding: 10);

            using var bitmap = visualizer.Render(rectangles);

            bitmap.Size.Should().Be(new Size(140, 80));
        }

        [Test]
        public void Render_PaddingArea_IsBackgroundColor()
        {
            var rectangles = new List<Rectangle> { new(100, 100, 20, 10) };
            var visualizer = new CloudVisualizer(padding: 5);

            using var bitmap = visualizer.Render(rectangles);

            ArgbAt(bitmap, 0, 0).Should().Be(BackgroundArgb);
        }

        [Test]
        public void Render_RectangleInterior_IsNotBackgroundColor()
        {
            // Прямоугольник рисуется со сдвигом (5, 5): занимает x от 5 до 25 и y от 5 до 15.
            var rectangles = new List<Rectangle> { new(100, 100, 20, 10) };
            var visualizer = new CloudVisualizer(padding: 5);

            using var bitmap = visualizer.Render(rectangles);

            ArgbAt(bitmap, 15, 10).Should().NotBe(BackgroundArgb);
        }

        [Test]
        public void Render_TwoRectangles_AreDrawnAtTheirRelativePositions()
        {
            // Без отступов изображение 60x10: первый прямоугольник занимает x от 0 до 10,
            // второй от 50 до 60, между ними пустое место.
            var rectangles = new List<Rectangle> { new(0, 0, 10, 10), new(50, 0, 10, 10) };
            var visualizer = new CloudVisualizer(padding: 0);

            using var bitmap = visualizer.Render(rectangles);

            ArgbAt(bitmap, 5, 5).Should().NotBe(BackgroundArgb);
            ArgbAt(bitmap, 30, 5).Should().Be(BackgroundArgb);
            ArgbAt(bitmap, 55, 5).Should().NotBe(BackgroundArgb);
        }

        [Test]
        public void Render_RectangleWithNegativeCoordinates_IsDrawnInsideImage()
        {
            var rectangles = new List<Rectangle> { new(-50, -20, 100, 40) };
            var visualizer = new CloudVisualizer(padding: 10);

            using var bitmap = visualizer.Render(rectangles);

            ArgbAt(bitmap, 60, 30).Should().NotBe(BackgroundArgb);
        }

        [Test]
        public void Render_NoRectangles_Throws()
        {
            var visualizer = new CloudVisualizer();

            Action render = () => visualizer.Render(new List<Rectangle>());

            render.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Constructor_NegativePadding_Throws()
        {
            Action create = () => new CloudVisualizer(padding: -1);

            create.Should().Throw<ArgumentOutOfRangeException>();
        }

        private static int ArgbAt(Bitmap bitmap, int x, int y) => bitmap.GetPixel(x, y).ToArgb();
    }
}
