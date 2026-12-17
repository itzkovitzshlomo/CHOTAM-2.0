namespace Chotam.Desktop;

public sealed class DocumentModel
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "ללא שם";
    public double PageWidth { get; set; } = 500;
    public double PageHeight { get; set; } = 690;
    public List<PageModel> Pages { get; } = [];

    public static DocumentModel CreateUntitled()
    {
        var document = new DocumentModel();
        document.Pages.Add(new PageModel { Number = 1 });
        return document;
    }

    public PageModel AddPage()
    {
        var page = new PageModel { Number = Pages.Count + 1 };
        Pages.Add(page);
        return page;
    }
}

public sealed class PageModel
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public int Number { get; set; }
    public List<TextFrameModel> TextFrames { get; } = [];
}

public sealed class TextFrameModel
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public double X { get; set; }
    public double Y { get; set; }
    public double Width { get; set; }
    public double Height { get; set; }
    public string Text { get; set; } = string.Empty;
}
