using System.Drawing;

namespace TagsCloudVisualization;

/// <summary>
/// Сохраняет изображение готовой раскладки прямоугольников.
/// </summary>
public interface ICloudLayoutRenderer
{
    /// <summary>
    /// Сохраняет изображение раскладки по заданному пути.
    /// </summary>
    void Save(IEnumerable<Rectangle> rectangles, string outputPath);
}
