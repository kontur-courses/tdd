using System.Drawing;

namespace TagsCloudVisualization;

public class CircularCloudLayouter
{
    private readonly Point center;
    private readonly List<Rectangle> rectangles = new();
    private readonly Dictionary<Size, double> nextAngles = new();

    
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

        for (var angle = nextAngles.GetValueOrDefault(rectangleSize);
             ; 
             angle += angleStep)
        {
            
            var candidate = CreateCandidate(rectangleSize, angle);
            
            if (!HasEnoughSpace(candidate)) { continue; }
            
            rectangles.Add(candidate);
            nextAngles[rectangleSize] = angle + angleStep;
            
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
