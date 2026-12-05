using System.Drawing;

namespace TagsCloudVisualization.Tests.TestInfrastructure
{
	public static class RandomRectangles
	{
		private static readonly Random _random = new(42);
		// фабрика случайных размеров с фиксированным seed
		public static Size RandomSize(int minWidth, int minHeight,
			int maxWidth, int maxHeight)
		{
			var width = _random.Next(minWidth, maxWidth);
			var height = _random.Next(minHeight, maxHeight);

			return new Size(width, height);
		}
	}
}