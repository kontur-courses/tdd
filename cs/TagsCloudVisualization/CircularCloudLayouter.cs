using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Размещает прямоугольники вокруг заданного центра, перебирая позиции по спирали
/// </summary>
/// <param name="center">Центр облака и начальная точка поиска позиции</param>
public class CircularCloudLayouter(Point center)
{
    /// <summary>
    /// Уже размещённые прямоугольники
    /// </summary>
    private readonly List<Rectangle> rectangles = [];

    /// <summary>
    /// Находит ближайшую свободную позицию на спирали и помещает прямоугольник
    /// </summary>
    /// <param name="rectangleSize">Размеры прямоугольника</param>
    /// <returns>Размещенный прямоугольник</returns>
    /// <exception cref="ArgumentOutOfRangeException">Ширина или высота меньше либо равна нулю</exception>
    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(nameof(rectangleSize), "Both sides must be positive.");
        }

        var left = center.X - rectangleSize.Width / 2;
        var top = center.Y - rectangleSize.Height / 2;
        var step = Math.Max(1.0, Math.Min(rectangleSize.Width, rectangleSize.Height) / 8.0);

        // Начинаем с центра, для того чтобы использовать свободные места внутри облака
        var angle = 0.0;
        while (true)
        {
            var radius = step * angle / Math.Tau;
            var (sin, cos) = Math.SinCos(angle);
            var x = left + (int)Math.Round(radius * cos);
            var y = top + (int)Math.Round(radius * sin);
            var candidate = new Rectangle(new Point(x, y), rectangleSize);
            if (IsFree(candidate))
            {
                rectangles.Add(candidate);
                return candidate;
            }

            // С увеличением радиуса уменьшаем рост угла, чтобы шаг по спирали был примерно равномерным
            angle += step / (radius + step);
        }
    }

    /// <summary>
    /// Проверяет, свободно ли место для размещения кандидата
    /// </summary>
    /// <param name="candidate">Прямоугольник в предполагаемой позиции</param>
    /// <returns><see langword="true"/>, если у кандидата нет пересечений с уже размещёнными прямоугольниками.</returns>
    private bool IsFree(Rectangle candidate)
    {
        foreach (var rectangle in rectangles)
        {
            if (rectangle.IntersectsWith(candidate))
            {
                return false;
            }
        }

        return true;
    }
}