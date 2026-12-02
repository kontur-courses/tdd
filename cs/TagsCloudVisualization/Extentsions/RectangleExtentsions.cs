using System.Drawing;


namespace TagsCloudVisualization.Extentions
{
    public static class RectangleExtentsions
    {
        public static int CenterX(this Rectangle rectangle) => rectangle.X + rectangle.Width / 2;

        public static int CenterY(this Rectangle rectangle) => rectangle.Y + rectangle.Height / 2;

    }
}
