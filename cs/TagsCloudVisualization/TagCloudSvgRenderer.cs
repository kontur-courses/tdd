using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Net;
using System.Text;

namespace TagsCloudVisualization;

public static class TagCloudSvgRenderer
{
    private const int Padding = 40;
    private const int HeaderHeight = 64;
    private const int FooterHeight = 36;

    private static readonly Color[] Colors =
    {
        Color.RoyalBlue,
        Color.MediumPurple,
        Color.Teal,
        Color.DarkGoldenrod,
        Color.DeepPink,
        Color.Indigo
    };

    public static void Save(IReadOnlyList<Rectangle> rectangles, string filePath, string title)
    {
        ArgumentNullException.ThrowIfNull(rectangles);

        foreach (var rectangle in rectangles)
        {
            if (rectangle.Width <= 0 || rectangle.Height <= 0)
                throw new ArgumentException("Rectangle dimensions must be positive", nameof(rectangles));
        }

        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var left = 0;
        var top = 0;
        var right = 0;
        var bottom = 0;

        if (rectangles.Count > 0)
        {
            var firstRectangle = rectangles[0];

            left = firstRectangle.Left;
            top = firstRectangle.Top;
            right = firstRectangle.Right;
            bottom = firstRectangle.Bottom;

            for (var i = 1; i < rectangles.Count; i++)
            {
                var rectangle = rectangles[i];

                left = Math.Min(left, rectangle.Left);
                top = Math.Min(top, rectangle.Top);
                right = Math.Max(right, rectangle.Right);
                bottom = Math.Max(bottom, rectangle.Bottom);
            }
        }

        var width = right - left + Padding * 2;
        var height = bottom - top + Padding * 2 + HeaderHeight + FooterHeight;

        var svg = new StringBuilder();

        AppendBackground(svg, width, height);
        AppendHeader(svg, title, rectangles.Count);
        AppendRectangles(svg, rectangles, left, top);
        AppendFooter(svg, height);

        var fullPath = Path.GetFullPath(filePath);
        var directory = Path.GetDirectoryName(fullPath);

        if (directory is not null)
            Directory.CreateDirectory(directory);

        File.WriteAllText(
            fullPath,
            svg.ToString(),
            new UTF8Encoding(false));
    }

    private static string ToHtmlColor(Color color)
    {
        return $"#{color.R:X2}{color.G:X2}{color.B:X2}";
    }

    private static void AppendBackground(StringBuilder svg, int width, int height)
    {
        svg.AppendLine($"""
                        <svg xmlns="http://www.w3.org/2000/svg"
                             width="{width}" height="{height}"
                             viewBox="0 0 {width} {height}">
                          <defs>
                            <pattern id="dots" width="24" height="24" patternUnits="userSpaceOnUse">
                              <circle cx="2" cy="2" r="1" fill="#CBD5E1"/>
                            </pattern>
                          </defs>
                          <rect width="100%" height="100%" fill="#F8FAFC"/>
                          <rect width="100%" height="100%" fill="url(#dots)" opacity="0.55"/>
                        """);
    }

    private static void AppendHeader(StringBuilder svg, string title, int rectangleCount)
    {
        svg.AppendLine($"""
                          <text x="{Padding}" y="34"
                                font-family="sans-serif"
                                font-size="21" font-weight="600" fill="#1E293B">
                            {WebUtility.HtmlEncode(title)}
                          </text>
                          <text x="{Padding}" y="54"
                                font-family="sans-serif"
                                font-size="12" fill="#64748B">
                            {rectangleCount} rectangles · bounding-box layout
                          </text>
                        """);
    }

    private static void AppendRectangles(StringBuilder svg, IReadOnlyList<Rectangle> rectangles, int left, int top)
    {
        for (var i = 0; i < rectangles.Count; i++)
            AppendRectangle(svg, rectangles[i], i, left, top);
    }

    private static void AppendRectangle(StringBuilder svg, Rectangle rectangle, int index, int left, int top)
    {
        var x = rectangle.X - left + Padding;
        var y = rectangle.Y - top + Padding + HeaderHeight;
        var color = ToHtmlColor(Colors[index % Colors.Length]);

        svg.AppendLine($"""
                          <rect x="{x}" y="{y}"
                                width="{rectangle.Width}" height="{rectangle.Height}"
                                rx="5" fill="{color}" fill-opacity="0.88"
                                stroke="#FFFFFF" stroke-width="1.5"/>
                        """);
    }

    private static void AppendFooter(StringBuilder svg, int height)
    {
        svg.AppendLine($"""
                          <text x="{Padding}" y="{height - 16}"
                                font-family="sans-serif"
                                font-size="11" fill="#94A3B8">
                            Tags Cloud Visualization
                          </text>
                        </svg>
                        """);
    }
}
