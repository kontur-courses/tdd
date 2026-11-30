using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using FluentAssertions;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using TagsCloudVisualization.Examples;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public sealed class CircularCloudLayouterTests
{
    private const int Seed = 2026;
    private const int DirectionsCount = 8;
    private const string FailedLayoutsDirectoryName = "FailedLayouts";

    private const double MinDensity = 0.7;
    private const double MaxRadiiRatio = 1.2;

    private const int PerformanceTestRectanglesCount = 1000;
    private static readonly TimeSpan MaxPerformanceTestDuration = TimeSpan.FromSeconds(1);

    private static readonly Point DefaultCenter = new(400, 300);

    private readonly TagCloudVisualizer visualizer = new(VisualizationSettings.Default);

    private string failedLayoutsDirectory;
    private CircularCloudLayouter layouter;
    private List<Rectangle> placedRectangles;

    [OneTimeSetUp]
    public void OneTimeSetUp()
    {
        failedLayoutsDirectory = Path.Combine(TestContext.CurrentContext.WorkDirectory,
            FailedLayoutsDirectoryName);

        if (Directory.Exists(failedLayoutsDirectory))
            Directory.Delete(failedLayoutsDirectory, recursive: true);
    }

    [SetUp]
    public void SetUp()
    {
        layouter = new CircularCloudLayouter(DefaultCenter);

        placedRectangles = [];
    }

    [TearDown]
    public void TearDown()
    {
        if (IsCurrentTestFailed() && placedRectangles.Count > 0)
            SaveLayoutImage();
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void PutNextRectangle_ShouldThrow_WhenWidthIsNotPositive(int width)
    {
        var act = () => PutRectangle(new Size(width, 10));

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("rectangleSize")
            .WithMessage("Rectangle width must be positive*");
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void PutNextRectangle_ShouldThrow_WhenHeightIsNotPositive(int height)
    {
        var act = () => PutRectangle(new Size(10, height));

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("rectangleSize")
            .WithMessage("Rectangle height must be positive*");
    }

    [TestCase(0, 0)]
    [TestCase(150, 80)]
    [TestCase(-150, -80)]
    public void PutNextRectangle_ShouldPlaceFirstRectangleCenterAtCloudCenter(int centerX,
        int centerY)
    {
        layouter = new CircularCloudLayouter(new Point(centerX, centerY));

        var expected = new Rectangle(centerX - 15, centerY - 10, 30, 20);

        var rectangle = PutRectangle(new Size(30, 20));

        rectangle
            .Should()
            .Be(expected);
    }

    [Test]
    public void PutNextRectangle_ShouldReturnRectanglesOfRequestedSizes()
    {
        Size[] sizes = [new(30, 20), new(1, 1), new(5, 40), new(25, 25)];

        var rectangles = PutRectangles(sizes);

        rectangles
            .Select(rectangle => rectangle.Size)
            .Should()
            .Equal(sizes);
    }

    [TestCaseSource(nameof(ManyRectanglesCases))]
    public void PutNextRectangle_ShouldPlaceRectanglesWithoutIntersections(IReadOnlyList<Size> sizes)
    {
        var rectangles = PutRectangles(sizes);

        var intersectingPairs = rectangles
            .SelectMany((first, index) => rectangles
                .Skip(index + 1)
                .Where(first.IntersectsWith)
                .Select(second => (first, second)));
        intersectingPairs.Should().BeEmpty();
    }

    [TestCaseSource(nameof(ManyRectanglesCases))]
    public void PutNextRectangle_ShouldPlaceEachRectangleAdjacentToPreviousOnes(IReadOnlyList<Size> sizes)
    {
        var rectangles = PutRectangles(sizes);

        var rectanglesWithoutNeighbours = rectangles
            .Where((rectangle, index) => index > 0
                && !rectangles
                    .Take(index)
                    .Any(previous => rectangle.IsAdjacentTo(previous)));
        rectanglesWithoutNeighbours
            .Should()
            .BeEmpty();
    }

    [TestCaseSource(nameof(ManyRectanglesCases))]
    public void PutNextRectangle_ShouldFormDenseCloud(IReadOnlyList<Size> sizes)
    {
        var rectangles = PutRectangles(sizes);

        rectangles
            .GetDensity(DefaultCenter)
            .Should()
            .BeGreaterThanOrEqualTo(MinDensity);
    }

    [TestCaseSource(nameof(ManyRectanglesCases))]
    public void PutNextRectangle_ShouldFormCloudCloseToCircle(IReadOnlyList<Size> sizes)
    {
        var rectangles = PutRectangles(sizes);

        var radii = rectangles.GetRadiiInEvenlySpacedDirections(DefaultCenter, DirectionsCount);
        radii
            .Max()
            .Should()
            .BeLessThanOrEqualTo(radii.Min() * MaxRadiiRatio);
    }

    [Test]
    public void PutNextRectangle_ShouldPlaceManyRectanglesQuickly()
    {
        var sizes = new RandomSizeGenerator(new Size(10, 10), 
                new Size(100, 60), Seed)
            .Generate(PerformanceTestRectanglesCount);

        var act = () => { PutRectangles(sizes); };

        act.ExecutionTime()
            .Should()
            .BeLessThan(MaxPerformanceTestDuration);
    }

    private Rectangle PutRectangle(Size rectangleSize)
    {
        var rectangle = layouter.PutNextRectangle(rectangleSize);
        placedRectangles.Add(rectangle);
        return rectangle;
    }

    private List<Rectangle> PutRectangles(IEnumerable<Size> rectangleSizes)
    {
        return rectangleSizes
            .Select(PutRectangle)
            .ToList();
    }

    private static bool IsCurrentTestFailed()
    {
        return TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
    }

    private void SaveLayoutImage()
    {
        Directory.CreateDirectory(failedLayoutsDirectory);
        var fileName = $"{GetSafeFileName(TestContext.CurrentContext.Test.Name)}.png";
        var filePath = Path.Combine(failedLayoutsDirectory, fileName);

        using var image = visualizer.Draw(placedRectangles);
        image.Save(filePath, ImageFormat.Png);

        TestContext.Out.WriteLine($"Tag cloud visualization saved to file {filePath}");
        TestContext.AddTestAttachment(filePath);
    }

    private static string GetSafeFileName(string testName)
    {
        return string
            .Join("_", testName.Split(Path.GetInvalidFileNameChars()));
    }

    private static IEnumerable<TestCaseData> ManyRectanglesCases()
    {
        var randomSizes = new RandomSizeGenerator(new Size(10, 10), 
                new Size(100, 60), Seed)
            .Generate(1000);

        yield return new TestCaseData(Enumerable.Repeat(new Size(20, 20), 200).ToList())
            .SetName("{m}(200 equal squares)");
        yield return new TestCaseData(Enumerable.Repeat(new Size(60, 20), 200).ToList())
            .SetName("{m}(200 equal horizontal rectangles)");
        yield return new TestCaseData(Enumerable.Repeat(new Size(20, 60), 200).ToList())
            .SetName("{m}(200 equal vertical rectangles)");
        yield return new TestCaseData(randomSizes)
            .SetName("{m}(1000 random rectangles)");
        yield return new TestCaseData(randomSizes.OrderByDescending(size => size.Width * size.Height).ToList())
            .SetName("{m}(1000 random rectangles from largest to smallest)");
    }
}
