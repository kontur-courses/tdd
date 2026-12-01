using System.Drawing;

namespace TagsCloudVisualization;

public class CircularCloudLayouter
{
    private readonly Point center;
    private readonly List<Rectangle> rectangles = new();
    private Size cachedRectangleSize = Size.Empty;
    private double cachedNextAngle;
    
    public CircularCloudLayouter(Point center)
    {
        this.center = center;
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        if (rectangleSize.Height <= 0 || rectangleSize.Width <= 0)
        {
            throw new ArgumentOutOfRangeException(
                nameof(rectangleSize),
                rectangleSize,
                "The rectangle size must be positive!");
        }
        
        const double angleStep = 0.25;
        
        var isCandidateBigger =
            rectangleSize.Width >= cachedRectangleSize.Width &&
            rectangleSize.Height >= cachedRectangleSize.Height;
        
        var startAngle = isCandidateBigger ? cachedNextAngle : 0.0;
        
        for (var angle = startAngle;
             ; 
             angle += angleStep)
        {
            
            var candidate = CreateCandidate(rectangleSize, angle);
            
            if (!HasEnoughSpace(candidate)) { continue; }
            
            rectangles.Add(candidate);
            
            if (isCandidateBigger)
            {
                cachedRectangleSize = rectangleSize;
                cachedNextAngle = angle + angleStep;
            }
            
            return candidate;
        }
    }

    private Rectangle CreateCandidate(Size rectangleSize, double angle)
    {
        const double radiusGrowth = 4.0;
        var radius = radiusGrowth * angle;
        var offsetX = (int)Math.Round(radius * Math.Cos(angle));
        var offsetY = (int)Math.Round(radius * Math.Sin(angle));

        return new Rectangle(
            center.X + offsetX - rectangleSize.Width / 2,
            center.Y + offsetY - rectangleSize.Height / 2,
            rectangleSize.Width,
            rectangleSize.Height);
        
    }
    
    private bool HasEnoughSpace(Rectangle candidate)
    {
        const int gap = 2;
        candidate.Inflate(gap, gap);
        
        return !rectangles.Any(placed => placed.IntersectsWith(candidate));

    }
}
