using System.Drawing;

namespace TagsCloudVisualization.Geometry
{
	public static class RectangleExtensions
	{
		// Вынес переменные для читаемости
		public static Rectangle CenteredAt(this Size size, Point center)
		{
			var x = center.X - size.Width / 2;
			var y = center.Y - size.Height / 2;

			return new Rectangle(x, y, size.Width, size.Height);
		}

		public static Point Center(this Rectangle rectangle)
		{
			var x = rectangle.Left + rectangle.Width / 2;
			var y = rectangle.Top + rectangle.Height / 2;

			return new Point(x, y);
		}

		public static bool IntersectsWithAny(this Rectangle rectangle, IEnumerable<Rectangle> others)
		{ 
			return others.Any(rectangle.IntersectsWith);
		}
	}
}
