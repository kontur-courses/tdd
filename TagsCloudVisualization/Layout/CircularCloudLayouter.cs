using System.Drawing;

namespace TagsCloudVisualization;

public class CircularCloudLayouter : ICloudLayouter
{
    private readonly Point center;
    private readonly ICandidatePositionSource positionSource;
    private readonly IPlacedRectangles placedRectangles;
    private readonly SpiralCursorCache cursorCache = new();

    /// <summary>
    /// Создаёт раскладчик с заданным центром облака.
    /// </summary>
    public CircularCloudLayouter(Point center) : this(center, new ArchimedeanSpiral(), new PlacedRectangleList())
    {
    }

    /// <summary>
    /// Создаёт раскладчик с заданным источником позиций и хранилищем прямоугольников для этого облака.
    /// </summary>
    public CircularCloudLayouter(Point center, ICandidatePositionSource positionSource, IPlacedRectangles placedRectangles)
    {
        this.center = center;
        this.positionSource = positionSource;
        this.placedRectangles = placedRectangles;
    }

    /// <summary>
    /// Определяет позицию следующего прямоугольника в облаке и возвращает его с заданным размером.
    /// </summary>
    /// <exception cref="ArgumentOutOfRangeException">Ширина или высота прямоугольника меньше либо равна нулю.</exception>
    /// <exception cref="InvalidOperationException">Источник позиций исчерпан, а свободное место не найдено.</exception>
    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rectangleSize), rectangleSize, "Высота и ширина прямоугольника должны быть больше 0.");
        }

        if (positionSource is ArchimedeanSpiral spiral)
        {
            var startAngle = cursorCache.GetStartAngle(rectangleSize);
            foreach (var (offset, nextAngle) in spiral.GetOffsets(startAngle))
            {
                if (!TryPlaceRectangle(rectangleSize, offset, out var rectangle))
                    continue;

                cursorCache.Remember(rectangleSize, nextAngle);
                return rectangle;
            }
        }
        else
        {
            foreach (var offset in positionSource.GetOffsets())
            {
                if (TryPlaceRectangle(rectangleSize, offset, out var rectangle))
                    return rectangle;
            }
        }

        throw new InvalidOperationException("Источник позиций исчерпан, свободное место для прямоугольника не найдено.");
    }

    private bool TryPlaceRectangle(Size size, Point offset, out Rectangle rectangle)
    {
        var location = new Point(
            center.X + offset.X - size.Width / 2,
            center.Y + offset.Y - size.Height / 2);
        rectangle = new Rectangle(location, size);

        if (placedRectangles.Intersects(rectangle))
            return false;

        placedRectangles.Add(rectangle);
        return true;
    }
}
