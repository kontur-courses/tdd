using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace TagsCloudVisualization;

public static class RectangleFactory
{
    public static void EnsureValid(Size size)
    {
        if (size.Width <= 0 || size.Height <= 0)
            throw new ArgumentException("Rectangle size must be positive.", nameof(size));
    }

    public static Rectangle CenteredAt(Size size, Point center)
    {
        var x = (int)Math.Round(center.X - size.Width / 2.0, MidpointRounding.AwayFromZero);
        var y = (int)Math.Round(center.Y - size.Height / 2.0, MidpointRounding.AwayFromZero);
        return new Rectangle(new Point(x, y), size);
    }
}