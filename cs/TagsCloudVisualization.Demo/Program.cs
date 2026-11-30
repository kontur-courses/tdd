using System;
using System.Drawing;
using System.IO;
using TagsCloudVisualization;

var outputDirectory = Path.GetFullPath(
    Path.Combine(
        AppContext.BaseDirectory,
        "..", "..", "..", "..",
        "TagsCloudVisualization",
        "images"));

var balancedPattern = new[]
{
    new Size(76, 30),
    new Size(52, 24),
    new Size(94, 34),
    new Size(44, 22),
    new Size(66, 28),
    new Size(58, 20),
    new Size(84, 32),
    new Size(38, 18)
};

var widePattern = new[]
{
    new Size(120, 20),
    new Size(90, 24),
    new Size(145, 26),
    new Size(72, 18),
    new Size(110, 22),
    new Size(55, 20),
    new Size(132, 28)
};

var densePattern = new[]
{
    new Size(20, 18),
    new Size(26, 20),
    new Size(32, 22),
    new Size(18, 16),
    new Size(28, 24),
    new Size(24, 18),
    new Size(34, 22)
};

GenerateLayout(
    "balanced-cloud.svg",
    "Balanced cloud",
    RepeatPattern(balancedPattern, 56));

GenerateLayout(
    "wide-tags.svg",
    "Wide tags",
    RepeatPattern(widePattern, 48));

GenerateLayout(
    "dense-cloud.svg",
    "Dense cloud",
    RepeatPattern(densePattern, 90));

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

Size[] RepeatPattern(Size[] pattern, int count)
{
    var sizes = new Size[count];

    for (var i = 0; i < count; i++)
        sizes[i] = pattern[i % pattern.Length];

    return sizes;
}