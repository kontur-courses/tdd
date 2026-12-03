using System;
using System.Linq;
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
    public class CircularCloudLayouterIntegrationTests : LayoutTestBase
    {
        private PointF center;

        [SetUp]
        public void SetUp()
        {
            center = new PointF(0, 0);
            Layouter = CreateLayouter(center);
        }

        private static CircularCloudLayouter CreateLayouter(PointF center)
        {
            return new CircularCloudLayouter(
                center,
                new ArchimedeanSpiral(center, step: 1f, angleStep: 0.1f),
                new CenterwardCompactor(step: 0.1f));
        }

        [Test]
        public void PutNextRectangle_ShouldReturnRectangleOfRequestedSize()
        {
            var size = new SizeF(100, 40);

            var result = Layouter.PutNextRectangle(size);

            result.Width.Should().Be(size.Width);
            result.Height.Should().Be(size.Height);
        }

        [Test]
        public void PutNextRectangle_ShouldPlaceFirstRectangleAtCenter()
        {
            var size = new SizeF(100, 40);

            var result = Layouter.PutNextRectangle(size);

            result.Center().X.Should().BeApproximately(center.X, 1f);
            result.Center().Y.Should().BeApproximately(center.Y, 1f);
        }

        [Test]
        public void PlacedRectangles_ShouldNotIntersect_WhenManyRectanglesPlaced()
        {
            var random = new Random(42);

            for (var i = 0; i < 100; i++)
            {
                var size = new SizeF(
                    random.Next(20, 100),
                    random.Next(10, 50));
                Layouter.PutNextRectangle(size);
            }

            var placed = Layouter.PlacedRectangles;
            for (var i = 0; i < placed.Count; i++)
            {
                for (var j = i + 1; j < placed.Count; j++)
                {
                    placed[i].Intersects(placed[j]).Should().BeFalse();
                }
            }
        }

        [Test]
        public void PutNextRectangle_ShouldBeDeterministic()
        {
            var firstLayouter = CreateLayouter(center);
            var secondLayouter = CreateLayouter(center);
            var random = new Random(42);
            var sizes = Enumerable.Range(0, 50)
                .Select(_ => new SizeF(random.Next(20, 100), random.Next(10, 50)))
                .ToList();

            foreach (var size in sizes)
                firstLayouter.PutNextRectangle(size);

            foreach (var size in sizes)
                secondLayouter.PutNextRectangle(size);

            firstLayouter.PlacedRectangles
                .Should().Equal(secondLayouter.PlacedRectangles);
        }

        [Test]
        public void Cloud_ShouldBeRoughlyCircular()
        {
            var random = new Random(42);
            const int count = 100;

            for (var i = 0; i < count; i++)
            {
                var size = new SizeF(
                    random.Next(20, 100),
                    random.Next(10, 50));
                Layouter.PutNextRectangle(size);
            }

            var distances = Layouter.PlacedRectangles
                .Select(r => Distance(r.Center(), center))
                .ToList();

            var maxDistance = distances.Max();
            var averageDistance = distances.Average();

            maxDistance.Should().BeLessThanOrEqualTo(averageDistance * 3);
        }

        [Test]
        public void Cloud_ShouldBeDense()
        {
            var random = new Random(42);
            const int count = 100;

            for (var i = 0; i < count; i++)
            {
                var size = new SizeF(
                    random.Next(20, 100),
                    random.Next(10, 50));
                Layouter.PutNextRectangle(size);
            }

            var rectangles = Layouter.PlacedRectangles;
            var totalArea = rectangles.Sum(r => (double)r.Width * r.Height);

            var minX = rectangles.Min(r => r.Left);
            var minY = rectangles.Min(r => r.Top);
            var maxX = rectangles.Max(r => r.Right);
            var maxY = rectangles.Max(r => r.Bottom);

            var boundingArea = (maxX - minX) * (maxY - minY);

            (totalArea / boundingArea).Should().BeGreaterThan(0.3);
        }

        private static float Distance(PointF a, PointF b)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            return MathF.Sqrt(dx * dx + dy * dy);
        }
    }
}