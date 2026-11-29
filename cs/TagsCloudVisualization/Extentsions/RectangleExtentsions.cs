using System.Drawing;


namespace TagsCloudVisualization.Extentions
{
    public static class RectangleExtentsions
    {
        public static int CenterX(this Rectangle rectangle) => rectangle.X + rectangle.Width / 2;

        public static int CenterY(this Rectangle rectangle) => rectangle.Y + rectangle.Height / 2;

        // Стоит ли этот метод выделять в Extention метод или лучше его оставить в CentripetalCOmpactor как обычный метод?  
        public static Rectangle TryShift(this Rectangle rectangle, List<Rectangle> placed, int dx, int dy)
        {
            var shifted = rectangle;
            shifted.Offset(dx, dy);

            return placed.Any(other => other.IntersectsWith(shifted)) ? rectangle : shifted;
        }
    }
}
