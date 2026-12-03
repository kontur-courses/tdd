using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Density;
using TagsCloudVisualization.Spiral;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization.Layout
{
    public class CircularCloudLayouter : ILayouter
    {
        private readonly PointF center;
        private readonly IPointGenerator pointGenerator;
        private readonly IRectangleFCompactor compactor;
        private readonly List<RectangleF> placedRectangles;

        public List<RectangleF> PlacedRectangles => placedRectangles;

        public CircularCloudLayouter(PointF center)
        {
            this.center = center;
            pointGenerator = new ArchimedeanSpiral(center);
            compactor = new CenterwardCompactor();
            placedRectangles = new();
        }

        public CircularCloudLayouter(PointF center, IPointGenerator pointGenerator, IRectangleFCompactor compactor)
        {
            if (pointGenerator is null)
                throw new ArgumentNullException("PointGenerator must be not null");
            if (compactor is null)
                throw new ArgumentNullException("Compactor must be not null");

            this.center = center;
            this.pointGenerator = pointGenerator;
            this.compactor = compactor;
            placedRectangles = new();
        }

        public RectangleF PutNextRectangle(SizeF rectangleSize)
        {
            EnsureValidSize(rectangleSize);

            var candidate = FindFreePosition(rectangleSize);
            var compacted = compactor.Compact(candidate, placedRectangles, center);

            placedRectangles.Add(compacted);

            return compacted;
        }

        private RectangleF FindFreePosition(SizeF rectangleSize)
        {
            while (true)
            {
                var point = pointGenerator.GetNextPoint();

                var rectangleCentre = new PointF(point.X - rectangleSize.Width / 2, point.Y - rectangleSize.Height / 2);
                var candidate = new RectangleF(rectangleCentre, rectangleSize);

                if (!candidate.IntersectsAny(placedRectangles))
                {
                    return candidate;
                }
            }
        }
        private void EnsureValidSize(SizeF rectangleSize)
        {
            if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
            {
                throw new ArgumentException(
                    $"Rectangle size must be positive");
            }
        }
    }
}
