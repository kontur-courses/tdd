using System;
using System.Collections.Generic;
using System.Drawing;
using FluentAssertions;
using NUnit.Framework;

namespace TagsCloudVisualization.Tests;

[TestFixture]
public sealed class RectangleGridTests
{
    private const int CellSize = 10;

    private RectangleGrid grid;

    [SetUp]
    public void SetUp()
    {
        grid = new RectangleGrid(CellSize);
    }

    [TestCase(0)]
    [TestCase(-1)]
    public void Constructor_ShouldThrow_WhenCellSizeIsNotPositive(int cellSize)
    {
        var act = () => new RectangleGrid(cellSize);

        act.Should()
            .Throw<ArgumentOutOfRangeException>()
            .WithParameterName("cellSize")
            .WithMessage("Cell size must be positive*");
    }

    [Test]
    public void IntersectsWithAny_ShouldReturnFalse_WhenNothingIsAdded()
    {
        var intersects = grid.IntersectsWithAny(new Rectangle(0, 0, 10, 10));

        intersects.Should().BeFalse();
    }

    [TestCaseSource(nameof(IntersectingRectanglesCases))]
    public void IntersectsWithAny_ShouldReturnTrue_WhenRectanglesIntersect(Rectangle added, Rectangle checkedRectangle)
    {
        grid.Add(added);

        var intersects = grid.IntersectsWithAny(checkedRectangle);

        intersects.Should().BeTrue();
    }

    [TestCaseSource(nameof(NotIntersectingRectanglesCases))]
    public void IntersectsWithAny_ShouldReturnFalse_WhenRectanglesDoNotIntersect(Rectangle added,
        Rectangle checkedRectangle)
    {
        grid.Add(added);

        var intersects = grid.IntersectsWithAny(checkedRectangle);

        intersects.Should().BeFalse();
    }

    [Test]
    public void IntersectsWithAny_ShouldCheckAllAddedRectangles()
    {
        grid.Add(new Rectangle(0, 0, 5, 5));
        grid.Add(new Rectangle(50, 50, 5, 5));
        grid.Add(new Rectangle(-50, -50, 5, 5));

        var intersects = grid.IntersectsWithAny(new Rectangle(52, 52, 1, 1));

        intersects.Should().BeTrue();
    }

    private static IEnumerable<TestCaseData> IntersectingRectanglesCases()
    {
        yield return new TestCaseData(new Rectangle(1, 1, 5, 5), new Rectangle(3, 3, 5, 5))
            .SetName("{m}(in one cell)");
        yield return new TestCaseData(new Rectangle(0, 0, 100, 100), new Rectangle(90, 90, 5, 5))
            .SetName("{m}(added rectangle covers many cells)");
        yield return new TestCaseData(new Rectangle(95, 95, 3, 3), new Rectangle(0, 0, 100, 100))
            .SetName("{m}(checked rectangle covers many cells)");
        yield return new TestCaseData(new Rectangle(-25, -25, 10, 10), new Rectangle(-20, -20, 10, 10))
            .SetName("{m}(negative coordinates)");
    }

    private static IEnumerable<TestCaseData> NotIntersectingRectanglesCases()
    {
        yield return new TestCaseData(new Rectangle(0, 0, 3, 3), new Rectangle(6, 6, 3, 3))
            .SetName("{m}(apart in one cell)");
        yield return new TestCaseData(new Rectangle(0, 0, 5, 5), new Rectangle(5, 0, 5, 5))
            .SetName("{m}(touching sides in one cell)");
        yield return new TestCaseData(new Rectangle(0, 0, 10, 10), new Rectangle(10, 10, 10, 10))
            .SetName("{m}(touching corners in neighbour cells)");
        yield return new TestCaseData(new Rectangle(-10, -10, 10, 10), new Rectangle(0, 0, 10, 10))
            .SetName("{m}(touching corners at zero)");
    }
}
