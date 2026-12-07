using System.Drawing;
using TagsCloudVisualization.Geometry;

namespace TagsCloudVisualization.Layout
{
	public class CircularCloudLayouter
	{
		private readonly Point center;
		private readonly IPointGenerator pointGenerator;
		private readonly IRectangleCompactor compactor;
		private readonly List<Rectangle> rectangles = new();
		public IReadOnlyList<Rectangle> Rectangles {  get { return rectangles; } }

		public CircularCloudLayouter(Point center)
		{
			this.center = center;
			pointGenerator = new ArchimedeanSpiral(center);
			compactor = new RectangleCompactor();
		}

		public CircularCloudLayouter(Point center, IPointGenerator spiral, IRectangleCompactor compactor)
		{
			this.center = center;
			this.pointGenerator = spiral;
			this.compactor = compactor;
		}

		public Rectangle PutNextRectangle(Size rectangleSize)
		{
			if (rectangleSize.Width <= 0 || rectangleSize.Height <= 0)
			{
				throw new ArgumentException("Rectangle size must be pozitive.", nameof(rectangleSize));
			}

			while (true)
			{// Спираль бесконечна. Ограничение было защитой от бесконечного цикла
			 // Но эту защиту можно делать и в другом месте
				var point = pointGenerator.GetNextPoint();
				var candidate = rectangleSize.CenteredAt(point);

				if (candidate.IntersectsWithAny(rectangles))
				{
					continue;
				}

				var compacted = compactor.GetCompactedRectangle(candidate, rectangles, center);
				rectangles.Add(compacted);
				return compacted;
			}
		}
	}
}