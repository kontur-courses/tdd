using System.Drawing;
using TagsCloudVisualization.Models.Interfaces;

namespace TagsCloudVisualization.Models
{
    public class CircularCloudLayouter : ICircularCloudLayouter
    {
        private const int CellSize = 100;
        private const double AngleStep = 0.02;
        private const double RadiusStep = 0.03;
       
        private readonly Point center;

        private readonly RectangleSpatialIndex rectangleIndex = new();
        private readonly List<(Size Size, int NextStep)> searchProgress = new();

        public CircularCloudLayouter(Point center)
        {
            this.center = center;
        }
        public Rectangle PutNextRectangle(Size rectangleSize)
        {
            ValidateRectangleSize(rectangleSize);

            var step = GetStartStep(rectangleSize);
            while (true)
            {
                var candidateStep = step;
                var candidateCenter = GetSpiralPoint(candidateStep);

                step++;

                var candidateRectangle = CreateRectangle(rectangleSize, candidateCenter);

                if (rectangleIndex.IntersectsAny(candidateRectangle))
                    continue;

                candidateRectangle = MoveTowardCenter(candidateRectangle);

                rectangleIndex.AddRectangle(candidateRectangle);

                SaveSearchProgress(rectangleSize, step);

                return candidateRectangle;
            }
        }
        private static void ValidateRectangleSize(Size size)
        {
            if (size.Width <= 0 || size.Height <= 0)
            {
                throw new ArgumentOutOfRangeException
                    ("Rectangle width and height must be positive.");
            }
        }

        private int GetStartStep(Size size)
        {
            var startStep = 0;

            foreach (var progress in searchProgress)
            {
                var previousSizeFits =
                    progress.Size.Width <= size.Width &&
                    progress.Size.Height <= size.Height;

                if (previousSizeFits)
                {
                    startStep = Math.Max(startStep, progress.NextStep);
                }
            }

            return startStep;
        }

        private void SaveSearchProgress(Size size, int nextStep)
        {
            for (var i = searchProgress.Count - 1; i >= 0; i--)
            {
                var progress = searchProgress[i];

                var existingDominatesNew =
                    progress.Size.Width <= size.Width &&
                    progress.Size.Height <= size.Height &&
                    progress.NextStep >= nextStep;

                if (existingDominatesNew)
                    return;

                var newDominatesExisting =
                    size.Width <= progress.Size.Width &&
                    size.Height <= progress.Size.Height &&
                    nextStep >= progress.NextStep;

                if (newDominatesExisting)
                    searchProgress.RemoveAt(i);
            }

            searchProgress.Add((size, nextStep));
        }


        private Rectangle CreateRectangle(Size size, Point rectangleCenter) => new Rectangle(
                rectangleCenter.X - size.Width / 2,
                rectangleCenter.Y - size.Height / 2,
                size.Width,
                size.Height);

        private Point GetSpiralPoint(int step)
        {
            var angle = step * AngleStep;
            var radius = step * RadiusStep;

            var x = center.X + radius * Math.Cos(angle);
            var y = center.Y + radius * Math.Sin(angle);

            return new Point(
                (int)Math.Round(x),
                (int)Math.Round(y));
        }

        private Rectangle MoveTowardCenter(Rectangle rectangle)
        {
            var currentCenter = new Point
                (
                rectangle.Left + rectangle.Width / 2,
                rectangle.Top + rectangle.Height / 2
                );

            while (true)
            {
                var bestCenter = currentCenter;
                var bestDistance = GetDistanceSquared(currentCenter);

                for (var dx = -1; dx <= 1; dx++)
                {
                    for (var dy = -1; dy <= 1; dy++)
                    {
                        if (dx == 0 && dy == 0)
                            continue;

                        var nextCenter = new Point
                            (
                            currentCenter.X + dx,
                            currentCenter.Y + dy
                            );

                        var distance = GetDistanceSquared(nextCenter);
                        if (distance >= bestDistance)
                            continue;

                        var candidate = CreateRectangle(
                            rectangle.Size, nextCenter);

                        if (rectangleIndex.IntersectsAny(candidate))
                            continue;

                        bestCenter = nextCenter;
                        bestDistance = distance;
                    }
                }

                if (bestCenter == currentCenter)
                    break;

                currentCenter = bestCenter;
            }

            return CreateRectangle(rectangle.Size, currentCenter);
        }

        private double GetDistanceSquared(Point point)
        {
            var dx = (double)point.X - center.X;
            var dy = (double)point.Y - center.Y;

            return dx * dx + dy * dy;
        }
    }
}
