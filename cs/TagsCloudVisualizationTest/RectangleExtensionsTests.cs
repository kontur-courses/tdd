using System.Collections.Generic;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using TagsCloudVisualization;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public class RectangleExtensionsTests
    {
        [Test]
        public void Intersects_ShouldReturnFalse_WhenRectanglesTouchByRightSide()
        {
            var left = new RectangleF(0, 0, 10, 10);
            var right = new RectangleF(10, 0, 10, 10);

            left.Intersects(right).Should().BeFalse();
        }

        [Test]
        public void Intersects_ShouldReturnFalse_WhenRectanglesTouchByTopSide()
        {
            var bottom = new RectangleF(0, 0, 10, 10);
            var top = new RectangleF(0, 10, 10, 10);

            bottom.Intersects(top).Should().BeFalse();
        }

        [Test]
        public void Intersects_ShouldReturnFalse_WhenRectanglesTouchByCorner()
        {
            var a = new RectangleF(0, 0, 10, 10);
            var b = new RectangleF(10, 10, 10, 10);

            a.Intersects(b).Should().BeFalse();
        }

        [Test]
        public void Intersects_ShouldReturnTrue_WhenRectanglesOverlap()
        {
            var a = new RectangleF(0, 0, 10, 10);
            var b = new RectangleF(5, 5, 10, 10);

            a.Intersects(b).Should().BeTrue();
        }

        [Test]
        public void Intersects_ShouldReturnTrue_WhenOneRectangleContainsAnother()
        {
            var outer = new RectangleF(0, 0, 100, 100);
            var inner = new RectangleF(10, 10, 5, 5);

            outer.Intersects(inner).Should().BeTrue();
            inner.Intersects(outer).Should().BeTrue();
        }

        [Test]
        public void Intersects_ShouldBeSymmetric()
        {
            var a = new RectangleF(0, 0, 10, 10);
            var b = new RectangleF(5, 5, 10, 10);

            a.Intersects(b).Should().Be(b.Intersects(a));
        }

        [Test]
        public void Intersects_ShouldReturnFalse_WhenRectanglesAreFarApart()
        {
            var a = new RectangleF(0, 0, 10, 10);
            var b = new RectangleF(100, 100, 10, 10);

            a.Intersects(b).Should().BeFalse();
        }

        [Test]
        public void IntersectsAny_ShouldReturnFalse_WhenListIsEmpty()
        {
            var candidate = new RectangleF(0, 0, 10, 10);

            candidate.IntersectsAny(new List<RectangleF>()).Should().BeFalse();
        }

        [Test]
        public void IntersectsAny_ShouldReturnFalse_WhenNoIntersections()
        {
            var candidate = new RectangleF(0, 0, 10, 10);
            var placed = new List<RectangleF>
            {
                new RectangleF(20, 0, 10, 10),
                new RectangleF(40, 0, 10, 10),
            };

            candidate.IntersectsAny(placed).Should().BeFalse();
        }

        [Test]
        public void IntersectsAny_ShouldReturnTrue_WhenFirstIntersects()
        {
            var candidate = new RectangleF(0, 0, 10, 10);
            var placed = new List<RectangleF>
            {
                new RectangleF(5, 5, 10, 10),
                new RectangleF(40, 0, 10, 10),
            };

            candidate.IntersectsAny(placed).Should().BeTrue();
        }

        [Test]
        public void IntersectsAny_ShouldReturnTrue_WhenLastIntersects()
        {
            var candidate = new RectangleF(0, 0, 10, 10);
            var placed = new List<RectangleF>
            {
                new RectangleF(20, 0, 10, 10),
                new RectangleF(40, 0, 10, 10),
                new RectangleF(5, 5, 10, 10),
            };

            candidate.IntersectsAny(placed).Should().BeTrue();
        }

        [Test]
        public void FromCenter_ShouldBuildRectangleWithGivenCenter()
        {
            var center = new PointF(50, 30);
            var size = new SizeF(20, 10);

            var rectangle = center.FromCenter(size);

            rectangle.Center().Should().Be(center);
            rectangle.Width.Should().Be(size.Width);
            rectangle.Height.Should().Be(size.Height);
        }

        [Test]
        public void Center_ShouldReturnMiddleOfRectangle()
        {
            var rectangle = new RectangleF(10, 20, 30, 40);

            var center = rectangle.Center();

            center.X.Should().BeApproximately(25f, 1e-3f);
            center.Y.Should().BeApproximately(40f, 1e-3f);
        }

        [Test]
        public void Center_AndFromCenter_ShouldBeInverse()
        {
            var originalCenter = new PointF(100, 50);
            var size = new SizeF(20, 10);

            var rectangle = originalCenter.FromCenter(size);
            var recoveredCenter = rectangle.Center();

            recoveredCenter.Should().Be(originalCenter);
        }

        [Test]
        public void Shift_ShouldMoveRectangle_WithoutChangingSize()
        {
            var rectangle = new RectangleF(0, 0, 10, 20);
            var delta = new PointF(5, -3);

            var shifted = rectangle.Shift(delta);

            shifted.X.Should().Be(5);
            shifted.Y.Should().Be(-3);
            shifted.Width.Should().Be(10);
            shifted.Height.Should().Be(20);
        }

        [Test]
        public void Shift_ShouldReturnNewRectangle_NotMutateOriginal()
        {
            var original = new RectangleF(0, 0, 10, 20);

            var shifted = original.Shift(new PointF(100, 100));

            original.X.Should().Be(0);
            original.Y.Should().Be(0);
            shifted.X.Should().Be(100);
            shifted.Y.Should().Be(100);
        }
    }
}