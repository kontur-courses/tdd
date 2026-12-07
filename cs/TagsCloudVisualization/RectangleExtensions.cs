using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization
{
    public static class RectangleExtensions
    {
        public static bool IntersectsAny(this Rectangle candidate, IReadOnlyList<Rectangle> placed, int indent)
        {
            if (placed.Count == 0)
                return false;

            var inflated = new Rectangle(
                candidate.X - indent,
                candidate.Y - indent,
                candidate.Width + indent * 2,
                candidate.Height + indent * 2);

            for (var i = 0; i < placed.Count; i++)
                if (placed[i].IntersectsWith(inflated))
                    return true;

            return false;
        }
    }
}