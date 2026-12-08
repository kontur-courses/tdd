using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization;

public class RectangleGrid
{
    private readonly int cellSize;
    private readonly Dictionary<(int X, int Y), List<Rectangle>> cells = new();

    public RectangleGrid(int cellSize)
    {
        this.cellSize = cellSize > 0
            ? cellSize
            : throw new ArgumentOutOfRangeException(nameof(cellSize), cellSize, "Cell size must be positive.");
    }

    public void Add(Rectangle rectangle)
    {
        foreach (var cell in GetCoveredCells(rectangle))
        {
            if (!cells.TryGetValue(cell, out var list))
                cells[cell] = list = new List<Rectangle>();
            list.Add(rectangle);
        }
    }

    public bool IntersectsAny(Rectangle candidate)
    {
        foreach (var cell in GetCoveredCells(candidate))
        {
            if (!cells.TryGetValue(cell, out var list))
                continue;

            foreach (var rectangle in list)
                if (rectangle.IntersectsWith(candidate))
                    return true;
        }

        return false;
    }

    private IEnumerable<(int X, int Y)> GetCoveredCells(Rectangle rectangle)
    {
        var minX = GetCellIndex(rectangle.Left);
        var maxX = GetCellIndex(rectangle.Right - 1);
        var minY = GetCellIndex(rectangle.Top);
        var maxY = GetCellIndex(rectangle.Bottom - 1);

        for (var x = minX; x <= maxX; x++)
            for (var y = minY; y <= maxY; y++)
                yield return (x, y);
    }

    private int GetCellIndex(int position) => (int)Math.Floor((double)position / cellSize);
}