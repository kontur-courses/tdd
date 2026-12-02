using System.Drawing;

namespace TagsCloudVisualization.Layout;

public class ArchimedeanSpiralGenerator : ISpiralGenerator
{
    public ArchimedeanSpiralGenerator(Point center, double spiralStep = 0.5, double angleStep = 0.05)
    {
        if (!double.IsFinite(spiralStep) || spiralStep <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(spiralStep),
                spiralStep,
                "Spiral step must be a positive finite number.");
        }

        if (!double.IsFinite(angleStep) || angleStep <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(angleStep),
                angleStep,
                "Angle step must be a positive finite number.");
        }

        Center = center;
        SpiralStep = spiralStep;
        AngleStep = angleStep;
    }

    public double SpiralStep { get; }

    public double AngleStep { get; }

    public Point Center { get; }

    public IEnumerable<Point> GetPoints()
    {
        Point? previousPoint = null;
        var angle = 0.0;

        while (true)
        {
            var radius = SpiralStep * angle;
            var x = Center.X + (int)Math.Round(radius * Math.Cos(angle));
            var y = Center.Y + (int)Math.Round(radius * Math.Sin(angle));
            var currentPoint = new Point(x, y);

            if (currentPoint != previousPoint)
            {
                yield return currentPoint;
                previousPoint = currentPoint;
            }

            angle += AngleStep;
        }
    }
}