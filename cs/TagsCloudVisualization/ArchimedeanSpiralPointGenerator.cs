using System.Drawing;

namespace TagsCloudVisualization;

public class ArchimedeanSpiralPointGenerator : IPointGenerator
{
    public double TurnSpacing { get; init; }
    public double PointSpacing { get; init; }
    public double AngleStep { get; init; }

    public ArchimedeanSpiralPointGenerator(double turnSpacing = 5, double pointSpacing = 5, double angleStep = 0.1)
    {
        TurnSpacing = turnSpacing;
        PointSpacing = pointSpacing;
        AngleStep = angleStep;
    }

    public IEnumerable<Point> Generate(Point center)
    {
        var angle = 0.0;
        while (true)
        {
            var radius = TurnSpacing * angle / (2 * Math.PI);
            var offsetX = (int)Math.Round(radius * Math.Cos(angle));
            var offsetY = (int)Math.Round(radius * Math.Sin(angle));
            var newPoint = new Point(center.X + offsetX, center.Y + offsetY);
            yield return newPoint;
            angle += AngleStep;
        }
    }
}