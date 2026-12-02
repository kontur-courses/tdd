using System.Drawing;
using FluentAssertions;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

/// <summary>
/// Проверка геометрии облака и размеров
/// </summary>
[TestFixture]
public class CircularCloudLayouterTests
{
    /// <summary>
    /// Длина стороны квадратов для проверок формы и плотности
    /// </summary>
    private const int SquareSide = 10;

    /// <summary>
    /// Проверяет сохранение размера и центрирование первого прямоугольника
    /// </summary>
    /// <param name="width">Ширина первого прямоугольника</param>
    /// <param name="height">Высота первого прямоугольника</param>
    [TestCase(20, 10)]
    [TestCase(21, 11)]
    public void PutNextRectangle_FirstRectangle_CentersRectangleAndPreservesSize(int width, int height)
    {
        var center = new Point(32, -17);
        var layouter = new CircularCloudLayouter(center);
        var size = new Size(width, height);

        var rectangle = layouter.PutNextRectangle(size);

        var centerX = rectangle.Left + rectangle.Width / 2.0;
        var centerY = rectangle.Top + rectangle.Height / 2.0;
        rectangle.Size.Should().Be(size);
        centerX.Should().BeApproximately(center.X, 0.5);
        centerY.Should().BeApproximately(center.Y, 0.5);
    }

    /// <summary>
    /// Проверяет, что все прямоугольники сохраняют заданные размеры и попарно не пересекаются
    /// </summary>
    [Test]
    public void PutNextRectangle_MultipleRectangles_PreservesSizesWithoutOverlaps()
    {
        var layouter = new CircularCloudLayouter(Point.Empty);
        var random = new Random(42);
        var sizes = new Size[50];
        for (var i = 0; i < sizes.Length; i++)
        {
            sizes[i] = new Size(random.Next(5, 40), random.Next(5, 30));
        }

        var rectangles = sizes.Select(layouter.PutNextRectangle).ToArray();

        for (var i = 0; i < rectangles.Length; i++)
        {
            rectangles[i].Size.Should().Be(sizes[i]);
            for (var j = 0; j < i; j++)
            {
                rectangles[i].IntersectsWith(rectangles[j]).Should()
                    .BeFalse("rectangles {0} and {1} should have no common area", i, j);
            }
        }
    }

    /// <summary>
    /// Сравнивает крайние проекции центров квадратов в восьми направлениях,
    /// наименьшая должна составлять хотя бы 85% от наибольшей
    /// </summary>
    [Test]
    public void PutNextRectangle_IdenticalSquares_ExtendsCloudEvenlyFromCenter()
    {
        var center = new Point(70, -35);
        var layouter = new CircularCloudLayouter(center);
        var directions = new[] { (1, 0), (1, 1), (0, 1), (-1, 1), (-1, 0), (-1, -1), (0, -1), (1, -1) };

        var rectangles = PlaceSquares(layouter);

        var distances = new List<double>();
        foreach (var (x, y) in directions)
        {
            var farthest = 0.0;
            foreach (var rectangle in rectangles)
            {
                var offsetX = rectangle.Left + SquareSide / 2 - center.X;
                var offsetY = rectangle.Top + SquareSide / 2 - center.Y;
                var projection = offsetX * x + offsetY * y;
                farthest = Math.Max(farthest, projection);
            }

            distances.Add(farthest / Math.Sqrt(x * x + y * y));
        }

        var shortest = distances.Min();
        var longest = distances.Max();
        shortest.Should().BePositive().And.BeGreaterThanOrEqualTo(longest * 0.85);
    }

    /// <summary>
    /// Проверяет, что 64 квадрата занимают не менее 70% площади круга, охватывающего облако
    /// </summary>
    [Test]
    public void PutNextRectangle_IdenticalSquares_FillsAtLeastSeventyPercentOfEnclosingCircle()
    {
        var center = Point.Empty;
        var layouter = new CircularCloudLayouter(center);

        var rectangles = PlaceSquares(layouter);

        var radiusSquared = 0.0;
        foreach (var rectangle in rectangles)
        {
            var x = Math.Max(Math.Abs(rectangle.Left - center.X), Math.Abs(rectangle.Right - center.X));
            var y = Math.Max(Math.Abs(rectangle.Top - center.Y), Math.Abs(rectangle.Bottom - center.Y));
            radiusSquared = Math.Max(radiusSquared, x * x + y * y);
        }

        var squaresArea = rectangles.Length * SquareSide * SquareSide;
        var coverage = squaresArea / (Math.PI * radiusSquared);
        coverage.Should().BeInRange(0.70, 1.0);
    }

    /// <summary>
    /// Проверяет, что отрицательные стороны преобразуются в положительные при размещении
    /// </summary>
    /// <param name="width">Ширина проверяемого прямоугольника</param>
    /// <param name="height">Высота проверяемого прямоугольника</param>
    [TestCase(-20, 10)]
    [TestCase(20, -10)]
    [TestCase(-20, -10)]
    public void PutNextRectangle_NegativeSide_UsesAbsoluteSize(int width, int height)
    {
        var layouter = new CircularCloudLayouter(Point.Empty);
        var size = new Size(width, height);
        var expected = new Rectangle(-10, -5, 20, 10);

        var rectangle = layouter.PutNextRectangle(size);

        rectangle.Should().Be(expected);
    }

    /// <summary>
    /// Проверяет исключение для нулевой стороны или стороны, модуль которой выходит за пределы int
    /// </summary>
    /// <param name="width">Ширина проверяемого прямоугольника</param>
    /// <param name="height">Высота проверяемого прямоугольника</param>
    [TestCase(0, 10)]
    [TestCase(10, 0)]
    [TestCase(int.MinValue, 10)]
    [TestCase(10, int.MinValue)]
    public void PutNextRectangle_ZeroOrIntMinValueSide_ThrowsArgumentOutOfRangeException(int width, int height)
    {
        var layouter = new CircularCloudLayouter(Point.Empty);
        var size = new Size(width, height);

        var putRectangle = new Action(delegate
        {
            layouter.PutNextRectangle(size);
        });

        putRectangle.Should().Throw<ArgumentOutOfRangeException>().WithParameterName("rectangleSize");
    }

    /// <summary>
    /// Размещает 64 одинаковых квадрата для проверок формы и плотности облака
    /// </summary>
    /// <param name="layouter">Экземпляр раскладчика с заданным центром</param>
    /// <returns>Массив размещённых квадратов</returns>
    private static Rectangle[] PlaceSquares(CircularCloudLayouter layouter)
    {
        var rectangles = new Rectangle[64];
        var size = new Size(SquareSide, SquareSide);
        for (var i = 0; i < rectangles.Length; i++)
        {
            rectangles[i] = layouter.PutNextRectangle(size);
        }

        return rectangles;
    }
}