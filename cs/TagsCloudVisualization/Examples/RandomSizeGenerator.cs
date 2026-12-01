using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization.Examples;

public static class RandomSizeGenerator
{
    public static IReadOnlyList<Size> Generate(int count, Size minSize, Size maxSize, int seed)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Count must not be negative");
        ValidateSizeRange(minSize, maxSize);

        var random = new Random(seed);
        var sizes = new Size[count];
        for (var i = 0; i < count; i++)
            sizes[i] = GenerateSize(random, minSize, maxSize);

        return sizes;
    }

    private static Size GenerateSize(Random random, Size minSize, Size maxSize)
    {
        var width = (int)random.NextInt64(minSize.Width, (long)maxSize.Width + 1);
        var height = (int)random.NextInt64(minSize.Height, (long)maxSize.Height + 1);
        return new Size(width, height);
    }

    private static void ValidateSizeRange(Size minSize, Size maxSize)
    {
        if (minSize.Width <= 0)
            throw new ArgumentOutOfRangeException(nameof(minSize), "Min width must be positive");
        if (minSize.Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(minSize), "Min height must be positive");
        if (maxSize.Width < minSize.Width)
            throw new ArgumentOutOfRangeException(nameof(maxSize), "Max width must not be less than min width");
        if (maxSize.Height < minSize.Height)
            throw new ArgumentOutOfRangeException(nameof(maxSize), "Max height must not be less than min height");
    }
}
