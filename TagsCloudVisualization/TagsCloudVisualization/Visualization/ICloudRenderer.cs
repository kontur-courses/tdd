using System.Drawing;
using SkiaSharp;

namespace TagsCloudVisualization.Visualization
{
	public interface ICloudRenderer
	{
		SKBitmap Render(IReadOnlyList<Rectangle> rectangles, Size canvasSize, Color color);
	}
}
