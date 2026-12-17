using System.IO;
using System.Text.Json;

namespace Chotam.Desktop;

public static class DocumentFileService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static void Save(DocumentModel document, string path)
    {
        ArgumentNullException.ThrowIfNull(document);
        ArgumentException.ThrowIfNullOrWhiteSpace(path);

        var file = new ChotamDocumentFile
        {
            Format = "CHOTAM",
            FormatVersion = 1,
            Id = document.Id,
            Name = document.Name,
            PageWidth = document.PageWidth,
            PageHeight = document.PageHeight,
            Pages = document.Pages.Select(page => new ChotamPageFile
            {
                Id = page.Id,
                Number = page.Number,
                TextFrames = page.TextFrames.Select(frame => new ChotamTextFrameFile
                {
                    Id = frame.Id,
                    X = frame.X,
                    Y = frame.Y,
                    Width = frame.Width,
                    Height = frame.Height,
                    Text = frame.Text
                }).ToList()
            }).ToList()
        };

        var fullPath = Path.GetFullPath(path);
        var directory = Path.GetDirectoryName(fullPath);
        if (!string.IsNullOrEmpty(directory))
            Directory.CreateDirectory(directory);

        var json = JsonSerializer.Serialize(file, JsonOptions);
        var temporaryPath = fullPath + ".tmp";
        File.WriteAllText(temporaryPath, json);
        File.Move(temporaryPath, fullPath, overwrite: true);
    }

    public static DocumentModel Load(string path)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(path);
        var json = File.ReadAllText(path);
        var file = JsonSerializer.Deserialize<ChotamDocumentFile>(json, JsonOptions)
            ?? throw new InvalidDataException("קובץ המסמך ריק או אינו תקין.");

        if (!string.Equals(file.Format, "CHOTAM", StringComparison.Ordinal))
            throw new InvalidDataException("הקובץ אינו מסמך CHOTAM.");
        if (file.FormatVersion != 1)
            throw new InvalidDataException($"גרסת קובץ לא נתמכת: {file.FormatVersion}.");
        if (file.PageWidth <= 0 || file.PageHeight <= 0)
            throw new InvalidDataException("מידות העמוד בקובץ אינן תקינות.");
        if (file.Pages.Count == 0)
            throw new InvalidDataException("המסמך חייב להכיל לפחות עמוד אחד.");

        var document = new DocumentModel
        {
            Id = file.Id == Guid.Empty ? Guid.NewGuid() : file.Id,
            Name = string.IsNullOrWhiteSpace(file.Name) ? "ללא שם" : file.Name,
            PageWidth = file.PageWidth,
            PageHeight = file.PageHeight
        };

        foreach (var pageFile in file.Pages)
        {
            var page = new PageModel
            {
                Id = pageFile.Id == Guid.Empty ? Guid.NewGuid() : pageFile.Id,
                Number = pageFile.Number > 0 ? pageFile.Number : document.Pages.Count + 1
            };

            foreach (var frameFile in pageFile.TextFrames)
            {
                if (frameFile.Width <= 0 || frameFile.Height <= 0)
                    continue;

                page.TextFrames.Add(new TextFrameModel
                {
                    Id = frameFile.Id == Guid.Empty ? Guid.NewGuid() : frameFile.Id,
                    X = Math.Max(0, frameFile.X),
                    Y = Math.Max(0, frameFile.Y),
                    Width = frameFile.Width,
                    Height = frameFile.Height,
                    Text = frameFile.Text ?? string.Empty
                });
            }

            document.Pages.Add(page);
        }

        return document;
    }
}

public sealed class ChotamDocumentFile
{
    public string Format { get; set; } = "CHOTAM";
    public int FormatVersion { get; set; } = 1;
    public Guid Id { get; set; }
    public string Name { get; set; } = "ללא שם";
    public double PageWidth { get; set; } = 500;
    public double PageHeight { get; set; } = 690;
    public List<ChotamPageFile> Pages { get; set; } = [];
}

public sealed class ChotamPageFile
{
    public Guid Id { get; set; }
    public int Number { get; set; }
    public List<ChotamTextFrameFile> TextFrames { get; set; } = [];
}

public sealed class ChotamTextFrameFile
{
    public Guid Id { get; set; }
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public string Text { get; set; } = string.Empty;
}
