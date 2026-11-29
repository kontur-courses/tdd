using System.Drawing;

namespace TagsCloudVisualization
{
    public sealed class Visualisator
    {
        private static readonly Color BackgroundColor = Color.White;

        // Сделал палетку, чтобы можно было смотерть на разные прямоугольники
        private static readonly Color[] Palette =
        {
            Color.LightSkyBlue, Color.LightGreen, Color.Khaki,
            Color.LightSalmon, Color.Plum, Color.LightCoral
        };

        private readonly int padding;

        public Visualisator(int padding = 10)
        {
            if (padding < 0) throw new ArgumentOutOfRangeException(nameof(padding));
            this.padding = padding;
        }

        public Bitmap Render(IReadOnlyCollection<Rectangle> rectangles)
        {
            if (rectangles.Count == 0)
                throw new ArgumentException("Нет прямоугольников для отрисовки", nameof(rectangles));

            var bounds = rectangles.Aggregate(Rectangle.Union);
            var bitmap = new Bitmap(bounds.Width + 2 * padding, bounds.Height + 2 * padding);
            ы
            using var graphics = Graphics.FromImage(bitmap);
            graphics.Clear(BackgroundColor);

            var offset = new Size(padding - bounds.X, padding - bounds.Y);

            var index = 0;
            foreach (var rectangle in rectangles)
            {
                var drawn = rectangle;
                drawn.Offset(offset.Width, offset.Height);

                using var brush = new SolidBrush(Palette[index % Palette.Length]);
                graphics.FillRectangle(brush, drawn);
                graphics.DrawRectangle(Pens.Black, drawn.X, drawn.Y, drawn.Width - 1, drawn.Height - 1);

                index++;
            }

            return bitmap;
        }
    }
}
