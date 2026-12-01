using System.Drawing;

namespace TagsCloudVisualization;

public class ArchimedeanSpiral : ICenterPointProvider
{
    private const double DefaultAngleStepRadians = Math.PI / 2;
    private const double DefaultRadiusCoefficient = 5;
    private const double DefaultStartRadius = 0;

    private readonly Point center;
    private readonly double angleStepRadians;
    private readonly double radiusCoefficient;
    private readonly double startRadius;

    private double currentAngle = 0.0;

    public ArchimedeanSpiral(
        Point center,
        double angleStepRadians = DefaultAngleStepRadians,
        double radiusCoefficient = DefaultRadiusCoefficient,
        double startRadius = DefaultStartRadius)
    {
        ArgumentOutOfRangeException.ThrowIfLessThan(angleStepRadians, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(radiusCoefficient, 0);
        ArgumentOutOfRangeException.ThrowIfLessThan(startRadius, 0);
        
        this.center = center;
        this.angleStepRadians = angleStepRadians;
        this.radiusCoefficient = radiusCoefficient;
        this.startRadius = startRadius;
    }

    public Point GetNextCenterPosition()
    {
        var currentRadius = startRadius + radiusCoefficient * currentAngle;
        
        var x = currentRadius * Math.Cos(currentAngle);
        var y = currentRadius * Math.Sin(currentAngle);

        currentAngle += angleStepRadians;
        
        return new Point((int)x + center.X, (int)y + center.Y);
    }
    
    public static ArchimedeanSpiral CreateDefault(Point center) =>
        new(center, DefaultAngleStepRadians, DefaultRadiusCoefficient, DefaultStartRadius);
}