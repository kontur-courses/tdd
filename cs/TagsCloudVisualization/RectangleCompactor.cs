using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization;

public sealed class RectangleCompactor
{
    private const double MIN_STEP = 0.5;

    private readonly int _indent;

    public RectangleCompactor(int indent)
    {
        if (indent < 0)
            throw new ArgumentOutOfRangeException(nameof(indent), "Indent must be positive.");
        _indent = indent;
    }

    public Rectangle Compact(Rectangle rectangle, Point center, IReadOnlyList<Rectangle> placed)
    {
        var size = rectangle.Size;
        var xCenter = rectangle.X + rectangle.Width / 2.0;
        var yCenter = rectangle.Y + rectangle.Height / 2.0;
        var dx = center.X - xCenter;
        var dy = center.Y - yCenter;
        var distance = Math.Sqrt(dx * dx + dy * dy);

        if (distance < MIN_STEP)
            return rectangle;

        var ux = dx / distance;
        var uy = dy / distance;

        var maxFree = 0.0;
        var step = distance / 2.0;

        while (step >= MIN_STEP)
        {
            var candidateStep = maxFree + step;
            var candidateCenter = new Point(
                (int)(xCenter + ux * candidateStep),
                (int)(yCenter + uy * candidateStep));

            if (!RectangleFactory.CenteredAt(size, candidateCenter).IntersectsAny(placed, _indent))
                maxFree = candidateStep;

            step /= 2.0;
        }

        var finalCenter = new Point(
            (int)(xCenter + ux * maxFree),
            (int)(yCenter + uy * maxFree));

        return RectangleFactory.CenteredAt(size, finalCenter);
    }
}