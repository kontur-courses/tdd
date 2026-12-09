using System.Drawing;

namespace TagsCloudVisualization.Layout
{
	public interface IRectangleCompactor
	{
		Rectangle GetCompactedRectangle(Rectangle candidate, IReadOnlyList<Rectangle> placed, Point center);
	}
}
