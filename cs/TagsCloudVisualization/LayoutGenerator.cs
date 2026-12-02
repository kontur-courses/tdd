using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Подбирает размеры прямоугольников по конфигу и размещает их в облаке
/// </summary>
public static class LayoutGenerator
{
    /// <summary>
    /// Создаёт прямоугольники в заданных диапазонах размеров и вычисляет их позиции
    /// </summary>
    /// <param name="center">Центр облака</param>
    /// <param name="layout">Количество прямоугольников, диапазоны размеров и палитра раскладки</param>
    /// <param name="random">Генератор случайных чисел для выбора размеров</param>
    /// <returns>Прямоугольники в порядке их размещения</returns>
    /// <exception cref="InvalidDataException">
    /// Заданы невалидное количество, пустая палитра или недопустимый диапазон размеров
    /// </exception>
    public static Rectangle[] CreateRectangles(Point center, LayoutConfig layout, Random random)
    {
        if (layout.Count <= 0 || layout.Colors.Length == 0)
        {
            throw new InvalidDataException($"{layout.FileName} needs a positive Count and at least one color.");
        }

        if (layout.MinWidth <= 0 ||
            layout.MinWidth > layout.MaxWidth ||
            layout.MinHeight <= 0 ||
            layout.MinHeight > layout.MaxHeight)
        {
            throw new InvalidDataException($"{layout.FileName} has an invalid size range.");
        }

        var layouter = new CircularCloudLayouter(center);
        var rectangles = new Rectangle[layout.Count];
        for (var i = 0; i < rectangles.Length; i++)
        {
            var width = NextSide(random, layout.MinWidth, layout.MaxWidth);
            var height = NextSide(random, layout.MinHeight, layout.MaxHeight);
            rectangles[i] = layouter.PutNextRectangle(new Size(width, height));
        }

        return rectangles;
    }

    /// <summary>
    /// Выбирает длину стороны из заданного диапазона, включая обе границы
    /// </summary>
    /// <param name="random">Генератор случайных чисел</param>
    /// <param name="min">Минимальная положительная длина стороны</param>
    /// <param name="max">Максимальная длина стороны</param>
    /// <returns>Длина стороны в пределах диапазона</returns>
    private static int NextSide(Random random, int min, int max)
    {
        if (min == max)
        {
            return min;
        }

        var range = max - min + 1;
        return min + random.Next(range);
    }
}