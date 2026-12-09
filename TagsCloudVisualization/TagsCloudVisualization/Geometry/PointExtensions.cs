using System.Drawing;

namespace TagsCloudVisualization.Geometry
{
	public static class PointExtensions
	{
		public static double DistanceTo(this Point p, Point other)
		{
			// Вынес переменные отдельно для читаемости
			var dx = p.X - other.X;
			var dy = p.Y - other.Y;

			return Math.Sqrt(dx * dx + dy * dy);
		}
	}
}
