using System.Text.Json;
using TagsCloudVisualization;

// Ищем папку проекта среди родительских папок сборки, чтобы читать актуальный конфиг при запуске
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

// Если сборка находится вне папки проекта, берём файл конфига рядом с ней
var settingsDirectory = directory?.FullName ?? AppContext.BaseDirectory;
var settingsPath = Path.Combine(settingsDirectory, "appsettings.json");
var settings = JsonSerializer.Deserialize<CloudConfig>(File.ReadAllText(settingsPath))
    ?? throw new InvalidDataException("appsettings.json must contain generator settings.");

var outputDirectory = args.Length == 0
    ? Path.GetFullPath(settings.OutputDirectory, settingsDirectory)
    : Path.GetFullPath(args[0]);
Directory.CreateDirectory(outputDirectory);

// Используем одну последовательность случайных чисел для всех раскладок, чтобы результат воспроизводился
var random = new Random(settings.RandomSeed);
foreach (var layout in settings.Layouts)
{
    var rectangles = LayoutGenerator.CreateRectangles(settings.Center, layout, random);
    var path = Path.Combine(outputDirectory, layout.FileName);
    CloudImage.Save(path, rectangles, layout.Colors, settings.Image);
}