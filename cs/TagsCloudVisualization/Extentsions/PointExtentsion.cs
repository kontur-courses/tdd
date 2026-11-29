
using System.Drawing;

namespace TagsCloudVisualization.Extentsions
{
    public static class PointExtentsion
    {
        public static double DistanceBetween(this Point a, Point b)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            return Math.Sqrt(dx * dx + dy * dy);
        }
    }
}
