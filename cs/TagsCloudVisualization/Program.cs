using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization;
internal static class Program
{
    public static void Main()
    {
        var path = Path.Combine("..", "..", "..");
        CircularCloudVisualizer visualizer = new(Color.Blue, Color.LightBlue);
        Point center = new(250,250);
        Size imgSize = new(500, 500);
        string fileName;
        CircularCloudLayouter layouter;
        List<Rectangle> rectangles;

        layouter = new(center);
        rectangles = [
            layouter.PutNextRectangle(new(60, 15)),
            layouter.PutNextRectangle(new(25, 25)),
            layouter.PutNextRectangle(new(85, 20)),
            layouter.PutNextRectangle(new(125, 45)),
            layouter.PutNextRectangle(new(15, 60)),
            ];
        fileName = "img1";
        visualizer.Save(rectangles, Path.Combine(path, fileName), ImageFormat.Png, imgSize, center);

        layouter = new(center);
        rectangles = [
            layouter.PutNextRectangle(new(60, 60)),
            layouter.PutNextRectangle(new(25, 25)),
            layouter.PutNextRectangle(new(87, 82)),
            layouter.PutNextRectangle(new(100, 200)),
            layouter.PutNextRectangle(new(200, 100)),
            ];
        fileName = "img2";
        visualizer.Save(rectangles, Path.Combine(path, fileName), ImageFormat.Png, imgSize, center);

        layouter = new(center, 3);
        rectangles = [
            layouter.PutNextRectangle(new(60, 60)),
            layouter.PutNextRectangle(new(25, 25)),
            layouter.PutNextRectangle(new(87, 82)),
            layouter.PutNextRectangle(new(100, 200)),
            layouter.PutNextRectangle(new(200, 100)),
            ];
        fileName = "img3";
        visualizer.Save(rectangles, Path.Combine(path, fileName), ImageFormat.Png, imgSize, center);

        rectangles.Clear();
        layouter = new(new(400,400));
        for (var i = 0; i < 110; i++) rectangles.Add(layouter.PutNextRectangle(new(20, 20)));
        fileName = "img4";
        visualizer.Save(rectangles, Path.Combine(path, fileName), ImageFormat.Png, new(800,800), new(400,400));
    }
}
