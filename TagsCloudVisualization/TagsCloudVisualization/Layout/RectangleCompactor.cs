using System.Drawing;
using TagsCloudVisualization.Geometry;

namespace TagsCloudVisualization.Layout
{
	public class RectangleCompactor : IRectangleCompactor
	{
		private const int MaxIterations = 10000;
		public Rectangle GetCompactedRectangle(Rectangle candidate, IReadOnlyList<Rectangle> placed, Point center)
		{
			var result = candidate;
			// Адаптивный шаг: берем минимум из ширины и высоты, делим на 10
			// или берем 1, если прямоугольник слишком маленький
			int step = Math.Max(1, Math.Min(candidate.Width, candidate.Height) / 10);

			for (var i = 0; i < MaxIterations; i++)
			{
				var rectCenter = result.Center();
				var dx = Math.Sign(center.X - rectCenter.X);
				var dy = Math.Sign(center.Y - rectCenter.Y);

				if (dx == 0 && dy == 0)
				{
					break;
				}

				if (dx != 0 && dy != 0 && TryMove(ref result, placed, dx * step, dy * step))
				{
					continue;
				}
				if (dx != 0 && TryMove(ref result, placed, dx * step, 0))
				{
					continue;
				}
				if (dy != 0 && TryMove(ref result, placed, 0, dy * step))
				{
					continue;
				}
				break;
			}
			return result;
		}

		private bool TryMove(ref Rectangle rect, IReadOnlyList<Rectangle> placed, int dx, int dy)
		{
			var moved = rect;
			moved.Offset(dx, dy);

			if (!moved.IntersectsWithAny(placed))
			{
				rect = moved;
				return true;
			}
			return false;
		}
	}
}
