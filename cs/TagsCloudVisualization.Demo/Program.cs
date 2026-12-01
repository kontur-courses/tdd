using System.Drawing;
using TagsCloudVisualization;

var outputDirectory = Path.GetFullPath(
    Path.Combine(
        Environment.CurrentDirectory,
        "cs",
        "TagsCloudVisualization",
        "images"));

var random = new Random(24);

GenerateLayout(
    "balanced-cloud.svg",
    "Balanced cloud",
    GenerateSizes(random, 56, 40, 100, 20, 40));

GenerateLayout(
    "wide-tags.svg",
    "Wide tags",
    GenerateSizes(random, 48, 70, 145, 16, 28));

GenerateLayout(
    "dense-cloud.svg",
    "Dense cloud",
    GenerateSizes(random, 90, 18, 34, 16, 26));

Console.WriteLine("All visualizations generated");

void GenerateLayout(string fileName, string title, Size[] sizes)
{
    var layouter = new CircularCloudLayouter(new Point(0, 0));
    var rectangles = new Rectangle[sizes.Length];

    for (var i = 0; i < sizes.Length; i++)
        rectangles[i] = layouter.PutNextRectangle(sizes[i]);

    var path = Path.Combine(outputDirectory, fileName);

    TagCloudSvgRenderer.Save(rectangles, path, title);

    Console.WriteLine($"Saved {path}");
}

Size[] GenerateSizes(Random random, int count, int minWidth, int maxWidth, int minHeight, int maxHeight)
{
    var sizes = new Size[count];

    for (var i = 0; i < count; i++)
    {
        sizes[i] = new Size(
            random.Next(minWidth, maxWidth + 1),
            random.Next(minHeight, maxHeight + 1));
    }

    return sizes;
}
