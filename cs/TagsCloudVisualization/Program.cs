using System.Text.Json;
using TagsCloudVisualization;

var directory = new DirectoryInfo(AppContext.BaseDirectory);
while (directory is not null)
{
    var projectPath = Path.Combine(directory.FullName, "TagsCloudVisualization.csproj");
    if (File.Exists(projectPath))
    {
        break;
    }

    directory = directory.Parent;
}

var settingsDirectory = directory?.FullName ?? AppContext.BaseDirectory;
var settingsPath = Path.Combine(settingsDirectory, "appsettings.json");
var settings = JsonSerializer.Deserialize<CloudConfig>(File.ReadAllText(settingsPath))
    ?? throw new InvalidDataException("appsettings.json must contain generator settings.");

var outputDirectory = args.Length == 0
    ? Path.GetFullPath(settings.OutputDirectory, settingsDirectory)
    : Path.GetFullPath(args[0]);
Directory.CreateDirectory(outputDirectory);

var random = new Random(settings.RandomSeed);
foreach (var layout in settings.Layouts)
{
    var rectangles = LayoutGenerator.CreateRectangles(settings.Center, layout, random);
    var path = Path.Combine(outputDirectory, layout.FileName);
    CloudImage.Save(path, rectangles, layout.Colors, settings.Image);
}