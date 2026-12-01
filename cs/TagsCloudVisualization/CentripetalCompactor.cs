using System.Drawing;
using TagsCloudVisualization.Abstractions;
using TagsCloudVisualization.Extentions;

namespace TagsCloudVisualization
{
    public sealed class CentripetalCompactor : ICentripetalCompactor
    {
        private readonly int step;
        private readonly int maxIterations;
        public CentripetalCompactor(int step = 1, int maxIterations = 10_000)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(step);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(maxIterations);

            this.step = step;
            this.maxIterations = maxIterations;
        }

        public Rectangle Compact(Rectangle candidate,
            List<Rectangle> placed,
            Point center)
        {
            var current = candidate;

            for (var i = 0; i < maxIterations; i++)
            {
                var afterX = TryShift(current, placed, StepToward(center.X - current.CenterX()), 0);
                var afterY = TryShift(afterX, placed, 0, StepToward(center.Y - afterX.CenterY()));

                if (afterY == current)
                    break;

                current = afterY;
            }

            return current;
        }


        private int StepToward(int distanceToCenter) =>
           Math.Sign(distanceToCenter) * Math.Min(step, Math.Abs(distanceToCenter));

        private Rectangle TryShift(Rectangle rectangle, List<Rectangle> placed, int dx, int dy)
        {
            var shifted = rectangle;
            shifted.Offset(dx, dy);

            return placed.Any(other => other.IntersectsWith(shifted)) ? rectangle : shifted;
        }

    }
}