using System;
using System.Drawing;
using System.IO;
using System.Threading.Tasks;
using NUnit.Framework;
using VerifyNUnit;
using VerifyTests;

namespace TagsCloudVisualization.Tests;

public class TagCloudSvgRendererTests
{
    [Test]
    public async Task ShouldSaveCanvas_WhenNoRectanglesAreProvided()
    {
        var filePath = Path.Combine(
            TestContext.CurrentContext.WorkDirectory,
            $"{Guid.NewGuid():N}.svg");

        try
        {
            TagCloudSvgRenderer.Save(
                Array.Empty<Rectangle>(),
                filePath,
                "Empty cloud");

            await Verifier.VerifyFile(filePath);
        }
        finally
        {
            if (File.Exists(filePath))
                File.Delete(filePath);
        }
    }
}