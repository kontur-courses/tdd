using System.Drawing;

namespace TagsCloudVisualization.Tests;

internal static class RectSizesGenerator
{
    private const int Seed = 452;

    public static List<Size> GenerateRandom(
        int minCount,
        int maxCount,
        int minWidth,
        int maxWidth,
        int minHeight,
        int maxHeight,
        int seed = Seed)
    {
        var rnd = new Random(seed);
        var count = minCount == maxCount ? minCount : rnd.Next(minCount, maxCount);
        var sizes = new List<Size>(count);

        for (var i = 0; i < count; i++)
            sizes.Add(new(rnd.Next(minWidth, maxWidth), rnd.Next(minHeight, maxHeight)));

        return sizes;
    }
}
