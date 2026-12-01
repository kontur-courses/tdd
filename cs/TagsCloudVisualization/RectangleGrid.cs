using System.Drawing;
using TagsCloudVisualization.Interfaces;

namespace TagsCloudVisualization;

internal class RectangleGrid(int size) : IRectangleGrid
{
    private readonly Dictionary<(int, int), List<Rectangle>> grid = new();

    public void Add(Rectangle rectangle)
    {
        foreach (var cell in GetCoveredCells(rectangle))
        {
            if (!grid.TryGetValue(cell, out var list))
            {
                grid[cell] = [];
                list = grid[cell];
            }

            list.Add(rectangle);
        }
    }

    public bool IntersectsAny(Rectangle candidate) => GetCoveredCells(candidate).Any(cell =>
        grid.TryGetValue(cell, out var list) && list.Any(r => r.IntersectsWith(candidate)));

    private IEnumerable<(int, int)> GetCoveredCells(Rectangle rectangle)
    {
        var left = GetSellIndex(rectangle.Left);
        var top = GetSellIndex(rectangle.Top);
        var right = GetSellIndex(rectangle.Right - 1);
        var bottom = GetSellIndex(rectangle.Bottom - 1);
        for (var x = left; x <= right; x++)
        for (var y = top; y <= bottom; y++)
            yield return (x, y);
    }

    private int GetSellIndex(int position) => position >= 0 ? position / size + 1 : position / size - 1;
}