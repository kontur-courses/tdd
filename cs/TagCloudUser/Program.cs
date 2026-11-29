using System.Drawing;
using System.Drawing.Imaging;
using TagsCloudVisualization;
namespace TagsCloudUse;

public class Program
{
    static void Main(string[] args)
    {
        var layouter = new CircularCloudLayouter(new Point(0, 0));
        var visualisator = new Visualisator();
        Console.Write("AAA");
        var exeDirectory = AppContext.BaseDirectory;
        string uploadsPath = Path.GetFullPath(Path.Combine(exeDirectory, "..", "..", "..", "uploads"));


        if (!Directory.Exists(uploadsPath))
        {
            Directory.CreateDirectory(uploadsPath);
        }

        // Start first - 200 одинаковых
        var firstSize = new Size(10, 15);
        var list = new List<Rectangle>();
        for (var i = 0; i < 200; i++)
        {
            list.Add(layouter.PutNextRectangle(firstSize));
        }

        var firstImage = visualisator.Render(list);
        var fullPath = Path.Combine(uploadsPath, "100_identical_rectangles.png");
        firstImage.Save(fullPath, ImageFormat.Png);
        firstImage.Dispose();

        // Start second - 40 случайных
        var random = new Random();
        list.Clear();
        layouter = new CircularCloudLayouter(new Point(0, 0));
        for (var i = 0; i < 40; i++)
        {
            var size = new Size(random.Next(1, 100), random.Next(1, 100));
            list.Add(layouter.PutNextRectangle(size));
        }

        var secondImage = visualisator.Render(list);
        fullPath = Path.Combine(uploadsPath, "40_random_rectangles.png");
        secondImage.Save(fullPath, ImageFormat.Png);
        secondImage.Dispose();

        // Start third - Смещенный центр
        var sizes = new List<Size>() {
            new Size(10, 20),
            new Size(30, 50),
            new Size(15, 15)
        };

        list.Clear();
        layouter = new CircularCloudLayouter(new Point(100, 300));
        for (var i = 0; i < 40; i++)
        {
            list.Add(layouter.PutNextRectangle(sizes[i % sizes.Count]));
        }

        var thirdImage = visualisator.Render(list);
        fullPath = Path.Combine(uploadsPath, "40_WithAnOffsetCenter_Rectangles.png");
        thirdImage.Save(fullPath, ImageFormat.Png);
        thirdImage.Dispose();

        Console.WriteLine($"Изображения сохранены в: {uploadsPath}");
    }
}