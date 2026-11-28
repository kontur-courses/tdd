using System.Drawing;
using TagsCloudVisualization.Abstractions;
namespace TagsCloudVisualization
{
    public sealed class ArchimedeanSpiral : ISpiral
    {
        private readonly Point center;
        private readonly double radiusStep;
        private readonly double angleStep;

        public ArchimedeanSpiral(Point center, double radiusStep = 0.5, double angleStep = Math.PI / 32)
        {
            if (radiusStep <= 0) throw new ArgumentOutOfRangeException(nameof(radiusStep));
            if (angleStep <= 0) throw new ArgumentOutOfRangeException(nameof(angleStep));

            this.center = center;
            this.radiusStep = radiusStep;
            this.angleStep = angleStep;
        }

        public IEnumerable<Point> GetPoints()
        {
            for(var i = 0; ;i++)
            {
                var angle = i * angleStep;
                var radius = radiusStep * angleStep / (Math.PI * 2);

                yield return new Point(
                    (int)Math.Round(center.X + radius * Math.Cos(angle)), //  X координата 
                    (int)Math.Round(center.Y + radius * Math.Sin(angle))); // Y координта
            }



        }
    }
}