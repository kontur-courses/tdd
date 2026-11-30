using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization;

internal static class ArchimedeanSpiral
{
    // Небольшой угловой шаг обеспечивает плавное расположение точек вдоль спирали, значения подобраны эмпирически
    private const double AngleStepRadians = 0.075;

    public static IEnumerable<Point> GeneratePoints(
        Point center,
        double pitch,
        double maximumRadius)
    {
        var maximumAngle = maximumRadius * 2 * Math.PI / pitch + AngleStepRadians;

        for (var angle = AngleStepRadians; angle <= maximumAngle; angle += AngleStepRadians)
        {
            var radius = pitch * angle / (2 * Math.PI);

            var x = Math.Round(center.X + radius * Math.Cos(angle));
            var y = Math.Round(center.Y + radius * Math.Sin(angle));

            if (x < int.MinValue || x > int.MaxValue ||
                y < int.MinValue || y > int.MaxValue)
                continue;

            yield return new Point((int)x, (int)y);
        }
    }
}
