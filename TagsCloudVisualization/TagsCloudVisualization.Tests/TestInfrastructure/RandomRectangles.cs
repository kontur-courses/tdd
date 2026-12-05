using System.Drawing;

namespace TagsCloudVisualization.Tests.TestInfrastructure
{
	public static class RandomRectangles
	{
		// Random.Shared быстрее обычного Random, но он не использует фиксированный seed
		// Для тестов мне нужен именно обычный рандом, чтобы можно было воспроизводить упавшие тесты
		private static readonly Random Random = new(42);

		// фабрика случайных размеров с фиксированным seed
		public static Size RandomSize(int minWidth, int minHeight,
			int maxWidth, int maxHeight)
		{
			var width = Random.Next(minWidth, maxWidth);
			var height = Random.Next(minHeight, maxHeight);

			return new Size(width, height);
		}
	}
}