using System.Drawing;

namespace TagsCloudVisualization;

public sealed class CloudConfig
{
    public required string OutputDirectory { get; init; }

    public required Point Center { get; init; }

    public required int RandomSeed { get; init; }

    public required ImageConfig Image { get; init; }

    public required LayoutConfig[] Layouts { get; init; }
}