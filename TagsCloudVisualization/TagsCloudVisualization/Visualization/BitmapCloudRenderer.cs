using System.Drawing;
using SkiaSharp;

namespace TagsCloudVisualization.Visualization
{
	public class BitmapCloudRenderer : ICloudRenderer
	{
		public SKBitmap Render(IReadOnlyList<Rectangle> rectangles, Size canvasSize, Color color)
		{
			var bitmap = new SKBitmap(canvasSize.Width, canvasSize.Height);
			using var canvas = new SKCanvas(bitmap);
			canvas.Clear(SKColors.White);
			using var paint = new SKPaint();
			paint.Color = new SKColor(color.R, color.G, color.B, color.A);
			paint.Style = SKPaintStyle.Stroke;
			paint.StrokeWidth = 2;

			foreach (var rectangle in rectangles)
			{
				canvas.DrawRect(rectangle.X, rectangle.Y, rectangle.Width, rectangle.Height, paint);
			}

			return bitmap;
		}
	}
}
