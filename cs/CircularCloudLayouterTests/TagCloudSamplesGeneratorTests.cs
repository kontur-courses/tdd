using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TagsCloudVisualization.Models;

namespace CircularCloudLayouterTests
{
    public class TagCloudRendererTests
    {
        [Test]
        //[Explicit]
        public void GenerateReadmeImages()
        {
            var solutionDirectory = FindSolutionDirectory();

            var imagesDirectory = Path.Combine(
                solutionDirectory,
                "TagsCloudVisualization",
                "Images");

            Directory.CreateDirectory(imagesDirectory);

            SaveLayout(
                Enumerable.Repeat(new Size(45, 30), 30),
                Point.Empty,
                Path.Combine(imagesDirectory, "uniform-tags.png"));

            var mixedSizes = new[]
            {
                new Size(60, 30),
                new Size(40, 40),
                new Size(80, 25),
                new Size(30, 60),
                new Size(70, 40),
                new Size(50, 50),
                new Size(90, 30)
            };

            SaveLayout(
                Enumerable.Range(0, 35)
                    .Select(i => mixedSizes[i % mixedSizes.Length]),
                Point.Empty,
                Path.Combine(imagesDirectory, "mixed-tags.png"));

            var elongatedSizes = new[]
            {
                new Size(100, 20),
                new Size(20, 100),
                new Size(120, 15),
                new Size(15, 120),
                new Size(80, 25),
                new Size(25, 80)
            };

            SaveLayout(
                Enumerable.Range(0, 30)
                    .Select(i => elongatedSizes[i % elongatedSizes.Length]),
                Point.Empty,
                Path.Combine(imagesDirectory, "elongated-tags.png"));
        }

        private static void SaveLayout(IEnumerable<Size> sizes, Point center, string filePath)
        {
            var layouter = new CircularCloudLayouter(center);
            var rectangles = new List<Rectangle>();

            foreach (var size in sizes)
                rectangles.Add(layouter.PutNextRectangle(size));

            TagCloudRenderer.Save(rectangles, center, filePath);
        }

        private static string FindSolutionDirectory()
        {
            var directory = new DirectoryInfo(
                TestContext.CurrentContext.TestDirectory);

            while (directory != null)
            {
                if (directory.GetFiles("*.sln").Any())
                    return directory.FullName;

                directory = directory.Parent;
            }

            throw new Exception();
        }
    }
}

