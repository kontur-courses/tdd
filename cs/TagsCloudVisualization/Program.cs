using System.Drawing;
using SkiaSharp;
using TagsCloudVisualization.Interfaces;
using TagsCloudVisualization.Visualizer;

namespace TagsCloudVisualization;

public class Program
{
    public static void Main()
    {
        const string pathSquares = "Images/squares.png";
        MakeCloudPicture(pathSquares, 60, () => new Size(40, 40));

        const string pathMixed = "Images/mixed.png";
        MakeCloudPicture(pathMixed, 60, () => new Size(Random.Shared.Next(10, 40), Random.Shared.Next(10, 40)));
    }

    private static void MakeCloudPicture(string path, int count, Func<Size> generateSize)
    {
        var layouter = new CircularCloudLayouter(new Point(0, 0), 40);
        var rectangles = new List<MarkedRectangle>();

        for (var i = 0; i < count; i++)
        {
            var rectangle = layouter.PutNextRectangle(generateSize());
            rectangles.Add(new MarkedRectangle(rectangle, SKColors.DarkSlateGray));
        }

        SkiaRectangleVisualizer.SaveRectangles(path, rectangles, SKColors.Aquamarine);
    }
}