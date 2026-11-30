using System.Drawing;
using TagCloudVisualization.Geometry;

namespace TagCloudVisualization.Layout;

public class CloudCompactor(Point center, RectangleCollisionIndex index)
{
    public Rectangle MoveTowardsCenter(Rectangle rectangle)
    {
        bool moved;
        do
        {
            var movedX = TryShift(ref rectangle, StepTowards(center.X - rectangle.GetCenter().X), 0);
            var movedY = TryShift(ref rectangle, 0, StepTowards(center.Y - rectangle.GetCenter().Y));
            moved = movedX || movedY;
        } while (moved);

        return rectangle;
    }
    
    private static int StepTowards(float offsetToCenter) =>
        Math.Abs(offsetToCenter) >= 1 ? Math.Sign(offsetToCenter) : 0;

    private bool TryShift(ref Rectangle rectangle, int dx, int dy)
    {
        if (dx == 0 && dy == 0)
            return false;
        var shifted = rectangle;
        shifted.Offset(dx, dy);
        
        if (!index.IsFree(shifted))
            return false;
        rectangle = shifted;
        return true;
    }
}
