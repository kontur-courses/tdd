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

    private static readonly string[] Colors =
    {
        "#2563EB",
        "#7C3AED",
        "#0F766E",
        "#D97706",
        "#DB2777",
        "#4F46E5"
    };

    public static void Save(IReadOnlyList<Rectangle> rectangles, string filePath, string title)
    {
        ArgumentNullException.ThrowIfNull(rectangles);

        foreach (var rectangle in rectangles)
        {
            if (rectangle.Width <= 0 || rectangle.Height <= 0)
                throw new ArgumentException("Rectangle dimensions must be positive", nameof(rectangles));
        }

        if (rectangles.Count == 0)
            throw new ArgumentException("At least one rectangle is required", nameof(rectangles));

        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(title);

        var left = (long)rectangles[0].X;
        var top = (long)rectangles[0].Y;
        var right = left + rectangles[0].Width;
        var bottom = top + rectangles[0].Height;

        foreach (var rectangle in rectangles)
        {
            left = Math.Min(left, rectangle.X);
            top = Math.Min(top, rectangle.Y);
            right = Math.Max(right, (long)rectangle.X + rectangle.Width);
            bottom = Math.Max(bottom, (long)rectangle.Y + rectangle.Height);
        }

        var width = right - left + Padding * 2;
        var height = bottom - top + Padding * 2 + HeaderHeight + FooterHeight;

        var svg = new StringBuilder();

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

        svg.AppendLine($"""
              <text x="{Padding}" y="34"
                    font-family="Segoe UI, sans-serif"
                    font-size="21" font-weight="600" fill="#1E293B">
                {WebUtility.HtmlEncode(title)}
              </text>
              <text x="{Padding}" y="54"
                    font-family="Segoe UI, sans-serif"
                    font-size="12" fill="#64748B">
                {rectangles.Count} rectangles · bounding-box layout
              </text>
            """);

        for (var i = 0; i < rectangles.Count; i++)
        {
            var rectangle = rectangles[i];
            var x = (long)rectangle.X - left + Padding;
            var y = (long)rectangle.Y - top + Padding + HeaderHeight;
            var color = Colors[i % Colors.Length];

            svg.AppendLine($"""
                  <rect x="{x}" y="{y}"
                        width="{rectangle.Width}" height="{rectangle.Height}"
                        rx="5" fill="{color}" fill-opacity="0.88"
                        stroke="#FFFFFF" stroke-width="1.5"/>
                """);
        }

        svg.AppendLine($"""
              <text x="{Padding}" y="{height - 16}"
                    font-family="Segoe UI, sans-serif"
                    font-size="11" fill="#94A3B8">
                Tags Cloud Visualization
              </text>
            </svg>
            """);

        var fullPath = Path.GetFullPath(filePath);
        var directory = Path.GetDirectoryName(fullPath);

        if (directory is not null)
            Directory.CreateDirectory(directory);

        File.WriteAllText(
            fullPath,
            svg.ToString(),
            new UTF8Encoding(false));
    }
}
