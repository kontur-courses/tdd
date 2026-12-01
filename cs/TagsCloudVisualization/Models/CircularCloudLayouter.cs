using System.Drawing;
using TagsCloudVisualization.Models.Interfaces;

namespace TagsCloudVisualization.Models
{
    public class CircularCloudLayouter : ICircularCloudLayouter
    {
        private readonly Point center;
        private readonly List<Rectangle> rectangles = new();
        private int currentStep = 0;
        private const double angleStep = 0.05;
        private const double radiusStep = 0.1;

        public CircularCloudLayouter(Point center)
        {
            this.center = center;
        }
        public Rectangle PutNextRectangle(Size rectangleSize)
        {
            if (rectangleSize.Width <= 0 || 
                rectangleSize.Height <= 0)
                throw new ArgumentOutOfRangeException();    

            while(true)
            {
                var candidateCenter = GetSpiralPoint(currentStep);
                currentStep++;

                var candidateRectangle = CreateRectangle(rectangleSize, candidateCenter);

                if (IntersectAny(candidateRectangle))
                    continue;

                rectangles.Add(candidateRectangle);
                return candidateRectangle;
            }
        }

        private Rectangle CreateRectangle(Size size, Point rectangleCenter) =>
            new Rectangle
            (
                rectangleCenter.X - size.Width / 2,
                rectangleCenter.Y - size.Height / 2,
                size.Width,
                size.Height
            );

        private bool IntersectAny(Rectangle rectangle)
        {
            foreach (var placedRectangle in rectangles)
            {
                if (rectangle.IntersectsWith(placedRectangle))
                    return true;    
            }

            return false;
        }

        private Point GetSpiralPoint(int step)
        {
            var angle = step * angleStep;
            var radius = step * radiusStep;

            var x = center.X + radius * Math.Cos(angle);
            var y = center.Y + radius * Math.Sin(angle);

            return new Point
                (
                    (int)Math.Round(x),
                    (int)Math.Round(y)
                );
        }
    }
}
