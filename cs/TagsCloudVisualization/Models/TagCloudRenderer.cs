using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using SkiaSharp;


namespace TagsCloudVisualization.Models
{
    public static class TagCloudRenderer
    {
        private const int Margin = 40;

        private static readonly SKColor[] Colors =
        {
            new SKColor(176, 196, 222), // LightSteelBlue
            new SKColor(135, 206, 250), // LightSkyBlue
            new SKColor(255, 160, 122), // LightSalmon
            new SKColor(144, 238, 144), // LightGreen
            new SKColor(221, 160, 221), // Plum
            new SKColor(240, 230, 140)  // Khaki
        };

        public static void Save(List<Rectangle> rectangles,Point center,
                                string filePath)
        {
            if (rectangles.Count() == 0)
                throw new ArgumentException("Empty rectangles colection");
            if (rectangles == null)
                throw new NullReferenceException("Null rectangles collection");


            var minX = Math.Min(center.X, rectangles.Min(r => r.Left));
            var minY = Math.Min(center.Y, rectangles.Min(r => r.Top));
            var maxX = Math.Max(center.X, rectangles.Max(r => r.Right));
            var maxY = Math.Max(center.Y, rectangles.Max(r => r.Bottom));

            var imageWidth = maxX - minX + Margin * 2;
            var imageHeight = maxY - minY + Margin * 2;

            var imageInfo = new SKImageInfo(imageWidth, imageHeight);

            using var surface = SKSurface.Create(imageInfo);

            var canvas = surface.Canvas;

            canvas.Clear();

            using var strokePaint = new SKPaint //рисовалка прямоугольников
            {
                Color = SKColors.DarkSlateGray,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1
            };

            using var fillPaint = new SKPaint //рисовалка внутренностей прямоугольников
            {
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };

            for ( var i = 0; i < rectangles.Count;i++ )
            {
                var rectangle = rectangles[i];

                var left = (float)((long)rectangle.X - minX + Margin);
                var top = (float)((long)rectangle.Y - minY + Margin);

                var drawingRectangle = new SKRect(
                    left,
                    top,
                    left + rectangle.Width,
                    top + rectangle.Height);

                fillPaint.Color = Colors[i % Colors.Length];

                canvas.DrawRect(drawingRectangle, fillPaint);
                canvas.DrawRect(drawingRectangle, strokePaint);
            }

            var centerX = (float)((long)center.X - minX + Margin);
            var centerY = (float)((long)center.Y - minY + Margin);

            using var centerPaint = new SKPaint
            {
                Color = SKColors.Red,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 2
            };

            canvas.DrawLine(
                centerX - 7, centerY,
                centerX + 7, centerY,
                centerPaint);

            canvas.DrawLine(
                centerX, centerY - 7,
                centerX, centerY + 7,
                centerPaint);

            using var image = surface.Snapshot();

            using var encodedImage = image.Encode(
                SKEncodedImageFormat.Png,
                100);

            if (encodedImage == null)
                throw new InvalidOperationException("Could not encode image as PNG.");

            var fullPath = Path.GetFullPath(filePath);
            var directory = Path.GetDirectoryName(fullPath);

            if (directory != null)
                Directory.CreateDirectory(directory);

            using var output = File.Create(fullPath);

            encodedImage.SaveTo(output);
        }
    }
}
