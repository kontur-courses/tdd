using FluentAssertions;
using NUnit.Framework;
using SixLabors.ImageSharp;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualizationTest
{
    [TestFixture]
    public class RenderSettingsTests
    {
        [Test]
        public void Default_ShouldHaveNullImageSize()
        {
            var settings = new RenderSettings();

            settings.ImageWidth.Should().BeNull();
            settings.ImageHeight.Should().BeNull();
        }

        [Test]
        public void Default_ShouldHavePaddingTwenty()
        {
            var settings = new RenderSettings();

            settings.Padding.Should().Be(20);
        }

        [Test]
        public void Default_ShouldHaveColorSeedFortyTwo()
        {
            var settings = new RenderSettings();

            settings.ColorSeed.Should().Be(42);
        }

        [Test]
        public void Default_ShouldHaveWhiteBackground()
        {
            var settings = new RenderSettings();

            settings.BackgroundColor.Should().Be(Color.White);
        }

        [Test]
        public void InitProperties_ShouldBeSettable()
        {
            var settings = new RenderSettings
            {
                ImageWidth = 800,
                ImageHeight = 600,
                Padding = 10,
                ColorSeed = 99,
                BackgroundColor = Color.Black,
            };

            settings.ImageWidth.Should().Be(800);
            settings.ImageHeight.Should().Be(600);
            settings.Padding.Should().Be(10);
            settings.ColorSeed.Should().Be(99);
            settings.BackgroundColor.Should().Be(Color.Black);
        }
    }
}