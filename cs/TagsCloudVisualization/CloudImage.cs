using System.Drawing;
using System.Xml.Linq;

namespace TagsCloudVisualization;

public static class CloudImage
{
    private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

    public static void Save(string path, Rectangle[] rectangles, string[] colors, ImageConfig settings)
    {
        var bounds = rectangles.Aggregate(Rectangle.Union);
        bounds.Inflate(settings.Padding, settings.Padding);

        var image = new XElement(Svg + "svg",
            new XAttribute("width", bounds.Width),
            new XAttribute("height", bounds.Height),
            new XAttribute("viewBox", $"{bounds.X} {bounds.Y} {bounds.Width} {bounds.Height}"),
            new XAttribute("stroke", settings.Background),
            new XAttribute("stroke-width", settings.StrokeWidth),
            DrawRectangle(bounds, settings.Background));

        for (var i = 0; i < rectangles.Length; i++)
        {
            image.Add(DrawRectangle(rectangles[i], colors[i % colors.Length]));
        }

        image.Save(path);
    }

    private static XElement DrawRectangle(Rectangle rectangle, string color)
    {
        return new XElement(Svg + "rect",
            new XAttribute("x", rectangle.X),
            new XAttribute("y", rectangle.Y),
            new XAttribute("width", rectangle.Width),
            new XAttribute("height", rectangle.Height),
            new XAttribute("fill", color));
    }
}