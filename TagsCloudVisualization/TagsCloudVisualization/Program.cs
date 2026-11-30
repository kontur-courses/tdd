using SkiaSharp;
using System.Drawing;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Tests.TestInfrastructure;
using TagsCloudVisualization.Visualization;

var renderer = new BitmapCloudRenderer();
Directory.CreateDirectory("Images");

GenerateCloud("Images/cloud-small.png", 200, new Size(20, 10), new Size(40, 20));
GenerateCloud("Images/cloud-wide.png", 100, new Size(60, 20), new Size(120, 30));
GenerateCloud("Images/cloud-mixed.png", 150, new Size(10, 10), new Size(100, 40));

void GenerateCloud(string filePath, int count, Size minSize, Size maxSize)
{
	var center = new Point(400, 300);
	var layouter = new CircularCloudLayouter(center);

	for (int i = 0; i < count; i++)
	{
		layouter.PutNextRectangle(
			RandomRectangles.RandomSize(minSize.Width, minSize.Height, maxSize.Width, maxSize.Height));
	}

	using var bitmap = renderer.Render(layouter.Rectangles, new Size(800, 600), Color.SteelBlue);
	using var image = SKImage.FromBitmap(bitmap);
	using var data = image.Encode(SKEncodedImageFormat.Png, 100);
	using var stream = File.OpenWrite(filePath);
	data.SaveTo(stream);
	Console.WriteLine($"Saved: {filePath}");
}