using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using TagsCloudVisualization;
using TagsCloudVisualization.Density;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Spiral;
using TagsCloudVisualizationTest.Infrastructure;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public class CircularCloudLayouterFailureVisualizationTests : LayoutTestBase
    {
        [SetUp]
        public void SetUp()
        {
            var center = new PointF(0, 0);
            Layouter = new CircularCloudLayouter(
                center,
                new ArchimedeanSpiral(center, step: 1f, angleStep: 0.1f),
                new CenterwardCompactor(step: 0.1f));
        }

        [Test]
        public void FirstRectangle_ShouldBeAtCenter()
        {
            var first = Layouter.PutNextRectangle(new SizeF(100, 40));

            first.Center().X.Should().BeApproximately(0f, 1f);
            first.Center().Y.Should().BeApproximately(0f, 1f);
        }

        [Test]
        public void ManyRectangles_ShouldNotIntersect()
        {
            var random = new System.Random(42);
            for (var i = 0; i < 50; i++)
                Layouter.PutNextRectangle(new SizeF(random.Next(20, 80), random.Next(10, 40)));

            var placed = Layouter.PlacedRectangles;
            for (var i = 0; i < placed.Count; i++)
                for (var j = i + 1; j < placed.Count; j++)
                    placed[i].Intersects(placed[j]).Should().BeFalse();
        }
    }
}