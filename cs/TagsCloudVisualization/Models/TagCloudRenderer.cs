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
            ValidateArguments(rectangles, filePath);

            var bounds = CalculateBounds(rectangles, center);

            var imageInfo = CreateImageInfo(bounds);

            using var surface = SKSurface.Create(imageInfo);

            var canvas = surface.Canvas;

            canvas.Clear(SKColors.White);

            DrawRectangles(canvas, rectangles, bounds);
            DrawCenter(canvas, center, bounds);

            SaveImage(surface, filePath);
        }

        private static void ValidateArguments(List<Rectangle> rectangles, string filePath)
        {
            if (rectangles == null)
                throw new NullReferenceException("Null rectangles collection");

            if (rectangles.Count() == 0)
                throw new ArgumentException("Empty rectangles collection");

            if (string.IsNullOrWhiteSpace(filePath))
                throw new ArgumentException("File path cant be empty");

            foreach (var rectangle in rectangles)
            {
                if (rectangle.Width <= 0 || rectangle.Height <= 0)
                    throw new ArgumentException("Rectangles must have positive dimensions");
            }
        }

        private static (long MinX,long MinY, long MaxX,long MaxY) 
            CalculateBounds(
               List<Rectangle> rectangles,Point center)
        {
            long minX = center.X;
            long minY = center.Y;
            long maxX = center.X;
            long maxY = center.Y;

            foreach (var rectangle in rectangles)
            {
                minX = Math.Min(minX, rectangle.X);
                minY = Math.Min(minY, rectangle.Y);

                maxX = Math.Max(maxX, (long)rectangle.X + rectangle.Width);
                maxY = Math.Max(maxY, (long)rectangle.Y + rectangle.Height);
            }

            return (minX, minY, maxX, maxY);
        }

        private static SKImageInfo CreateImageInfo(
            (long MinX, long MinY, long MaxX, long MaxY) bounds)
        {
            var width = checked(
                (int)(bounds.MaxX - bounds.MinX + Margin * 2L));

            var height = checked(
                (int)(bounds.MaxY - bounds.MinY + Margin * 2L));

            return new SKImageInfo(width, height);
        }

        private static void DrawRectangles(SKCanvas canvas, List<Rectangle> rectangles,
            (long MinX, long MinY, long MaxX, long MaxY) bounds)
        {
            using var fillPaint = new SKPaint
            {
                IsAntialias = true,
                Style = SKPaintStyle.Fill
            };

            using var strokePaint = new SKPaint
            {
                Color = SKColors.DarkSlateGray,
                IsAntialias = true,
                Style = SKPaintStyle.Stroke,
                StrokeWidth = 1
            };

            for (var i = 0; i < rectangles.Count; i++)
            {
                var rectangle = rectangles[i];

                var left = (float)(rectangle.X - bounds.MinX + Margin);

                var top = (float)(rectangle.Y - bounds.MinY + Margin);

                var drawingRectangle = new SKRect
                    (
                    left, top,
                    left + rectangle.Width,
                    top + rectangle.Height
                    );

                fillPaint.Color = Colors[i % Colors.Length];

                canvas.DrawRect(drawingRectangle, fillPaint);
                canvas.DrawRect(drawingRectangle, strokePaint);
            }
        }

        private static void DrawCenter(
            SKCanvas canvas,
            Point center,
            (long MinX, long MinY, long MaxX, long MaxY) bounds)
        {
            var centerX = (float)(
                center.X - bounds.MinX + Margin);

            var centerY = (float)(
                center.Y - bounds.MinY + Margin);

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
        }

        private static void SaveImage(SKSurface surface, string filePath)
        {
            using var image = surface.Snapshot();

            using var encodedImage = 
                image.Encode(SKEncodedImageFormat.Png,100);

            var fullPath = Path.GetFullPath(filePath);
            var directory = Path.GetDirectoryName(fullPath);

            if (directory != null)
                Directory.CreateDirectory(directory);

            using var output = File.Create(fullPath);

            encodedImage.SaveTo(output);
        }
    }
}

