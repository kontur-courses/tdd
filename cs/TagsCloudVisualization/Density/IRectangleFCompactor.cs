using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization.Density
{
    public interface IRectangleFCompactor
    {
        RectangleF Compact(RectangleF candidate, List<RectangleF> placed, PointF center);
    }
}
