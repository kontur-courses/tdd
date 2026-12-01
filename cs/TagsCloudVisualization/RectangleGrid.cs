using System;
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization;

internal sealed class RectangleGrid
{
    private readonly int cellSize;
    private readonly Dictionary<Point, List<Rectangle>> cells = [];

    public RectangleGrid(int cellSize)
    {
        if (cellSize <= 0)
            throw new ArgumentOutOfRangeException(nameof(cellSize), "Cell size must be positive");

        this.cellSize = cellSize;
    }

    public void Add(Rectangle rectangle)
    {
        foreach (var cell in GetCoveredCells(rectangle))
        {
            if (!cells.TryGetValue(cell, out var cellRectangles))
            {
                cellRectangles = [];
                cells.Add(cell, cellRectangles);
            }

            cellRectangles.Add(rectangle);
        }
    }

    public bool IntersectsWithAny(Rectangle rectangle)
    {
        foreach (var cell in GetCoveredCells(rectangle))
        {
            if (cells.TryGetValue(cell, out var cellRectangles)
                && cellRectangles.Exists(placed => placed.IntersectsWith(rectangle)))
                return true;
        }

        return false;
    }

    private IEnumerable<Point> GetCoveredCells(Rectangle rectangle)
    {
        var firstCell = GetCell(rectangle.Left, rectangle.Top);
        var lastCell = GetCell(rectangle.Right - 1, rectangle.Bottom - 1);
        for (var x = firstCell.X; x <= lastCell.X; x++)
            for (var y = firstCell.Y; y <= lastCell.Y; y++)
                yield return new Point(x, y);
    }

    private Point GetCell(int x, int y)
    {
        return new Point(DivideRoundingDown(x), DivideRoundingDown(y));
    }

    private int DivideRoundingDown(int coordinate)
    {
        return (int)Math.Floor((double)coordinate / cellSize);
    }
}
