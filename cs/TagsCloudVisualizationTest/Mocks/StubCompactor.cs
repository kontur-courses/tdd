using System.Drawing;
using TagsCloudVisualization.Abstractions;

namespace TagsCloudVisualizationTest
{
    public partial class CircularCloudLayouterTests
    {
        private sealed class StubCompactor : ICentripetalCompactor
        {
            private readonly Rectangle result;

            public StubCompactor(Rectangle result) => this.result = result;

            public Rectangle Compact(Rectangle candidate, List<Rectangle> placed, Point center) => result;
        }
    }
}
