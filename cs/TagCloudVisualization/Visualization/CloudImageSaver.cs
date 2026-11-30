using System.Drawing;
using System.Drawing.Imaging;

namespace TagCloudVisualization.Visualization;

public static class CloudImageSaver
{
    public static void Save(Bitmap bitmap, string path)
    {
        var fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        bitmap.Save(fullPath, ImageFormat.Png);
    }
}
