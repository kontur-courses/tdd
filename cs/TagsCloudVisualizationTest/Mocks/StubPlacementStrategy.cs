using System.Drawing;
using TagsCloudVisualization.Abstractions;

namespace TagsCloudVisualizationTest
{
    public partial class CircularCloudLayouterTests
    {
        private sealed class StubPlacementStrategy : IPlacementStrategy
        {
            private readonly Rectangle result;

            public StubPlacementStrategy(Rectangle result) => this.result = result;

            public List<List<Rectangle>> PlacedOnEachCall { get; } = new();

            public Rectangle FindPosition(Size size, List<Rectangle> placed, ISpiral spiral)
            {
                PlacedOnEachCall.Add(placed.ToList());
                return result;
            }
        }
    }
}
