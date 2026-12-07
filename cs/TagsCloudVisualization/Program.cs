using System;
using System.Drawing;
using System.IO;
using System.Runtime.CompilerServices;
using TagsCloudVisualization;

namespace TagsCloudVisualization;

public class Program
{
    public static void Main()
    {
        var dir = Path.Combine(ProjectPaths.ProjectDirectory(), "Images");
        Directory.CreateDirectory(dir);
        Console.WriteLine($"Saving to: {dir}");

        var random = new Random();
        var layouter = new CircularCloudLayouter(new Point(200, 200), indent: 1);
        for (var i = 0; i < 300; i++)
            layouter.PutNextRectangle(new Size(random.Next(1, 20), random.Next(1, 20)));

        TagCloudRender.Save(layouter, Path.Combine(dir, "cloud.png"), 400, 400);
    }
}

public static class ProjectPaths
{
    public static string ProjectDirectory([CallerFilePath] string sourceFile = "")
        => Path.GetDirectoryName(sourceFile)!;
}