using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TagsCloudVisualization;

public sealed class CircularCloudLayouter
{
    private readonly Point _center;
    private readonly int _indent;
    private readonly ArchimedeanSpiral _spiral;
    private readonly RectangleCompactor _compactor;
    private readonly List<Rectangle> _rectangles = new();
    private readonly IReadOnlyList<Rectangle> _readOnlyRectangles;

    public Point Center => _center;
    public IReadOnlyList<Rectangle> CloudRectangles => _readOnlyRectangles;
    public int Indent => _indent;

    public CircularCloudLayouter(Point center, double spiralStep = 0.05, double radiusOffset = 3.0, int indent = 0)
    {
        if (spiralStep <= 0)
            throw new ArgumentOutOfRangeException(nameof(spiralStep), "Spiral step must be positive.");
        if (radiusOffset <= 0)
            throw new ArgumentOutOfRangeException(nameof(radiusOffset), "Radius offset must be positive.");
        if (indent < 0)
            throw new ArgumentOutOfRangeException(nameof(indent), "Indent must be non negative.");

        _center = center;
        _indent = indent;
        _spiral = new ArchimedeanSpiral(center, spiralStep, radiusOffset);
        _compactor = new RectangleCompactor(indent);
        _readOnlyRectangles = _rectangles.AsReadOnly();
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        RectangleFactory.EnsureValid(rectangleSize);

        if (_rectangles.Count == 0)
        {
            var first = RectangleFactory.CenteredAt(rectangleSize, _center);
            _rectangles.Add(first);
            return first;
        }

        foreach (var candidateCenter in _spiral.Generate())
        {
            var candidate = RectangleFactory.CenteredAt(rectangleSize, candidateCenter);

            if (candidate.IntersectsAny(_rectangles, _indent))
                continue;

            var compacted = _compactor.Compact(candidate, _center, _rectangles);
            _rectangles.Add(compacted);
            return compacted;
        }

        throw new InvalidOperationException(
            "Could not place rectangle: Archimedean spiral exhausted. " +
            "The layout is probably too dense for the given parameters.");
    }

    public CircularCloudLayouter AddRectangle(Size rectangleSize)
    {
        PutNextRectangle(rectangleSize);
        return this;
    }
}