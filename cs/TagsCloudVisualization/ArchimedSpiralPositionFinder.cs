using System.Drawing;

namespace TagsCloudVisualization;

interface IRectanglePositionFinder
{
    Point GetNextRectanglePosition(Size rectangleSize, IReadOnlyList<Rectangle> placedRectangles);
}

internal class ArchimedSpiralPositionFinder(Point spiralCenter) : IRectanglePositionFinder
{
    internal PointF SpiralCenter { get; } = spiralCenter;
    private const double SearchStepPixels = 2.0;
    private const double MaxAngleStepRadians = Math.PI / 18;

    public Point GetNextRectanglePosition(Size rectangleSize, IReadOnlyList<Rectangle> placedRectangles)
    {
        if (rectangleSize.Height <= 0 || rectangleSize.Width <= 0)
            throw new ArgumentException("Rectangle's size must be positive integer!");
        if (placedRectangles.Count == 0) return GetRectangleLeftTop(SpiralCenter, rectangleSize);

        return GetSpiralPoints(rectangleSize).Select(spiralPoint => GetRectangleLeftTop(spiralPoint, rectangleSize))
            .First(rectangleLeftTop =>
                !IntersectsAny(new Rectangle(rectangleLeftTop, rectangleSize), placedRectangles));
    }

    private IEnumerable<PointF> GetSpiralPoints(Size rectangleSize)
    {
        var radialGrowthPerRadian = GetSpiralStretchingSpeed(rectangleSize);
        double angleRadians = 0;

        while (true)
        {
            var radial = radialGrowthPerRadian * angleRadians;
            yield return GetSpiralPoint(radial, angleRadians);

            angleRadians += GetAngleStep(radial, radialGrowthPerRadian);
        }
    }

    /// <summary>Возвращает параметр <c>a</c> архимедовой спирали <c>r = a · θ</c>:
    /// на сколько пикселей растёт радиус при повороте на 1 радиан</summary>
    /// <remarks>Расстояние между соседними витками принято равным половине меньшей стороны прямоугольника.
    /// Так спираль достаточно плотная и не пропускает свободные места между уже размещёнными
    /// прямоугольниками. Один виток занимает полный оборот в 2π радиан, поэтому <c>a = расстояние между витками / 2π</c></remarks>
    /// <param name="rectangleSize">Размер размещаемого прямоугольника</param>
    /// <returns>Прирост радиуса спирали (в пикселях) на один радиан</returns>
    private static double GetSpiralStretchingSpeed(Size rectangleSize)
    {
        var turnSpacing = Math.Min(rectangleSize.Width, rectangleSize.Height) / 2.0;
        var radialGrowthPerRadian = turnSpacing / (2 * Math.PI);
        return radialGrowthPerRadian;
    }

    /// <summary>Вычисляет значение в радианах θ, на которое поворачивается спираль.</summary>
    /// <param name="radial">Текущий радиус спирали</param>
    /// <param name="radialGrowthPerRadian">Параметр в уравнении архимедовой спирали: r = a · θ</param>
    /// <remarks>Длина дуги на радиан равна <c>√(a² + r²)</c>, поэтому у центра шаг по углу большой,
    /// а на больших радиусах маленький. Чем больше <see cref="SearchStepPixels"/>, тем быстрее поиск,
    /// но выше риск пропустить свободное место</remarks>
    /// <returns>Дельта угла, на которую совершается поворот</returns>
    private static double GetAngleStep(double radial, double radialGrowthPerRadian)
    {
        var angleSpeed = Math.Sqrt(radialGrowthPerRadian * radialGrowthPerRadian + radial * radial);
        return Math.Min(SearchStepPixels / angleSpeed, MaxAngleStepRadians);
    }

    private static bool IntersectsAny(Rectangle candidate, IReadOnlyList<Rectangle> placedRectangles) =>
        placedRectangles.Any(r => r.IntersectsWith(candidate));

    private PointF GetSpiralPoint(double radial, double angle)
    {
        var x = SpiralCenter.X + radial * Math.Cos(angle);
        var y = SpiralCenter.Y + radial * Math.Sin(angle);
        return new PointF((float)x, (float)y);
    }

    private static Point GetRectangleLeftTop(PointF spiralPoint, Size rectangleSize) =>
        new()
        {
            X = (int)Math.Round(spiralPoint.X - rectangleSize.Width / 2.0),
            Y = (int)Math.Round(spiralPoint.Y - rectangleSize.Height / 2.0)
        };
}