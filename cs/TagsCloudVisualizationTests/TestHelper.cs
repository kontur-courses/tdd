using System.Drawing;

namespace TagsCloudVisualizationTests;

internal static class TestHelper
{
    public static bool CheckIfRectanglesIntersect(IReadOnlyCollection<Rectangle> rectangles)
    {
        // есть только один прямоугольник - ему не с чем пересекаться
        if (!rectangles.Skip(1).Any()) return false;

        foreach (var targetRectangle in rectangles)
        {
            foreach (var rectanglePair in rectangles)
            {
                if (targetRectangle == rectanglePair) continue;
                if (rectanglePair.IntersectsWith(targetRectangle)) return true;
            }
        }
        return false;
    }
}
