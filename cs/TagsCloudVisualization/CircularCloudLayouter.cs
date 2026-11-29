using System.Drawing;
using TagsCloudVisualization.Abstractions;

namespace TagsCloudVisualization
{
    public class CircularCloudLayouter
    {
        private readonly Point center;
        private readonly ISpiral spiral;
        private readonly IPlacementStrategy placement;
        private readonly ICentripetalCompactor compactor;
        private readonly List<Rectangle> placed = new();

        public CircularCloudLayouter(Point center)
            : this(center, new ArchimedeanSpiral(center),
                  new PlacementStrategy(), new CentripetalCompactor())
        {
        }

        public CircularCloudLayouter(
            Point center,
            ISpiral spiral,
            IPlacementStrategy placement,
            ICentripetalCompactor compactor)
        {
            this.center = center;
            this.spiral = spiral;
            this.placement = placement;
            this.compactor = compactor;
        }

        public Rectangle PutNextRectangle(Size rectangleSize)
        {
            if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
                throw new ArgumentException("Rectangle size must be positive.", nameof(rectangleSize));

            var position = placement.FindPosition(rectangleSize, placed, spiral);
            var compacted = compactor.Compact(position, placed, center);

            placed.Add(compacted);
            return compacted;
        }
    }
}