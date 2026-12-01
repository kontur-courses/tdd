using System.Drawing;
using System.Drawing.Imaging;

namespace TagsCloudVisualization;

public static class ImageSaver
{
    public static void Save(Image image, string path, ImageFormat format)
    {
        var pathWithoutFormat = Path.ChangeExtension(path, format.ToString().ToLower());
        using FileStream file = new(pathWithoutFormat, FileMode.Create);
        image.Save(file, format);
    }
}
