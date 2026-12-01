using System.Drawing;

namespace TagsCloudVisualization;

public static class LayoutGenerator
{
    public static Rectangle[] CreateRectangles(Point center, LayoutConfig layout, Random random)
    {
        if (layout.Count <= 0 || layout.Colors.Length == 0)
        {
            throw new InvalidDataException($"{layout.FileName} needs a positive Count and at least one color.");
        }

        if (layout.MinWidth <= 0 ||
            layout.MinWidth > layout.MaxWidth ||
            layout.MinHeight <= 0 ||
            layout.MinHeight > layout.MaxHeight)
        {
            throw new InvalidDataException($"{layout.FileName} has an invalid size range.");
        }

        var layouter = new CircularCloudLayouter(center);
        var rectangles = new Rectangle[layout.Count];
        for (var i = 0; i < rectangles.Length; i++)
        {
            var width = NextSide(random, layout.MinWidth, layout.MaxWidth);
            var height = NextSide(random, layout.MinHeight, layout.MaxHeight);
            rectangles[i] = layouter.PutNextRectangle(new Size(width, height));
        }

        return rectangles;
    }

    private static int NextSide(Random random, int min, int max)
    {
        if (min == max)
        {
            return min;
        }

        var range = max - min + 1;
        return min + random.Next(range);
    }
}