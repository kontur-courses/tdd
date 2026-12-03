using NUnit.Framework;
using NUnit.Framework.Interfaces;
using System;
using System.IO;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualizationTest.Infrastructure
{
    public abstract class LayoutTestBase
    {
        protected CircularCloudLayouter Layouter { get; set; } = null!;
        protected string ArtifactsDirectory { get; }

        protected LayoutTestBase()
        {
            ArtifactsDirectory = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "Tests");
            Directory.CreateDirectory(ArtifactsDirectory);
        }

        [TearDown]
        public void SaveVisualizationOnFailure()
        {
            if (TestContext.CurrentContext.Result.Outcome.Status != TestStatus.Failed)
                return;

            if (Layouter is null || Layouter.PlacedRectangles.Count == 0)
                return;

            var testName = Sanitize(TestContext.CurrentContext.Test.Name);
            var path = Path.Combine(ArtifactsDirectory, $"{testName}-failure.png");

            var renderer = new ImageCloudRenderer();
            renderer.Render(
                Layouter.PlacedRectangles,
                new RenderSettings(),
                path);

            TestContext.Progress.WriteLine(
                $"Tag cloud visualization saved to file {path}");
        }

        protected static string Sanitize(string name)
        {
            foreach (var c in Path.GetInvalidFileNameChars())
                name = name.Replace(c, '_');
            return name;
        }
    }
}