using System.Drawing;
using TagsCloudVisualization.Layout;
using TagsCloudVisualization.Visualization;

namespace TagsCloudVisualization;

public static class CloudPresets
{
    public static IReadOnlyList<CloudPreset> All { get; } =
    [
        CreateDescendingTagsPreset(),
        CreateUniformRectanglesPreset(),
        CreateVariedRandomPreset()
    ];

    private static CloudPreset CreateDescendingTagsPreset()
    {
        return new CloudPreset(
            Name: "Descending tags cloud",
            FileName: "descending_tags_cloud.png",
            CreateLayouter: () => new CircularCloudLayouter(new Point(0, 0)),
            GenerateSizes: () =>
            {
                var random = new Random(42);
                return Enumerable.Range(0, 150)
                    .Select(i =>
                    {
                        var scale = 1.0 - (double)i / 165.0;
                        var width = (int)Math.Round(24 + 100 * scale * scale + random.Next(0, 25));
                        var height = (int)Math.Round(12 + 42 * scale * scale + random.Next(0, 10));
                        return new Size(width, height);
                    })
                    .OrderByDescending(s => s.Width * s.Height);
            },
            Settings: VisualizationSettings.Default with
            {
                BorderWidth = 1.2f,
                DrawEnclosingCircle = true
            });
    }

    private static CloudPreset CreateUniformRectanglesPreset()
    {
        return new CloudPreset(
            Name: "Uniform rectangles cloud",
            FileName: "uniform_rectangles_cloud.png",
            CreateLayouter: () => new CircularCloudLayouter(new Point(0, 0)),
            GenerateSizes: () => Enumerable.Repeat(new Size(48, 24), 150),
            Settings: VisualizationSettings.Default with
            {
                BackgroundColor = Color.FromArgb(15, 23, 36),
                BorderColor = Color.FromArgb(200, 230, 255),
                BorderWidth = 1.2f,
                RectangleColors =
                [
                    Color.FromArgb(100, 255, 218),
                    Color.FromArgb(45, 212, 191),
                    Color.FromArgb(56, 189, 248),
                    Color.FromArgb(99, 102, 241),
                    Color.FromArgb(124, 58, 237)
                ]
            });
    }

    private static CloudPreset CreateVariedRandomPreset()
    {
        var center = new Point(250, -150);

        return new CloudPreset(
            Name: "Varied random cloud",
            FileName: "varied_random_cloud.png",
            CreateLayouter: () => new CircularCloudLayouter(
                new ArchimedeanSpiralGenerator(center, spiralStep: 0.35, angleStep: 0.03)),
            GenerateSizes: () =>
            {
                var random = new Random(1337);
                return Enumerable.Range(0, 200)
                    .Select(_ => new Size(random.Next(18, 90), random.Next(12, 46)));
            },
            Settings: VisualizationSettings.Default with
            {
                BackgroundColor = Color.FromArgb(248, 249, 252),
                BorderColor = Color.FromArgb(30, 41, 59),
                BorderWidth = 1.2f,
                CenterMarkerColor = Color.FromArgb(15, 23, 42),
                DrawEnclosingCircle = true,
                EnclosingCircleColor = Color.FromArgb(140, 51, 65, 85),
                RectangleColors =
                [
                    Color.FromArgb(239, 68, 68),
                    Color.FromArgb(249, 115, 22),
                    Color.FromArgb(245, 158, 11),
                    Color.FromArgb(236, 72, 153),
                    Color.FromArgb(139, 92, 246)
                ]
            });
    }
}
