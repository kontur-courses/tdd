using System.Drawing;

namespace TagsCloudVisualization;

public class Program
{
    public static void Main(string[] args)
    {
        var random = new Random();
        var layouter = new CircularCloudLayouter(new Point(200, 200), indent: 1);
        for (var i = 0; i < 300; i++)
        {
            layouter.PutNextRectangle(new Size(random.Next(1, 20), random.Next(1, 20)));
        }
        TagCloudSaver.Save(layouter, "output.png", 400, 400);
    }
}