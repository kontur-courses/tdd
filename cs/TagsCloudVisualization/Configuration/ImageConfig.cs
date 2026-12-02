namespace TagsCloudVisualization;

/// <summary>
/// Конфиг оформления SVG-изображений
/// </summary>
public sealed class ImageConfig
{
    /// <summary>
    /// Отступ от границы облака до края изображения с каждой стороны
    /// </summary>
    public required int Padding { get; init; }

    /// <summary>
    /// Цвет фона и контуров прямоугольников
    /// </summary>
    public required string Background { get; init; }

    /// <summary>
    /// Толщина контура прямоугольников в единицах SVG
    /// </summary>
    public required double StrokeWidth { get; init; }
}