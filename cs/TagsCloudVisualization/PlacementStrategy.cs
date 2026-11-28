using System.Drawing;
using TagsCloudVisualization.Abstractions;

namespace TagsCloudVisualization
{
    public sealed class PlacementStrategy : IPlacementStrategy
    {
        private readonly int maxSpiralSteps;

        public PlacementStrategy(int maxSpiralSteps = 100_000)
        {
            if (maxSpiralSteps <= 0) throw new ArgumentOutOfRangeException(nameof(maxSpiralSteps));
            this.maxSpiralSteps = maxSpiralSteps;
        }

        public Rectangle FindPosition(
            Size size,
            List<Rectangle> placed,
            ISpiral spiral)
        {
            foreach(var point in spiral.GetPoints().Take(maxSpiralSteps))
            {
                var current = new Rectangle(
                    point.X - size.Width / 2,
                    point.Y - size.Height / 2,
                    size.Width, size.Height);

                if (!placed.Any(r => r.IntersectsWith(current)))
                    return current;
            }

            throw new ArgumentOutOfRangeException($"За {maxSpiralSteps} не было найдено места для следующего прямоугольника");
        }


    }
}