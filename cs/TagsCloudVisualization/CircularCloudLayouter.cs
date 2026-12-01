using System.Drawing;

namespace TagsCloudVisualization;

public class CircularCloudLayouter
{
    private readonly Point center;
    private readonly List<Rectangle> rectangles = new();
    private readonly Dictionary<Size, double> availableAngles = new();

    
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
        
        const int gap = 2;
        const double angleStep = 0.25;
        const double radiusGrowth = 4.0;
        availableAngles.TryGetValue(rectangleSize, out var angle);

        while (true)
        {
            var radius = radiusGrowth * angle;
            var offsetX = (int)Math.Round(radius * Math.Cos(angle));
            var offsetY = (int)Math.Round(radius * Math.Sin(angle));

            var candidate = new Rectangle(
                center.X + offsetX - rectangleSize.Width / 2,
                center.Y + offsetY - rectangleSize.Height / 2,
                rectangleSize.Width,
                rectangleSize.Height);

            var candidateWithGap = candidate;
            candidateWithGap.Inflate(gap, gap);

            if (!rectangles.Any(placed => placed.IntersectsWith(candidateWithGap)))
            {
                rectangles.Add(candidate);
                availableAngles[rectangleSize] = angle + angleStep;
                return candidate;
            }
            
            angle += angleStep;
        }
    }
}
