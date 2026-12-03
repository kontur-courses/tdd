using System;
using System.Collections.Generic;
using FakeItEasy;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using TagsCloudVisualization;
using TagsCloudVisualization.Density;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Spiral;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public class CircularCloudLayouterTests
    {
        private PointF center;
        private SizeF baseSize;
        private IPointGenerator pointGenerator;
        private IRectangleFCompactor compactor;
        private CircularCloudLayouter layouter;

        [SetUp]
        public void SetUp()
        {
            center = new PointF(0, 0);
            baseSize = new SizeF(100, 40);
            pointGenerator = A.Fake<IPointGenerator>();
            compactor = A.Fake<IRectangleFCompactor>();

            A.CallTo(() => pointGenerator.GetNextPoint()).Returns(center);

            A.CallTo(() => compactor.Compact(A<RectangleF>._, A<List<RectangleF>>._, A<PointF>._))
                .ReturnsLazily((RectangleF candidate, List<RectangleF> _, PointF _) => candidate);

            layouter = new CircularCloudLayouter(center, pointGenerator, compactor);
        }

        [Test]
        public void Constructor_ShouldThrow_WhenPointGeneratorIsNull()
        {
            Action act = () => new CircularCloudLayouter(center, null, compactor);

            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Constructor_ShouldThrow_WhenCompactorIsNull()
        {
            Action act = () => new CircularCloudLayouter(center, pointGenerator, null!);

            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void PutNextRectangle_ShouldReturnRectangleOfRequestedSize()
        {
            var result = layouter.PutNextRectangle(baseSize);

            result.Width.Should().Be(baseSize.Width);
            result.Height.Should().Be(baseSize.Height);
        }

        [Test]
        public void PutNextRectangle_ShouldPlaceFirstRectangleAtCenter()
        {
            var result = layouter.PutNextRectangle(baseSize);

            result.Center().X.Should().BeApproximately(center.X, 0.01f);
            result.Center().Y.Should().BeApproximately(center.Y, 0.01f);
        }

        [Test]
        public void PutNextRectangle_ShouldAddRectangleToPlacedList()
        {
            var result = layouter.PutNextRectangle(baseSize);

            layouter.PlacedRectangles.Should().ContainSingle()
                .Which.Should().Be(result);
        }

        [Test]
        public void PutNextRectangle_ShouldAskPointGeneratorForPositions()
        {
            layouter.PutNextRectangle(baseSize);

            A.CallTo(() => pointGenerator.GetNextPoint()).MustHaveHappened();
        }

        [Test]
        public void PutNextRectangle_ShouldAskCompactorToCompact()
        {
            layouter.PutNextRectangle(baseSize);

            A.CallTo(() => compactor.Compact(
                    A<RectangleF>._,
                    A<List<RectangleF>>._,
                    A<PointF>._))
                .MustHaveHappenedOnceExactly();
        }

        [Test]
        public void PutNextRectangle_ShouldReturnCompactedRectangle_NotCandidate()
        {
            var compacted = center.FromCenter(baseSize).Shift(new PointF(10, 10));
            A.CallTo(() => compactor.Compact(A<RectangleF>._, A<List<RectangleF>>._, A<PointF>._))
                .Returns(compacted);

            var result = layouter.PutNextRectangle(baseSize);

            result.Should().Be(compacted);
        }

        [Test]
        public void PutNextRectangle_ShouldAddCompactedRectangle_ToPlacedList()
        {
            var compacted = center.FromCenter(baseSize).Shift(new PointF(10, 10));
            A.CallTo(() => compactor.Compact(A<RectangleF>._, A<List<RectangleF>>._, A<PointF>._))
                .Returns(compacted);

            layouter.PutNextRectangle(baseSize);

            layouter.PlacedRectangles.Should().ContainSingle()
                .Which.Should().Be(compacted);
        }

        [Test]
        public void PutNextRectangle_ShouldSkipPositionsThatIntersect_UntilFreeFound()
        {
            var firstSize = new SizeF(100, 40);
            var secondSize = new SizeF(100, 40);

            var positions = new Queue<PointF>(new[]
            {
                center,
                center,
                new PointF(50, 0),
                new PointF(200, 0),
            });

            A.CallTo(() => pointGenerator.GetNextPoint())
                .ReturnsLazily(() => positions.Dequeue());

            layouter.PutNextRectangle(firstSize);
            var second = layouter.PutNextRectangle(secondSize);

            second.Intersects(layouter.PlacedRectangles[0]).Should().BeFalse();
        }

        [Test]
        public void PutNextRectangle_ShouldThrow_WhenWidthIsNotPositive()
        {
            Action act = () => layouter.PutNextRectangle(new SizeF(0, 40));

            act.Should().Throw<ArgumentException>();
        }

        [Test]
        public void PutNextRectangle_ShouldThrow_WhenHeightIsNotPositive()
        {
            Action act = () => layouter.PutNextRectangle(new SizeF(100, -1));

            act.Should().Throw<ArgumentException>();
        }

        [Test]
        public void PutNextRectangle_ShouldNotThrow_WhenWidthAndHeightArePositive()
        {
            Action act = () => layouter.PutNextRectangle(new SizeF(1, 1));

            act.Should().NotThrow();
        }
    }
}