using System.Drawing;
using TagsCloudVisualization.Geometry;

namespace TagsCloudVisualization.Layout
{
	public class CircularCloudLayouter
	{
		private const int MaxPlacementAttempts = 100000;
		private readonly Point center;
		private readonly ISpiral spiral;
		private readonly IRectangleCompactor compactor;
		private readonly List<Rectangle> rectangles = new();
		public IReadOnlyList<Rectangle> Rectangles {  get { return rectangles; } }

		public CircularCloudLayouter(Point center, ISpiral? spiral = null, IRectangleCompactor? compactor = null)
		{
			this.center = center;
			this.spiral = spiral ?? new ArchimedeanSpiral(center);
			this.compactor = compactor ?? new RectangleCompactor();
		}

		public Rectangle PutNextRectangle(Size rectangleSize)
		{
			if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
			{
				throw new ArgumentException("Rectangle size must be pozitive.", nameof(rectangleSize));
			}

			for (var i = 0; i < MaxPlacementAttempts; i++)
			{
				var point = spiral.GetNextPoint();
				var candidate = rectangleSize.CenteredAt(point);

				if (candidate.IntersectsWithAny(rectangles))
				{
					continue;
				}

				var compacted = compactor.Compact(candidate, rectangles, center);
				rectangles.Add(compacted);
				return compacted;
			}

			throw new InvalidOperationException(
				$"Failed to place rectangle of size {rectangleSize} after {MaxPlacementAttempts} attempts.");	
		}
	}
}