using System.Drawing;

namespace TagsCloudVisualization.Layout
{
	public class ArchimedeanSpiral : IPointGenerator
	{
		private readonly Point center;
		private readonly double radiusPerTurn;
		private readonly double angleStep;
		private double angle = 0;
		private bool isFirstCall = true;
		public ArchimedeanSpiral(Point center, double radiusPerTurn = 30, double angleStep = 0.5) 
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
			var radius = radiusPerTurn / (2 * Math.PI) * angle;
			var x = center.X + (int)Math.Round(radius * Math.Cos(angle));
			var y = center.Y + (int)Math.Round(radius * Math.Sin(angle));
			
			angle += angleStep;

			return new Point(x, y);
		}
	}
}
