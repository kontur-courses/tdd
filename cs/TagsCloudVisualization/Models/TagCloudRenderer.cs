
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;

namespace TagsCloudVisualization.Models
{
    public static class TagCloudRenderer
    {
        private const int Margin = 40;

        private static readonly Color[] Colors =
        {
            Color.LightSteelBlue,
            Color.LightSkyBlue,
            Color.LightSalmon,
            Color.LightGreen,
            Color.Plum,
            Color.Khaki
        };

        public static void Save( IEnumerable<Rectangle> rectangles,Point center,
                                string filePath)
        {
            var rectangleList = rectangles.ToList();

            if (rectangleList.Count== 0)
                throw new ArgumentException();

            var minX = Math.Min(center.X, rectangleList.Min(r => r.Left));
            var minY = Math.Min(center.Y, rectangleList.Min(r => r.Top));
            var maxX = Math.Max(center.X, rectangleList.Max(r => r.Right));
            var maxY = Math.Max(center.Y, rectangleList.Max(r => r.Bottom));

            var imageWidth = maxX - minX + Margin * 2;
            var imageHeight = maxY - minY + Margin * 2;

            var bitmap = new Bitmap(imageWidth, imageHeight);
            var graphics = Graphics.FromImage(bitmap);

            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.Clear(Color.White);

            var centerX = center.X - minX + Margin;
            var centerY = center.Y - minY + Margin;

            var centerPen = new Pen(Color.Red, 2);

            graphics.
                DrawLine(
                centerPen, centerX - 7, centerY,
                centerX + 7, centerY);
            graphics.
                DrawLine(
                centerPen, centerX, centerY - 7,
                centerX, centerY + 7);
           
            for (var i = 0; i < rectangleList.Count; i++)
            {
                var rectangle = rectangleList[i];

                var drawingRectangle = 
                    new Rectangle
                    (
                    rectangle.X - minX + Margin,
                    rectangle.Y - minY + Margin,
                    rectangle.Width,
                    rectangle.Height
                    );


                var brush = new SolidBrush(Colors[i % Colors.Length]);

                var pen = new Pen(Color.DarkSlateGray, 1);

                
                graphics.FillRectangle(brush, drawingRectangle);
                graphics.DrawRectangle(pen, drawingRectangle);
            }

            var directory = Path.GetDirectoryName(
                Path.GetFullPath(filePath));

            Directory.CreateDirectory(directory!);

            bitmap.Save(filePath, ImageFormat.Png);
        }
    }
}
