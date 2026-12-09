using SkiaSharp;
using System.Drawing;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Visualization;

var renderer = new BitmapCloudRenderer();
var projectRoot = GetProjectRoot();
var imagesDir = Path.Combine(projectRoot, "Images");
Directory.CreateDirectory(imagesDir);
var filePathSmallCloud = Path.Combine(imagesDir, "cloud-small.png");
var filePathWideCloud = Path.Combine(imagesDir, "cloud-wide.png");
var filePathMixedCloud = Path.Combine(imagesDir, "cloud-mixed.png");

GenerateCloud(filePathSmallCloud, 200, new Size(20, 10), new Size(40, 20));
GenerateCloud(filePathWideCloud, 100, new Size(60, 20), new Size(120, 30));
GenerateCloud(filePathMixedCloud, 150, new Size(10, 10), new Size(100, 40));

void GenerateCloud(string filePath, int count, Size minSize, Size maxSize)
{
	var center = new Point(400, 300);
	var layouter = new CircularCloudLayouter(center);

	for (int i = 0; i < count; i++)
	{
		// Заменил RandomRectangle на блок с Random.Shared
		var width = Random.Shared.Next(minSize.Width, maxSize.Width);
		var height = Random.Shared.Next(minSize.Height, maxSize.Height);
		layouter.PutNextRectangle(new Size(width, height));
	}

	using var bitmap = renderer.Render(layouter.Rectangles, new Size(800, 600), Color.SteelBlue);
	using var image = SKImage.FromBitmap(bitmap);
	using var data = image.Encode(SKEncodedImageFormat.Png, 100);
	using var stream = File.OpenWrite(filePath);
	data.SaveTo(stream);
	Console.WriteLine($"Saved: {filePath}");
}

string GetProjectRoot()
{
	var dir = new DirectoryInfo(AppContext.BaseDirectory);

	while (dir != null && dir.GetFiles("*.csproj").Length == 0)
	{
		dir = dir.Parent;
	}

	return dir?.FullName ?? AppContext.BaseDirectory;
}