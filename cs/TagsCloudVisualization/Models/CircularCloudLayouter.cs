using System.Drawing;
using TagsCloudVisualization.Models.Interfaces;

namespace TagsCloudVisualization.Models
{
    public class CircularCloudLayouter : ICircularCloudLayouter
    {
        private const int CellSize = 100;
        private const double AngleStep = 0.02;
        private const double RadiusStep = 0.3;
       
        private readonly Point center;
        private readonly List<Rectangle> rectangles = new();
        private readonly Dictionary<(int X, int Y), List<int>> rectangleMap = new();
        private int currentStep;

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

                if (IntersectsAny(candidateRectangle))
                    continue;

                var finalRectangle = MoveTowardCenter(candidateRectangle);

                AddRectangle(finalRectangle);
                return finalRectangle;
            }
        }

        private Rectangle CreateRectangle(Size size, Point rectangleCenter) => new Rectangle(
                rectangleCenter.X - size.Width / 2,
                rectangleCenter.Y - size.Height / 2,
                size.Width,
                size.Height);

        private bool IntersectsAny(Rectangle rectangle)
        {
            var checkedRectangles = new HashSet<int>();

            foreach (var cell in GetCells(rectangle))
            {
                if (!rectangleMap.TryGetValue(cell, out var rectangleIndices))
                    continue;

                foreach (var rectangleIndex in rectangleIndices)
                {
                    if (!checkedRectangles.Add(rectangleIndex))
                        continue;

                    var placedRectangle = rectangles[rectangleIndex];

                    if (rectangle.IntersectsWith(placedRectangle))
                        return true;
                }
            }

            return false;
        }

        private void AddRectangle(Rectangle rectangle)
        {
            var rectangleIndex = rectangles.Count;
            rectangles.Add(rectangle);

            foreach (var cell in GetCells(rectangle))
            {
                if (!rectangleMap.TryGetValue(cell, out var rectangleIndices))
                {
                    rectangleIndices = new List<int>();
                    rectangleMap.Add(cell, rectangleIndices);
                }

                rectangleIndices.Add(rectangleIndex);
            }
        }

        private IEnumerable<(int X, int Y)> GetCells(Rectangle rectangle)
        {
            var leftCell = GetCellIndex(rectangle.Left);
            var rightCell = GetCellIndex(
                (long)rectangle.X + rectangle.Width - 1);

            var topCell = GetCellIndex(rectangle.Top);
            var bottomCell = GetCellIndex(
                (long)rectangle.Y + rectangle.Height - 1);

            for (var x = leftCell; x <= rightCell; x++)
            {
                for (var y = topCell; y <= bottomCell; y++)
                {
                    yield return (x, y);
                }
            }
        }

        private static int GetCellIndex(long coordinate)
        {
            var cellIndex = coordinate / CellSize;

            if (coordinate % CellSize < 0)
                cellIndex--;

            return (int)cellIndex;
        }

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

                        if (IntersectsAny(candidate))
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
