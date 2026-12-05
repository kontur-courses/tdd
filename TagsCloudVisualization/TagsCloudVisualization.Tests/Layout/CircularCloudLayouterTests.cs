using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using SkiaSharp;
using TagsCloudVisualization.Geometry;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Tests.TestInfrastructure;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization.Tests.Layout
{
	[TestFixture]
	public class CircularCloudLayouterTests
	{
		private CircularCloudLayouter _layouter = null!;

		[SetUp]
		public void Setup()
		{
			_layouter = new CircularCloudLayouter(new Point(400, 300));
		}

		[TearDown]
		public void Teardown()
		{
			if (TestContext.CurrentContext.Result.Outcome.Status == 
				NUnit.Framework.Interfaces.TestStatus.Failed)
			{
				var renderer = new BitmapCloudRenderer();

				var directory = Path.Combine(TestContext.CurrentContext.WorkDirectory, "FailedTests");
				Directory.CreateDirectory(directory);
				var fileName = $"{TestContext.CurrentContext.Test.Name}.png";
				var filePath = Path.Combine(directory, fileName);

				using var bitmap = renderer.Render(_layouter.Rectangles, new Size(800, 600), Color.Red);
				using var image = SKImage.FromBitmap(bitmap);
				using var data = image.Encode(SKEncodedImageFormat.Png, 100);
				using var stream = File.OpenWrite(filePath);
				data.SaveTo(stream);
				TestContext.Progress.WriteLine($"Tag cloud visualization saved to file {filePath}");
			}
		}

		[Test]
		public void PutNextRectangle_FirstRectangle_ShouldBeCenteredAtCloudCenter()
		{
			var center = new Point(400, 300);
			var size = new Size(80, 40);
			var layouter = new CircularCloudLayouter(center);

			var rectangle = layouter.PutNextRectangle(size);

			rectangle.Size.Should().Be(size);
			rectangle.Center().Should().Be(center);
		}

		[Test]
		public void PutNextRectangle_TwoRectangles_ShouldNotIntersect()
		{
			var layouter = new CircularCloudLayouter(new Point(400, 300));

			var first = layouter.PutNextRectangle(new Size(80, 40));
			var second = layouter.PutNextRectangle(new Size(80, 40));

			second.IntersectsWith(first).Should().BeFalse();
		}

		[Test]
		public void PutNextRectangle_ManyRectangles_ShouldNotIntersectEachOther()
		{
			var layouter = new CircularCloudLayouter(new Point(400, 300));
			var sizes = Enumerable.Range(0, 50)
				.Select(i => new Size(20 + i % 30, 15 + i % 20))
				.ToArray();

			var rectangles = sizes.Select(s => layouter.PutNextRectangle(s)).ToList();

			rectangles.Should().HaveCount(sizes.Length);
			AssertNoIntersections(rectangles);
		}

		private static void AssertNoIntersections(IReadOnlyList<Rectangle> rectangles)
		{
			for (var i = 0; i < rectangles.Count; i++)
			{
				for (var j = i + 1; j < rectangles.Count; j++)
				{
					rectangles[i].IntersectsWith(rectangles[j]).Should().BeFalse(
						$"rectangles {i} and {j} intersect: {rectangles[i]} vs {rectangles[j]}");
				}
			}
		}

		[Test]
		public void PutNextRectangle_ManyRectangles_ShouldFormCircleAroundCenter()
		{
			var center = new Point(400, 300);
			var layouter = new CircularCloudLayouter(center);

			var rectangles = Enumerable.Range(0, 100)
				.Select(_ => layouter.PutNextRectangle(new Size(30, 20)))
				.ToList();
			var totalArea = rectangles.Sum(r => (double)r.Width * r.Height);
			var idealRadius = Math.Sqrt(totalArea / Math.PI);
			var actualMaxRadius = rectangles.Max(r => r.Center().DistanceTo(center));

			foreach (var rectangle in rectangles)
			{
				var maxCornerDistance = MaxCornerDistanceTo(rectangle, center);
				maxCornerDistance.Should().BeLessThan(idealRadius * 2.5,
					$"rectangle {rectangle} is too far from center");
			}
		}

		private static double MaxCornerDistanceTo(Rectangle rectangle, Point point) =>
		new[]
			{
				rectangle.Location,
				new Point(rectangle.Right, rectangle.Top),
				new Point(rectangle.Left, rectangle.Bottom),
				new Point(rectangle.Right, rectangle.Bottom),
			}
			.Max(corner => corner.DistanceTo(point));

		[Test]
		public void PutNextRectangle_ManyRectangles_ShouldBeDense()
		{
			var center = new Point(400, 300);
			var layouter = new CircularCloudLayouter(center);

			var rectangles = Enumerable.Range(0, 100)
				.Select(_ => layouter.PutNextRectangle(new Size(30, 20)))
				.ToList();
			var totalArea = rectangles.Sum(r => (double)r.Width * r.Height);
			var maxRadius = rectangles.Max(r => MaxCornerDistanceTo(r, center));
			var enclosingArea = Math.PI * maxRadius * maxRadius;

			(totalArea / enclosingArea).Should().BeGreaterThan(0.3);
		}

		[Test]
		public void PutNextRectangle_ManyRandomRectangles_ShouldNotIntersect()
		{
			var layouter = new CircularCloudLayouter(new Point(400, 300));
			var count = 500;
			var rectangles = new List<Rectangle>();

			for (var i = 0; i < count; i++)
			{
				var size = RandomRectangles.RandomSize(20, 15, 100, 50);
				rectangles.Add(layouter.PutNextRectangle(size));
			}

			AssertNoIntersections(rectangles);
		}
	}
}