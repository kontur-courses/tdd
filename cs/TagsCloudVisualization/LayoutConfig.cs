namespace TagsCloudVisualization;

public sealed class LayoutConfig
{
    public required string FileName { get; init; }

    public required int Count { get; init; }

    public required int MinWidth { get; init; }

    public required int MaxWidth { get; init; }

    public required int MinHeight { get; init; }

    public required int MaxHeight { get; init; }

    public required string[] Colors { get; init; }
}