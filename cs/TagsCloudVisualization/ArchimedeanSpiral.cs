using System.Drawing;
using TagsCloudVisualization.Abstractions;
using TagsCloudVisualization.Extentsions; 
namespace TagsCloudVisualization
{
    public sealed class ArchimedeanSpiral : ISpiral
    {
        private readonly Point center;
        private readonly double radiusStep;
        private readonly double angleStep;

        private readonly PointGenerator pointGenerator;


        public ArchimedeanSpiral(Point center, double radiusStep = 0.5, double angleStep = Math.PI / 32)
        {
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(radiusStep);
            ArgumentOutOfRangeException.ThrowIfNegativeOrZero(angleStep);

            this.center = center;
            this.radiusStep = radiusStep;
            this.angleStep = angleStep;
            pointGenerator = new PointGenerator(center, radiusStep, angleStep);
        }

        public IEnumerable<Point> GetPoints()
        {
            return pointGenerator;
        }
    }
}