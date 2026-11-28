using System.Drawing;

namespace TagsCloudVisualization;

interface ISearch
{
    public Point GetNextRectanglePosition(Size rectangleSize, IReadOnlyList<Rectangle> placedRectangles);
}

public class ArchimedSearchSpiral(Point spiralCenter) : ISearch
{
    public PointF SpiralCenter { get; } = spiralCenter;
    private const double SearchStepPixels = 2.0;

    public Point GetNextRectanglePosition(Size rectangleSize, IReadOnlyList<Rectangle> placedRectangles)
    {
        if (placedRectangles.Count == 0) return GetRectangleLeftTop(SpiralCenter, rectangleSize);

        return GetSpiralPoints(rectangleSize).Select(spiralPoint => GetRectangleLeftTop(spiralPoint, rectangleSize))
            .First(rectangleLeftTop =>
                !IntersectsAny(new Rectangle(rectangleLeftTop, rectangleSize), placedRectangles));
    }

    private IEnumerable<PointF> GetSpiralPoints(Size rectangleSize)
    {
        var turnSpacing = Math.Min(rectangleSize.Width, rectangleSize.Height) / 2.0;
        var radialGrowthPerRadian = turnSpacing / (2 * Math.PI);
        var angleRadians = Math.PI * 0;

        while (true)
        {
            var radial = radialGrowthPerRadian * angleRadians;
            yield return GetSpiralPoint(radial, angleRadians);

            angleRadians += GetAngleStep(radial, radialGrowthPerRadian);
        }
    }

    private static double GetAngleStep(double radial, double radialGrowthPerRadian)
    {
        var angleSpeed = Math.Sqrt(radialGrowthPerRadian * radialGrowthPerRadian + radial * radial);
        return SearchStepPixels / angleSpeed;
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