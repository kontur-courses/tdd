using System.Drawing;

namespace TagsCloudVisualization;

internal sealed class SpiralCursorCache
{
    private const int CursorLimit = 256;

    private readonly Dictionary<Size, LinkedListNode<(Size Size, double NextAngle)>> cursors = [];
    private readonly LinkedList<(Size Size, double NextAngle)> recentCursors = [];

    public double GetStartAngle(Size size) =>
        cursors.TryGetValue(size, out var cursor) ? cursor.Value.NextAngle : 0.0;

    public void Remember(Size size, double nextAngle)
    {
        if (cursors.TryGetValue(size, out var cursor))
        {
            cursor.Value = (size, nextAngle);
            recentCursors.Remove(cursor);
            recentCursors.AddFirst(cursor);
            return;
        }

        if (cursors.Count == CursorLimit)
        {
            var oldest = recentCursors.Last!;
            recentCursors.RemoveLast();
            cursors.Remove(oldest.Value.Size);
        }

        cursors.Add(size, recentCursors.AddFirst((size, nextAngle)));
    }
}
