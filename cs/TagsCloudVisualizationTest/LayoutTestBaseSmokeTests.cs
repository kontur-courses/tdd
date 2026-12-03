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
    [Explicit]
    public class LayoutTestBaseSmokeTests : LayoutTestBase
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
        public void IntentionalFailure_ShouldTriggerVisualization()
        {
            Layouter.PutNextRectangle(new SizeF(100, 40));

            true.Should().BeFalse();
        }
    }
}