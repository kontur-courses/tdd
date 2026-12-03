using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization
{
    internal static class RectangleExtensions
    {
        public static RectangleF Shift(this RectangleF rectangle, PointF delta) =>
            new(rectangle.X + delta.X, rectangle.Y + delta.Y, rectangle.Width, rectangle.Height);

        public static PointF Center(this RectangleF rectangle) =>
            new(rectangle.X + rectangle.Width / 2, rectangle.Y + rectangle.Height / 2);

        public static RectangleF FromCenter(this PointF center, SizeF size) =>
            new(center.X - size.Width / 2, center.Y - size.Height / 2, size.Width, size.Height);

        public static bool Intersects(this RectangleF a, RectangleF b)
        {
            return a.Left < b.Right
                && b.Left < a.Right
                && a.Top < b.Bottom
                && b.Top < a.Bottom;
        }

        public static bool IntersectsAny(this RectangleF rect, List<RectangleF> other)
        {
            foreach (var rectangle in other)
            {
                if (Intersects(rect, rectangle))
                    return true;
            }
            return false;
        }
    }
}
