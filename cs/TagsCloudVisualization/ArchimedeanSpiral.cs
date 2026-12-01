using System.Drawing;

namespace TagsCloudVisualization;

public class ArchimedeanSpiral(Point center) : ICenterPointProvider
{
    private const double AngleStepRadians = 0.1;
    private const double RadiusCoefficient = 1.0;
    private const double StartRadius = 1.0;

    private double currentAngle = 0.0;

    public Point GetNextCenterPosition()
    {
        var currentRadius = StartRadius + RadiusCoefficient * currentAngle;
        
        var x = currentRadius * Math.Cos(currentAngle);
        var y = currentRadius * Math.Sin(currentAngle);

        currentAngle += AngleStepRadians;
        
        return new Point((int)x + center.X, (int)y + center.Y);
    }
}