using System.Drawing;
using SkiaSharp;

namespace TagsCloudVisualization.Visualization
{
	public class BitmapCloudRenderer : ICloudRenderer
	{
		public SKBitmap Render(IReadOnlyList<Rectangle> rectangles, Size canvasSize, Color color)
		{
			// Самый простой вариант решения не влезания прямоугольников на холст - 
			// это выкидывать ошибку в такой ситуации.
			// В качестве альтернативы можно масштабировать холст.
			var outOfBounds = rectangles.Any(r => r.Left < 0 || r.Top < 0 || 
				r.Right > canvasSize.Width || r.Bottom > canvasSize.Height);

			if (outOfBounds)
			{
				throw new ArgumentException("Some rectangles are outside the canvas bounds. " +
					"Please increase canvas size.");
			}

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
