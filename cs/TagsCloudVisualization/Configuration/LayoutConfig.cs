namespace TagsCloudVisualization;

/// <summary>
/// Конфиг генерации одной раскладки
/// </summary>
public sealed class LayoutConfig
{
    /// <summary>
    /// Имя SVG-файла для этой раскладки
    /// </summary>
    public required string FileName { get; init; }

    /// <summary>
    /// Количество прямоугольников в раскладке
    /// </summary>
    public required int Count { get; init; }

    /// <summary>
    /// Минимальная ширина прямоугольника
    /// </summary>
    public required int MinWidth { get; init; }

    /// <summary>
    /// Максимальная ширина прямоугольника
    /// </summary>
    public required int MaxWidth { get; init; }

    /// <summary>
    /// Минимальная высота прямоугольника
    /// </summary>
    public required int MinHeight { get; init; }

    /// <summary>
    /// Максимальная высота прямоугольника
    /// </summary>
    public required int MaxHeight { get; init; }

    /// <summary>
    /// Цвета заливки прямоугольников, применяются по кругу в порядке перечисления
    /// </summary>
    public required string[] Colors { get; init; }
}