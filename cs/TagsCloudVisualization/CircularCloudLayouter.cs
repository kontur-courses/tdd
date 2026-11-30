using System.Drawing;

namespace TagsCloudVisualization;

public class CircularCloudLayouter
{
    private readonly Point center;
    private readonly List<Rectangle> rectangles;
    private readonly IPointGenerator pointGenerator;
    
    public CircularCloudLayouter(Point center) : this(center, new ArchimedeanSpiralPointGenerator()) { }

    public CircularCloudLayouter(Point center, IPointGenerator pointGenerator)
    {
        this.center = center;
        this.pointGenerator = pointGenerator;
        rectangles = new();
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        foreach (var point in pointGenerator.Generate(center))
        {
            var newRectangle = new Rectangle(
                point.X - rectangleSize.Width / 2, 
                point.Y - rectangleSize.Height / 2, 
                rectangleSize.Width,
                rectangleSize.Height);
            
            if (rectangles.Any(r => r.IntersectsWith(newRectangle)))
                continue;
            
            rectangles.Add(newRectangle);
            return newRectangle;
        }
        return new Rectangle();
    }
}
