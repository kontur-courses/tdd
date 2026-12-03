using System;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using TagsCloudVisualization;
using TagsCloudVisualization.Spiral;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public class ArchimedeanSpiralTests
    {
        private PointF center;
        private float step;
        private float angleStep;

        [SetUp]
        public void SetUp()
        {
            center = new PointF(0, 0);
            step = 5f;
            angleStep = 0.1f;
        }

        [Test]
        public void Constructor_ShouldThrow_WhenStepIsNotPositive()
        {
            Action zero = () => new ArchimedeanSpiral(center, step: 0f, angleStep: 0.1f);
            Action negative = () => new ArchimedeanSpiral(center, step: -1f, angleStep: 0.1f);

            zero.Should().Throw<ArgumentException>();
            negative.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Constructor_ShouldThrow_WhenAngleStepIsNotPositive()
        {
            Action zero = () => new ArchimedeanSpiral(center, step: 5f, angleStep: 0f);
            Action negative = () => new ArchimedeanSpiral(center, step: 5f, angleStep: -0.1f);

            zero.Should().Throw<ArgumentException>();
            negative.Should().Throw<ArgumentException>();
        }

        [Test]
        public void FirstPoint_ShouldBeCloseToCenter()
        {
            var pointGenerator = new ArchimedeanSpiral(center, step, angleStep);

            var first = pointGenerator.GetNextPoint();

            Distance(first, center).Should().BeLessThanOrEqualTo(step);
        }

        [Test]
        public void GetNextPoint_ShouldReturnPointsWithIncreasingDistanceFromCenter()
        {
            var pointGenerator = new ArchimedeanSpiral(center, step, angleStep);

            var previousDistance = 0f;
            for (var i = 0; i < 100; i++)
            {
                var point = pointGenerator.GetNextPoint();
                var currentDistance = Distance(point, center);

                currentDistance.Should().BeGreaterThan(previousDistance);

                previousDistance = currentDistance;
            }
        }

        [Test]
        public void GetNextPoint_ShouldBeDeterministic()
        {
            var firstSpiral = new ArchimedeanSpiral(center, step, angleStep);
            var secondSpiral = new ArchimedeanSpiral(center, step, angleStep);

            for (var i = 0; i < 100; i++)
            {
                var first = firstSpiral.GetNextPoint();
                var second = secondSpiral.GetNextPoint();

                first.Should().Be(second);
            }
        }

        [Test]
        public void GetNextPoint_ShouldCoverAllDirections()
        {
            var pointGenerator = new ArchimedeanSpiral(center, step, angleStep);
            const int pointsToCheck = 1000;

            var left = false;
            var right = false;
            var top = false;
            var bottom = false;

            for (var i = 0; i < pointsToCheck; i++)
            {
                var point = pointGenerator.GetNextPoint();
                if (point.X < center.X) left = true;
                if (point.X > center.X) right = true;
                if (point.Y < center.Y) top = true;
                if (point.Y > center.Y) bottom = true;
            }

            new[] { left, right, top, bottom }.Should().OnlyContain(x => x);
        }

        [Test]
        public void GetNextPoint_ShouldFollowArchimedeanFormula()
        {
            var pointGenerator = new ArchimedeanSpiral(center, step, angleStep);

            for (var i = 1; i <= 50; i++)
            {
                var point = pointGenerator.GetNextPoint();

                var expectedAngle = i * angleStep;
                var expectedRadius = step * expectedAngle / (2 * MathF.PI);

                var expectedX = center.X + expectedRadius * MathF.Cos(expectedAngle);
                var expectedY = center.Y + expectedRadius * MathF.Sin(expectedAngle);

                point.X.Should().BeApproximately(expectedX, 1e-3f);
                point.Y.Should().BeApproximately(expectedY, 1e-3f);
            }
        }

        [Test]
        public void GetNextPoint_ShouldRespectCenterOffset()
        {
            var offsetCenter = new PointF(100, 50);
            var pointGenerator = new ArchimedeanSpiral(offsetCenter, step, angleStep);

            for (var i = 1; i <= 100; i++)
            {
                var point = pointGenerator.GetNextPoint();

                var expectedRadius = step * (i * angleStep) / (2 * MathF.PI);
                var actualRadius = Distance(point, offsetCenter);

                actualRadius.Should().BeApproximately(expectedRadius, 1e-3f);
            }
        }

        private static float Distance(PointF a, PointF b)
        {
            var dx = a.X - b.X;
            var dy = a.Y - b.Y;
            return MathF.Sqrt(dx * dx + dy * dy);
        }
    }
}