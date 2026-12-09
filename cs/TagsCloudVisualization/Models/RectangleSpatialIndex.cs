
using System.Collections.Generic;
using System.Drawing;

namespace TagsCloudVisualization.Models
{
    internal class RectangleSpatialIndex
    {
        private const int CellSize = 100;

        private readonly List<Rectangle> rectangles = new();

        private readonly Dictionary<(int X, int Y), List<int>>
            rectangleMap = new();

        public bool IntersectsAny(Rectangle rectangle)
        {
            var checkedRectangles = new HashSet<int>();

            foreach (var cell in GetCells(rectangle))
            {
                if (!rectangleMap.TryGetValue(cell, out var indices))
                    continue;

                foreach (var index in indices)
                {
                    if (!checkedRectangles.Add(index))
                        continue;

                    if (rectangle.IntersectsWith(rectangles[index]))
                        return true;
                }
            }

            return false;
        }

        public void AddRectangle(Rectangle rectangle)
        {
            var index = rectangles.Count;

            rectangles.Add(rectangle);

            foreach (var cell in GetCells(rectangle))
            {
                if (!rectangleMap.TryGetValue(cell, out var indices))
                {
                    indices = new List<int>();
                    rectangleMap.Add(cell, indices);
                }

                indices.Add(index);
            }
        }

        private static IEnumerable<(int X, int Y)> GetCells(Rectangle rectangle)
        {
            var leftCell = GetCellIndex(rectangle.Left);

            var rightCell = GetCellIndex((long)rectangle.X + 
                                        rectangle.Width - 1);

            var topCell = GetCellIndex(rectangle.Top);

            var bottomCell = GetCellIndex((long)rectangle.Y 
                                    + rectangle.Height - 1);

            for (var x = leftCell; x <= rightCell; x++)
            {
                for (var y = topCell; y <= bottomCell; y++)
                {
                    yield return (x, y);
                }
            }
        }

        private static int GetCellIndex(long coordinate)
        {
            var index = coordinate / CellSize;

            if (coordinate % CellSize < 0)
                index--;

            return (int)index;
        }
    }
}
