using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using System;
using System.Collections.Generic;
using TagsCloudVisualization;
using TagsCloudVisualization.Density;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public class CenterwardCompactorTests
    {
        private float step;

        private PointF center;
        private CenterwardCompactor compactor;
        private List<RectangleF> placed;

        [SetUp]
        public void SetUp()
        {
            step = 0.1f;
            center = new PointF(0, 0);
            compactor = new CenterwardCompactor(step);
            placed = new();
        }

        [Test]
        public void Compact_ShouldReturnSameRectangle_WhenAlreadyAtCenter()
        {
            var rectangle = center.FromCenter(new SizeF(10, 10));

            var result = compactor.Compact(rectangle, placed, center);

            result.Should().Be(rectangle);
        }

        [Test]
        public void Compact_ShouldMoveRectangleToCenter_WhenNoObstacles()
        {
            var rectangle = new PointF(100, 0).FromCenter(new SizeF(10, 10));

            var result = compactor.Compact(rectangle, placed, center);

            result.Center().X.Should().BeApproximately(0f, 0.01f);
            result.Center().Y.Should().BeApproximately(0f, 0.01f);
        }

        [Test]
        public void Compact_ShouldNotChangeSize()
        {
            var rectangle = new PointF(50, 30).FromCenter(new SizeF(12, 7));

            var result = compactor.Compact(rectangle, placed, center);

            result.Width.Should().Be(12f);
            result.Height.Should().Be(7f);
        }

        [Test]
        public void Compact_ShouldStopAtObstacle_AndNotIntersect()
        {
            var obstacle = center.FromCenter(new SizeF(20, 20));
            placed.Add(obstacle);
            var candidate = new PointF(100, 0).FromCenter(new SizeF(10, 10));

            var result = compactor.Compact(candidate, placed, center);

            result.Intersects(obstacle).Should().BeFalse();
        }

        [Test]
        public void Compact_ShouldGetCloseToObstacle()
        {
            var obstacle = center.FromCenter(new SizeF(20, 20));
            placed.Add(obstacle);
            var candidate = new PointF(100, 0).FromCenter(new SizeF(10, 10));

            var result = compactor.Compact(candidate, placed, center);

            var distanceToObstacle = result.Left - obstacle.Right;
            distanceToObstacle.Should().BeLessThanOrEqualTo(step + 1e-3f);
        }

        [Test]
        public void Compact_ShouldBeCloserToCenter_ThanOriginal()
        {
            var candidate = new PointF(80, 60).FromCenter(new SizeF(10, 10));
            placed.Add(center.FromCenter(new SizeF(20, 20)));

            var result = compactor.Compact(candidate, placed, center);

            var originalDistance = Distance(candidate.Center(), center);
            var newDistance = Distance(result.Center(), center);
            newDistance.Should().BeLessThan(originalDistance);
        }

        [Test]
        public void Compact_ShouldBeDeterministic()
        {
            var candidate = new PointF(80, 60).FromCenter(new SizeF(10, 10));
            placed.Add(center.FromCenter(new SizeF(20, 20)));

            var first = compactor.Compact(candidate, placed, center);
            var second = compactor.Compact(candidate, placed, center);

            second.Should().Be(first);
        }

        [Test]
        public void Compact_ShouldNotEnterInfiniteLoop_WhenRectangleCannotReachCenter()
        {
            placed.Add(center.FromCenter(new SizeF(50, 50)));
            var candidate = new PointF(200, 0).FromCenter(new SizeF(10, 10));

            var result = compactor.Compact(candidate, placed, center);

            result.Intersects(placed[0]).Should().BeFalse();
        }

        [Test]
        public void Constructor_ShouldThrow_WhenStepIsNotPositive()
        {
            Action zero = () => new CenterwardCompactor(step: 0f);
            Action negative = () => new CenterwardCompactor(step: -1f);

            zero.Should().Throw<ArgumentException>();
            negative.Should().Throw<ArgumentException>();
        }

        private static float Distance(PointF a, PointF b)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            return MathF.Sqrt(dx * dx + dy * dy);
        }
    }
}