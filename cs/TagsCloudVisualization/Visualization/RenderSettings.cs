using SixLabors.ImageSharp;

namespace TagsCloudVisualization.Visualization
{
    public class RenderSettings
    {
        public int? ImageWidth { get; init; }
        public int? ImageHeight { get; init; }

        public int Padding { get; init; } = 20;

        public int ColorSeed { get; init; } = 42;

        public Color BackgroundColor { get; init; } = Color.White;
    }
}