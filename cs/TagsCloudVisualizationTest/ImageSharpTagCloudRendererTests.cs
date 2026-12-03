using System;
using System.Collections.Generic;
using System.IO;
using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using SixLabors.ImageSharp.PixelFormats;
using TagsCloudVisualization;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public class ImageSharpTagCloudRendererTests
    {
        private string outputDir;
        private string outputPath;
        private ImageCloudRenderer renderer;
        private RenderSettings settings;
        private List<RectangleF> rectangles;

        [SetUp]
        public void SetUp()
        {
            outputDir = Path.Combine(
                TestContext.CurrentContext.TestDirectory,
                "Tests");
            Directory.CreateDirectory(outputDir);

            var testName = TestContext.CurrentContext.Test.Name;
            outputPath = Path.Combine(outputDir, $"{testName}.png");

            renderer = new ImageCloudRenderer();
            settings = new RenderSettings
            {
                Padding = 20,
                ColorSeed = 42,
            };
            rectangles = new List<RectangleF>
            {
                new RectangleF(0, 0, 50, 20),
                new RectangleF(60, 0, 50, 20),
                new RectangleF(0, 30, 50, 20),
            };
        }

        [Test]
        public void Constructor_ShouldThrow_WhenPaletteIsNull()
        {
            Action act = () => new ImageCloudRenderer(null!);

            act.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Constructor_ShouldThrow_WhenPaletteIsEmpty()
        {
            Action act = () => new ImageCloudRenderer(Array.Empty<Color>());

            act.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Render_ShouldThrow_WhenRectanglesIsNull()
        {
            Action act = () => renderer.Render(null!, settings, outputPath);

            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Render_ShouldThrow_WhenSettingsIsNull()
        {
            Action act = () => renderer.Render(rectangles, null!, outputPath);

            act.Should().Throw<ArgumentNullException>();
        }

        [Test]
        public void Render_ShouldThrow_WhenOutputPathIsEmpty()
        {
            Action act = () => renderer.Render(rectangles, settings, string.Empty);

            act.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Render_ShouldThrow_WhenRectanglesIsEmpty()
        {
            Action act = () => renderer.Render(new List<RectangleF>(), settings, outputPath);

            act.Should().Throw<ArgumentException>();
        }

        [Test]
        public void Render_ShouldCreatePngFile()
        {
            renderer.Render(rectangles, settings, outputPath);

            File.Exists(outputPath).Should().BeTrue(
                $"renderer should create a file at {outputPath}");
            new FileInfo(outputPath).Length.Should().BeGreaterThan(0);
        }

        [Test]
        public void Render_ShouldCreateDirectory_WhenItDoesNotExist()
        {
            var nestedPath = Path.Combine(outputDir, "nested", "deeper", $"{TestContext.CurrentContext.Test.Name}.png");
            var nestedDir = Path.GetDirectoryName(nestedPath)!;
            if (Directory.Exists(nestedDir))
                Directory.Delete(nestedDir, recursive: true);

            renderer.Render(rectangles, settings, nestedPath);

            File.Exists(nestedPath).Should().BeTrue();
        }

        [Test]
        public void Render_ShouldUseAutoSize_WhenImageSizeNotSet()
        {
            var expectedWidth = 150;
            var expectedHeight = 90;

            renderer.Render(rectangles, settings, outputPath);

            using var image = Image.Load<Rgba32>(outputPath);
            image.Width.Should().Be(expectedWidth);
            image.Height.Should().Be(expectedHeight);
        }

        [Test]
        public void Render_ShouldUseFixedSize_WhenImageSizeSet()
        {
            var fixedSettings = new RenderSettings
            {
                ImageWidth = 400,
                ImageHeight = 300,
                Padding = 20,
                ColorSeed = 42,
            };

            renderer.Render(rectangles, fixedSettings, outputPath);

            using var image = Image.Load<Rgba32>(outputPath);
            image.Width.Should().Be(400);
            image.Height.Should().Be(300);
        }

        [Test]
        public void Render_ShouldBeDeterministic_WithSameSeed()
        {
            var secondPath = Path.Combine(outputDir, $"{TestContext.CurrentContext.Test.Name}-second.png");

            renderer.Render(rectangles, settings, outputPath);
            renderer.Render(rectangles, settings, secondPath);

            var firstBytes = File.ReadAllBytes(outputPath);
            var secondBytes = File.ReadAllBytes(secondPath);

            firstBytes.Should().Equal(secondBytes,
                "same seed should produce identical PNGs");
        }

        [Test]
        public void Render_ShouldProduceDifferentOutput_WithDifferentSeed()
        {
            var differentSeed = new RenderSettings
            {
                Padding = 20,
                ColorSeed = 99,
            };
            var secondPath = Path.Combine(outputDir, $"{TestContext.CurrentContext.Test.Name}-different.png");

            renderer.Render(rectangles, settings, outputPath);
            renderer.Render(rectangles, differentSeed, secondPath);

            var firstBytes = File.ReadAllBytes(outputPath);
            var secondBytes = File.ReadAllBytes(secondPath);

            firstBytes.Should().NotEqual(secondBytes,
                "different seeds should produce different colorings");
        }

        [Test]
        public void Render_ShouldFillBackground()
        {
            var customBackground = new RenderSettings
            {
                Padding = 20,
                ColorSeed = 42,
                BackgroundColor = Color.Red,
            };

            renderer.Render(rectangles, customBackground, outputPath);

            var image = Image.Load<Rgba32>(outputPath);
            var topLeftPixel = image[0, 0];
            topLeftPixel.R.Should().Be(255);
            topLeftPixel.G.Should().Be(0);
            topLeftPixel.B.Should().Be(0);
        }
    }
}