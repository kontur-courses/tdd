using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization;

internal static class ArchimedeanSpiral
{
    // Небольшой угловой шаг обеспечивает плавное расположение точек вдоль спирали, значения подобраны эмпирически
    private const double AngleStepRadians = 0.075;

    public static IEnumerable<Point> GeneratePoints(Point center, double pitch)
    {
        for (var angleRadians = AngleStepRadians; ; angleRadians += AngleStepRadians)
        {
            var radius = pitch * angleRadians / (2 * Math.PI);

            var x = Math.Round(center.X + radius * Math.Cos(angleRadians));
            var y = Math.Round(center.Y + radius * Math.Sin(angleRadians));

            yield return new Point((int)x, (int)y);
        }
    }
}
