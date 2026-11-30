using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization;

public sealed class UnwindingSpiral
{
    private const double DefaultDistanceBetweenTurns = 1;
    private const double DefaultAngleStep = 0.1;
    private const double FullTurnAngle = 2 * Math.PI;

    private readonly double distanceBetweenTurns;
    private readonly double angleStep;

    public UnwindingSpiral(
        double distanceBetweenTurns = DefaultDistanceBetweenTurns,
        double angleStep = DefaultAngleStep)
    {
        ValidatePositive(distanceBetweenTurns, nameof(distanceBetweenTurns));
        ValidatePositive(angleStep, nameof(angleStep));
        this.distanceBetweenTurns = distanceBetweenTurns;
        this.angleStep = angleStep;
    }

    public IEnumerable<Point> GeneratePoints(Point center)
    {
        for (var pointIndex = 0; ; pointIndex++)
            yield return GetPoint(center, pointIndex * angleStep);
    }

    private Point GetPoint(Point center, double angle)
    {
        var radius = distanceBetweenTurns * angle / FullTurnAngle;
        var offset = new Size(
            (int)Math.Round(radius * Math.Cos(angle)),
            (int)Math.Round(radius * Math.Sin(angle)));
        return center + offset;
    }

    private static void ValidatePositive(double value, string parameterName)
    {
        if (!double.IsFinite(value) || value <= 0)
            throw new ArgumentOutOfRangeException(parameterName, $"{parameterName} must be positive");
    }
}
