using System.Drawing;

namespace TagsCloudVisualization.Layout
{
	public class ArchimedeanSpiral : ISpiral
	{
		private readonly Point center;
		private readonly double radiusPerTurn;
		private readonly double angleStep;
		private double angle;
		private bool isFirstCall = true;
		public ArchimedeanSpiral(Point center, double radiusPerTurn = 10, double angleStep = 0.2) 
		{
			if (radiusPerTurn <= 0)
			{
				throw new ArgumentOutOfRangeException(nameof(radiusPerTurn));
			}
			if (angleStep <= 0)
			{
				throw new ArgumentOutOfRangeException(nameof(angleStep));
			}

			this.center = center;
			this.radiusPerTurn = radiusPerTurn;
			this.angleStep = angleStep;
		}

		public Point GetNextPoint()
		{
			if (isFirstCall)
			{
				isFirstCall = false;
				return center;
			}

			angle += angleStep;
			var radius = radiusPerTurn / (2 * Math.PI) * angle;
			var x = center.X + (int)Math.Round(radius * Math.Cos(angle));
			var y = center.Y + (int)Math.Round(radius * Math.Sin(angle));
			return new Point(x, y);
		}
	}
}
