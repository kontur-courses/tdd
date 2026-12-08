using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization;

public class ArchimedeanSpiral
{
    private const double SEARCH_STEP_PIXELS = 1.0;
    private const double MAX_ANGLE_STEP_RADIANS = Math.PI / 18;

    private readonly PointF spiralCenter;
    private readonly Dictionary<Size, double> lastAngleBySize = new();

    public ArchimedeanSpiral(Point spiralCenter)
    {
        this.spiralCenter = spiralCenter;
    }

    public Point GetNextRectanglePosition(Size rectangleSize, RectangleGrid grid)
    {
        rectangleSize.EnsureValid();

        var angle = lastAngleBySize.GetValueOrDefault(rectangleSize);
        var radialGrowth = GetStretchingSpeedRatio(rectangleSize);

        while (true)
        {
            var radial = radialGrowth * angle;
            var spiralPoint = GetSpiralPoint(radial, angle);
            var rectangleLeftTop = GetLeftTopRectanglePoint(spiralPoint, rectangleSize);

            if (!grid.IntersectsAny(new Rectangle(rectangleLeftTop, rectangleSize)))
            {
                lastAngleBySize[rectangleSize] = angle;
                return rectangleLeftTop;
            }

            angle += GetAngleStep(radial, radialGrowth);
        }
    }

    private PointF GetSpiralPoint(double radial, double angle) => new(
    (float)(spiralCenter.X + radial * Math.Cos(angle)),
    (float)(spiralCenter.Y + radial * Math.Sin(angle)));

    private static double GetStretchingSpeedRatio(Size rectangleSize)
    {
        var turnSpacing = Math.Min(rectangleSize.Width, rectangleSize.Height) / 4.0;
        return turnSpacing / (2 * Math.PI);
    }

    private static double GetAngleStep(double radial, double radialGrowth)
    {
        var arcSpeed = Math.Sqrt(radialGrowth * radialGrowth + radial * radial);
        return Math.Min(SEARCH_STEP_PIXELS / arcSpeed, MAX_ANGLE_STEP_RADIANS);
    }

    private static Point GetLeftTopRectanglePoint(PointF spiralPoint, Size rectangleSize) =>
    new()
    {
        X = (int)Math.Round(spiralPoint.X - rectangleSize.Width / 2.0),
        Y = (int)Math.Round(spiralPoint.Y - rectangleSize.Height / 2.0)
    };
}
