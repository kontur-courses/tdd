using System.Drawing;

namespace TagsCloudVisualization;

public static class RandomRectangleGenerator
{
    private const int MinRandomWidth = 5;
    private const int MinRandomHeight = 5;
    private const int MaxRandomHeight = 50;
    private const int MaxRandomWidth = 50;
    
    public static Size Generate(Random random)
    {
        return new Size( 
            random.Next(MinRandomWidth, MaxRandomWidth + 1), 
            random.Next(MinRandomHeight, MaxRandomHeight + 1));
    }
}