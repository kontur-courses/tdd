using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization.Layout
{
    public interface ILayouter
    {
        RectangleF PutNextRectangle(SizeF rectangleSize);
    }
}
