using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization.Density
{
    internal class CenterwardCompactor : IRectangleFCompactor
    {
        private readonly float step;
        private int maxIterations = 100000;

        public CenterwardCompactor(float step = 0.01f)
        {
            if (step <= 0) throw new ArgumentException(
                    $"CenterwardCompactor step must be positive");
            this.step = step;
        }

        public RectangleF Compact(RectangleF candidate, List<RectangleF> placed, PointF center)
        {
            var current = candidate;
            

            for (var i = 0; i < maxIterations; i++)
            {
                var from = current.Center();
                var dx = center.X - from.X;
                var dy = center.Y - from.Y;
                var length = MathF.Sqrt(dx * dx + dy * dy);

                if (length < 1e-6f)
                    return current;

                var direction = new PointF(dx / length, dy / length);

                var step = MathF.Min(this.step, length);
                var next = current.Shift(new PointF(direction.X * step, direction.Y * step));

                if (next.IntersectsAny(placed))
                    return current;

                current = next;
            }

            return current;
        }


        private static PointF? DirectionToCenter(RectangleF rectangle, PointF center)
        {
            var from = rectangle.Center();
            var dx = center.X - from.X;
            var dy = center.Y - from.Y;
            var length = MathF.Sqrt(dx * dx + dy * dy);

            if (length < 1e-6f)
                return null;

            return new PointF(dx / length, dy / length);
        }
    }
}
