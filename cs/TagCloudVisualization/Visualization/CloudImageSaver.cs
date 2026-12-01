using System.Drawing;
using System.Drawing.Imaging;

namespace TagCloudVisualization.Visualization;

public static class CloudImageSaver
{
    public static string Save(Bitmap bitmap, string path)
    {
        var fullPath = Path.GetFullPath(path);
        Directory.CreateDirectory(Path.GetDirectoryName(fullPath)!);
        bitmap.Save(fullPath, ImageFormat.Png);
        return fullPath;
    }
}
