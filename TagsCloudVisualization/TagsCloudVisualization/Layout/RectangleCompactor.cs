using System.Drawing;
using TagsCloudVisualization.Geometry;

namespace TagsCloudVisualization.Layout
{
	public class RectangleCompactor : IRectangleCompactor
	{
		private const int Step = 1;
		private const int MaxIterations = 10000;

		public Rectangle Compact(Rectangle candidate, IReadOnlyList<Rectangle> placed, Point center)
		{
			var result = candidate;

			for (var i = 0; i < MaxIterations; i++)
			{
				var rectCenter = result.Center();
				var dx = Math.Sign(center.X - rectCenter.X);
				var dy = Math.Sign(center.Y - rectCenter.Y);

				if (dx == 0 && dy == 0)
				{
					break;
				}

				var moved = false;

				// Диагональ к центру, самы быстрый вариант
				if (dx != 0 && dy != 0)
				{
					var diagonal = result;
					diagonal.Offset(dx * Step, dy * Step);

					if (!diagonal.IntersectsWithAny(placed))
					{
						result = diagonal;
						moved = true;
					}
				}

				// Диагональ неполучается, пробуем по Х
				if (!moved && dx != 0)
				{
					var horizontal = result;
					horizontal.Offset(dx * Step, 0);

					if (!horizontal.IntersectsWithAny(placed))
					{
						result = horizontal;
						moved = true;
					}
				}

				// Х не получилось, пробуем У
				if (!moved && dy != 0)
				{
					var vertical = result;
					vertical.Offset(0, dy * Step);

					if (!vertical.IntersectsWithAny(placed))
					{
						result = vertical;
						moved = true;
					}
				}

				if (!moved)
				{
					break;
				}
			}

			return result;
		}
	}
}
