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
            var movedX = TryShift(ref rectangle, Math.Sign(center.X - rectangle.GetCenter().X), 0);
            var movedY = TryShift(ref rectangle, 0, Math.Sign(center.Y - rectangle.GetCenter().Y));
            moved = movedX || movedY;
        } while (moved);

        return rectangle;
    }

    private bool TryShift(ref Rectangle rect, int dx, int dy)
    {
        if (dx == 0 && dy == 0)
            return false;
        
        var shifted = rect; 
        shifted.Offset(dx, dy);
        
        if (!index.IsFree(shifted))
            return false;
        
        rect = shifted;
        return true;
    }
}
