using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization;

public sealed class ArchimedeanSpiral
{
    private const int MAX_CANDIDATES = 100_000_000;

    private readonly Point _center;
    private readonly double _spiralStep;
    private readonly double _radiusOffset;
    private readonly int _maxCandidates;

    public ArchimedeanSpiral(
        Point center,
        double spiralStep,
        double radiusOffset,
        int maxCandidates = MAX_CANDIDATES)
    {
        if (maxCandidates <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxCandidates), "Max canditates must be positive");

        _center = center;
        _spiralStep = spiralStep;
        _radiusOffset = radiusOffset;
        _maxCandidates = maxCandidates;
    }

    public IEnumerable<Point> Generate()
    {
        var angle = 0.0;
        for (var i = 0; i < _maxCandidates; i++)
        {
            var radius = _radiusOffset * angle;
            yield return new Point(
                _center.X + (int)(radius * Math.Cos(angle)),
                _center.Y + (int)(radius * Math.Sin(angle)));
            angle += _spiralStep;
        }
    }
}