using System.Drawing;

namespace TagsCloudVisualization;

public class Program
{
    private static void Main()
    {
        Directory.CreateDirectory("images");

        var squaresLayouter = new CircularCloudLayouter(Point.Empty);
        var squares = new List<Rectangle>();

        for (var i = 0; i < 25; i++)
            squares.Add(squaresLayouter.PutNextRectangle(new Size(20, 20)));

        CloudRenderer.RenderPng(squares, "images/cloud-squares.png");

        var mixedLayouter = new CircularCloudLayouter(Point.Empty);
        var mixed = new List<Rectangle>();
        Size[] sizes = [new(60, 20), new(35, 15), new(25, 25), new(50, 12)];

        for (var i = 0; i < 32; i++)
            mixed.Add(mixedLayouter.PutNextRectangle(sizes[i % sizes.Length]));

        CloudRenderer.RenderPng(mixed, "images/cloud-mixed.png");
    }
}