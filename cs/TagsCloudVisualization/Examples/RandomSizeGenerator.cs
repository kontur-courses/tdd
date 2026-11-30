using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization.Examples;

public sealed class RandomSizeGenerator
{
    private readonly Size minSize;
    private readonly Size maxSize;
    private readonly Random random;

    public RandomSizeGenerator(Size minSize, Size maxSize, int seed)
    {
        ValidateSizeRange(minSize, maxSize);
        this.minSize = minSize;

        this.maxSize = maxSize;
        random = new Random(seed);
    }

    public IReadOnlyList<Size> Generate(int count)
    {
        if (count < 0)
            throw new ArgumentOutOfRangeException(nameof(count), "Count must not be negative");

        var sizes = new Size[count];
        for (var i = 0; i < count; i++)
            sizes[i] = GenerateSize();

        return sizes;
    }

    private Size GenerateSize()
    {
        var width = (int)random.NextInt64(minSize.Width, (long)maxSize.Width + 1);
        var height = (int)random.NextInt64(minSize.Height, (long)maxSize.Height + 1);
        return new Size(width, height);
    }

    private static void ValidateSizeRange(Size minSize, Size maxSize)
    {
        if (minSize.Width <= 0 || minSize.Height <= 0)
            throw new ArgumentOutOfRangeException(nameof(minSize), "Min size must be positive");
        if (maxSize.Width < minSize.Width || maxSize.Height < minSize.Height)
            throw new ArgumentOutOfRangeException(nameof(maxSize), "Max size must not be less than min size");
    }
}
