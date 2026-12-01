using System.Drawing;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization;

internal class ArchimedSpiralPositionFinder(Point spiralCenter) : IRectanglePositionFinder
{
    private readonly Dictionary<Size, double> lastAngleBySize = new();
    internal PointF SpiralCenter { get; } = spiralCenter;
    private const double SearchStepPixels = 2.0;
    private const double MaxAngleStepRadians = Math.PI / 18;

    public Point GetNextRectanglePosition(Size rectangleSize,
        IRectangleGrid grid)
    {
        if (rectangleSize.Height <= 0 || rectangleSize.Width <= 0)
            throw new ArgumentOutOfRangeException(nameof(rectangleSize), rectangleSize,
                "Rectangle's size must be positive integer!");
        
        var startAngle = lastAngleBySize.GetValueOrDefault(rectangleSize);

        foreach (var (spiralPoint, angle) in GetSpiralPoints(rectangleSize, startAngle))
        {
            var rectangleLeftTop = GetRectangleLeftTop(spiralPoint, rectangleSize);
            if (grid.IntersectsAny(new Rectangle(rectangleLeftTop, rectangleSize)))
                continue;
            
            lastAngleBySize[rectangleSize] = angle;
            return rectangleLeftTop;
        }
        
        throw new InvalidOperationException("The spiral is infinite!");
    }

    private IEnumerable<(PointF, double)> GetSpiralPoints(Size rectangleSize, double startAngle)
    {
        var radialGrowthPerRadian = GetSpiralStretchingSpeed(rectangleSize);
        var angleRadians = startAngle;

        while (true)
        {
            var radial = radialGrowthPerRadian * angleRadians;
            yield return (GetSpiralPoint(radial, angleRadians), angleRadians);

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