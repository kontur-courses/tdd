using System.Drawing;

namespace TagsCloudVisualization;

public class CircularCloudLayouter
{
    private readonly Point center;
    private readonly List<Rectangle> cloudRectangles = new();
    private readonly double spiralStep;
    private readonly double radiusOffset;
    private readonly int indent;
    private double spiralShift;

    public Point Center => center;
    public IReadOnlyList<Rectangle> CloudRectangles => cloudRectangles.AsReadOnly();
    public int Indent => indent;

    /// <summary>
    /// <param name="center">Coordinates of the tag cloud center</param>
    /// <param name="spiralStep">The step of the spiral along which the tags will be placed</param>
    /// <param name="radiusOffset">The coefficient that determines the distance between the turns of the spiral</param>
    /// <param name="indent">Indentation between tags</param>
    /// </summary>
    public CircularCloudLayouter(Point center, double spiralStep = 0.05, double radiusOffset = 3.0, int indent = 0)
    {
        if (spiralStep <= 0)
            throw new ArgumentException("Spiral step must be positive");
        if (radiusOffset <= 0)
            throw new ArgumentException("radiusOffset step must be positive");
        if (indent < 0)
            throw new ArgumentException("indent must be non-negative");

        this.center = center;
        this.spiralStep = spiralStep;
        this.radiusOffset = radiusOffset;
        this.indent = indent;
    }

    public Rectangle PutNextRectangle(Size rectangleSize)
    {
        CheckRectangleSize(rectangleSize);
        if (cloudRectangles.Count == 0)
        {
            var firstRectangle = CreateRectangleWithCenter(center, rectangleSize);
            cloudRectangles.Add(firstRectangle);
            return firstRectangle;
        }

        for (;; spiralShift += spiralStep)
        {
            var radius = radiusOffset * spiralShift;
            var candidateCenter = new Point(
                center.X + (int)(radius * Math.Cos(spiralShift)),
                center.Y + (int)(radius * Math.Sin(spiralShift)));

            var candidate = CreateRectangleWithCenter(candidateCenter, rectangleSize);
            if (IntersectsAny(candidate))
            {
                continue;
            }

            candidate = CompactRectangle(candidate, rectangleSize);

            cloudRectangles.Add(candidate);
            return candidate;
        }
    }

    public CircularCloudLayouter WithRectangle(Size rectangleSize)
    {
        CheckRectangleSize(rectangleSize);
        PutNextRectangle(rectangleSize);
        return this;
    }

    private static Rectangle CreateRectangleWithCenter(Point center, Size size)
    {
        var location = new Point((int)Math.Round(center.X - size.Width / 2.0), (int)Math.Round(center.Y - size.Height / 2.0));
        return new Rectangle(location, size);
    }

    private bool IntersectsAny(Rectangle rectangle)
    {
        var rectangleWithIndent = new Rectangle(
            rectangle.X - indent,
            rectangle.Y - indent,
            rectangle.Width + indent * 2,
            rectangle.Height + indent * 2);
        return cloudRectangles.Any(r => r.IntersectsWith(rectangleWithIndent));
    }

    private Rectangle CompactRectangle(Rectangle rectangle, Size size)
    {
        var rectangleXCenter = rectangle.X + rectangle.Width / 2.0;
        var rectangleYCenter = rectangle.Y + rectangle.Height / 2.0;
        var dx = center.X - rectangleXCenter;
        var dy = center.Y - rectangleYCenter;
        var distanceToCenter = Math.Sqrt(dx * dx + dy * dy);
        if (distanceToCenter < 1) return rectangle;

        var ux = dx / distanceToCenter;
        var uy = dy / distanceToCenter;

        var maxFree = 0.0;
        var binStep = distanceToCenter / 2.0;
        while (binStep >= 1)
        {
            var candidateStep = maxFree + binStep;
            var nextXCenter = rectangleXCenter + ux * candidateStep;
            var nextYCenter = rectangleYCenter + uy * candidateStep;
            var nextRectangle = CreateRectangleWithCenter(new Point((int)nextXCenter, (int)nextYCenter), size);

            if (!IntersectsAny(nextRectangle))
            {
                maxFree = candidateStep;
            }
            binStep /= 2.0;
        }

        return CreateRectangleWithCenter(new Point((int)(rectangleXCenter + ux * maxFree), (int)(rectangleYCenter + uy * maxFree)), size);
    }

    private void CheckRectangleSize(Size size)
    {
        if (size.Width <= 0 || size.Height <= 0)
            throw new ArgumentException($"Rectangle size must be positive");
    }
}
