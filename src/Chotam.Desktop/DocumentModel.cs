namespace Chotam.Desktop;

public sealed class DocumentModel
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public string Name { get; set; } = "ללא שם";
    // WPF device-independent units (96 units per inch).
    public double PageWidth { get; set; } = 642.52;   // 17 cm
    public double PageHeight { get; set; } = 907.09;  // 24 cm
    public double MarginTop { get; set; } = 83.15;    // 2.2 cm
    public double MarginBottom { get; set; } = 83.15;
    public double MarginInside { get; set; } = 94.49; // 2.5 cm
    public double MarginOutside { get; set; } = 75.59;// 2.0 cm
    public int Columns { get; set; } = 2;
    public bool FacingPages { get; set; }
    public double ColumnGutter { get; set; } = 18.90; // 0.5 cm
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
