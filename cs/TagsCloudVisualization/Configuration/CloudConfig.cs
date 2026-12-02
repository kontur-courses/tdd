using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Конфиг генератора облаков из файла appsettings.json
/// </summary>
public sealed class CloudConfig
{
    /// <summary>
    /// Папка для SVG, относительный путь отсчитывается от папки с файлом настроек
    /// </summary>
    public required string OutputDirectory { get; init; }

    /// <summary>
    /// Координаты центра каждой раскладки
    /// </summary>
    public required Point Center { get; init; }

    /// <summary>
    /// Начальное значение генератора случайных чисел для воспроизводимого выбора размеров
    /// </summary>
    public required int RandomSeed { get; init; }

    /// <summary>
    /// Конфиг для оформления изображений
    /// </summary>
    public required ImageConfig Image { get; init; }

    /// <summary>
    /// Конфиг отдельных раскладок в порядке генерации
    /// </summary>
    public required LayoutConfig[] Layouts { get; init; }
}