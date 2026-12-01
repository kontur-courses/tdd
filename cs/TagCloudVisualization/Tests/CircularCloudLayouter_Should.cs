using System.Drawing;
using FluentAssertions;
using NUnit.Framework;
using NUnit.Framework.Interfaces;
using TagCloudVisualization.Geometry;
using TagCloudVisualization.Visualization;

namespace TagCloudVisualization.Tests;

[TestFixture]
public class CircularCloudLayouter_Should
{
    private const double MinDensity = 0.6;

    private const int CenterOffsetTolerance = 50;
    
    private const double MinSymmetryRatio = 0.75;
    
    private static readonly Point Center = new(1000, 1000);
    
    private CircularCloudLayouter layouter = null!;
    
    [SetUp]
    public void SetUp() => layouter = new CircularCloudLayouter(Center);
    
    [TearDown]
    public void SaveVisualizationOnFailure()
    {
        var context = TestContext.CurrentContext;
        
        if (context.Result.Outcome.Status != TestStatus.Failed || layouter.Rectangles.Count == 0) 
            return;

        var path = Path.Combine(context.WorkDirectory, $"{context.Test.Name}.png");
        var image = CloudRenderer.Render(layouter.Rectangles);
        
        var fullPath = CloudImageSaver.Save(image, path);
        Console.WriteLine($"Tag cloud visualization saved to file {fullPath}");
    }

    [Test]
    public void PutNextRectangle_FirstRectangle_IsPlacedAtCloudCenter()
    {
        var size = new Size(100, 60);

        var rect = layouter.PutNextRectangle(size);

        var cx = rect.Left + rect.Width / 2.0;
        var cy = rect.Top + rect.Height / 2.0;

        cx.Should().Be(Center.X, because: "центр первого прямоугольника по X должен совпадать с центром облака");
        cy.Should().Be(Center.Y, because: "центр первого прямоугольника по Y должен совпадать с центром облака");
    }

    [Test]
    public void PutNextRectangle_ReturnedRectangle_HasRequestedSize()
    {
        var size = new Size(120, 60);
        
        var rectangle = layouter.PutNextRectangle(size);
        
        rectangle.Width.Should().Be(size.Width, because: "ширина прямоугольника должна соответствовать запрошенному размеру");
        rectangle.Height.Should().Be(size.Height, because: "высота прямоугольника должна соответствовать запрошенному размеру");
    }

    [Test]
    public void PutNextRectangle_MultipleRectangles_DoNotIntersect()
    {
        var sizes = new[]
        {
            new Size(100, 50),
            new Size(80, 40),
            new Size(60, 60),
            new Size(120, 30),
            new Size(40, 90),
            new Size(70, 70),
            new Size(90, 40),
            new Size(50, 50)
        };
        
        var rectangles = sizes
            .Select(layouter.PutNextRectangle)
            .ToArray();
        
        for (var i = 0; i < rectangles.Length; i++)
        for (var j = i + 1; j < rectangles.Length; j++)
        {
            rectangles[i].IntersectsWith(rectangles[j]).Should().BeFalse(
                because: "прямоугольники {0} и {1} в облаке не должны пересекаться",
                i,
                j);
        }
    }

    [Test]
    public void PutNextRectangle_MultipleRectangles_ProducesApproximatelyCircularCloud()
    {
        var sizes = Enumerable
            .Range(0, 40)
            .Select(i => new Size(50, 50))
            .ToArray();
    
        var rectangles = sizes
            .Select(layouter.PutNextRectangle)
            .ToArray();
        
        var centerX = rectangles.Average(r => r.X + r.Width / 2.0);
        var centerY = rectangles.Average(r => r.Y + r.Height / 2.0);
        
        var radii = new List<double>();
        for (var i = 0; i < 8; i++)
        {
            var maxRadius = 0.0;
            foreach (var rect in rectangles)
            {
                var xs = new double[] { rect.X, rect.X + rect.Width };
                var ys = new double[] { rect.Y, rect.Y + rect.Height };
            
                foreach (var x in xs)
                {
                    foreach (var y in ys)
                    {
                        var dx = x - centerX;
                        var dy = y - centerY;
                        
                        var projection = dx * Math.Cos(i * Math.PI / 4) + dy * Math.Sin(i * Math.PI / 4);
                        if (projection > maxRadius) 
                            maxRadius = projection;
                    }
                }
            }
            radii.Add(maxRadius);
        }
        
        var symmetryRatio = radii.Min() / radii.Max();
        
        symmetryRatio.Should().BeGreaterThan(
            MinSymmetryRatio,
            because: "облако тегов должно иметь форму, близкую к кругу, с коэффициентом симметрии выше {0}",
            MinSymmetryRatio);
    }

    [Test]
    public void PutNextRectangle_MultipleRectangles_ProducesCompactCloud()
    {
        var sizes = Enumerable
            .Range(0, 40)
            .Select(i => new Size(50, 50))
            .ToArray();

        var rectangles = sizes
            .Select(layouter.PutNextRectangle)
            .ToArray();

        var rectanglesArea = rectangles.Sum(
            r => (double)r.Width * r.Height);

        var bounds = rectangles.GetBounds();

        var boundingArea = (double)bounds.Width * bounds.Height;

        var density = rectanglesArea / boundingArea;

        density.Should().BeGreaterThan(
            MinDensity,
            because: "плотность заполнения ограничивающего прямоугольника должна быть выше {0}",
            MinDensity);
    }

    [Test]
    public void PutNextRectangle_CloudIsCentered_AroundRequestedCenter()
    {
        var sizes = Enumerable
            .Range(0, 40)
            .Select(i => new Size(50, 50))
            .ToArray();
        
        var rectangles = sizes
            .Select(layouter.PutNextRectangle)
            .ToArray();
        
        var bounds = rectangles.GetBounds();
        
        var boundsCenterX = bounds.Left + bounds.Width / 2.0;
        var boundsCenterY = bounds.Top + bounds.Height / 2.0;

        boundsCenterX.Should().BeApproximately(
            Center.X,
            CenterOffsetTolerance,
            because: "центр границ облака по X должен находиться в пределах допуска {0} от центра ({1})",
            CenterOffsetTolerance,
            Center.X);
        boundsCenterY.Should().BeApproximately(
            Center.Y,
            CenterOffsetTolerance,
            because: "центр границ облака по Y должен находиться в пределах допуска {0} от центра ({1})",
            CenterOffsetTolerance,
            Center.Y);
    }
    
    [Test]
    public void PutNextRectangle_ZeroSizedRectangle_ProducesEmptyRectangle()
    {
        var rect = layouter.PutNextRectangle(new Size(0, 0));

        rect.Size.Should().Be(
            Size.Empty,
            because: "прямоугольник нулевого размера должен приводить к пустому Size.Empty");
    }
}