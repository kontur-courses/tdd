using System.Drawing;
using TagsCloudVisualization.Abstractions;

namespace TagsCloudVisualizationTest.Mocks
{
    public partial class TagsCloudVisualizationTest
    {
        private sealed class FakeSpiral : ISpiral
        {
            private readonly Point[] points;

            public FakeSpiral(params Point[] points) => this.points = points;

            public IEnumerable<Point> GetPoints() => points;
        }
    }
}


