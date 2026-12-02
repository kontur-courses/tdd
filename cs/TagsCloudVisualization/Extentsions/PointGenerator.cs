using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Drawing;
using System.Collections;

namespace TagsCloudVisualization.Extentsions
{
    public class PointGenerator : IEnumerable<Point>, IEnumerator<Point>
    {
        private readonly Point center;
        private readonly double radiusStep;
        private readonly double angleStep;

        private int position;
        private Point current;

        public PointGenerator(Point center, double radiusStep, double angleStep)
        {
            this.center = center;
            this.radiusStep = radiusStep;
            this.angleStep = angleStep;
            position = -1;
        }

        public Point Current => current;

        object IEnumerator.Current => Current;

        public void Dispose()
        {
            return;
        }

        public IEnumerator<Point> GetEnumerator()
        {
            return this;
        }

        public bool MoveNext()
        {
            position++;
            var angle = position * angleStep;
            var radius = radiusStep * angle / (Math.PI * 2);
            current = new Point(
                (int)Math.Round(center.X + radius * Math.Cos(angle)),
                (int)Math.Round(center.Y + radius * Math.Sin(angle))
            );
            return true;
        }

        public void Reset()
        {
            position = -1;
            current = Point.Empty;
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}
