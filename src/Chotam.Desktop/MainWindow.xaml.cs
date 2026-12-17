using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Shapes;

namespace Chotam.Desktop;

public partial class MainWindow : Window
{
    private enum WorkspaceTool
    {
        Selection,
        DirectSelection,
        TextFrame,
        Rectangle,
        Ellipse,
        Hand,
        Zoom
    }

    private readonly DocumentModel _document = DocumentModel.CreateUntitled();
    private WorkspaceTool _activeTool = WorkspaceTool.Selection;
    private Point _dragStart;
    private Border? _framePreview;
    private int _frameNumber;

    public MainWindow()
    {
        InitializeComponent();
        Loaded += (_, _) => AddPageGuides();
        SetStatus("סביבת העבודה נטענה. בחר בכלי מסגרת טקסט וגרור על העמוד.");
    }

    private void SetStatus(string message) => StatusText.Text = message;

    private void SetTool(WorkspaceTool tool, string message)
    {
        _activeTool = tool;
        SetStatus(message);
        Mouse.OverrideCursor = tool switch
        {
            WorkspaceTool.TextFrame or WorkspaceTool.Rectangle or WorkspaceTool.Ellipse => Cursors.Cross,
            WorkspaceTool.Hand => Cursors.Hand,
            WorkspaceTool.Zoom => Cursors.SizeAll,
            _ => Cursors.Arrow
        };
    }

    private void AddPageGuides()
    {
        var guide = new Rectangle
        {
            Width = 396,
            Height = 580,
            Stroke = new SolidColorBrush(Color.FromRgb(220, 80, 150)),
            StrokeThickness = 0.8,
            StrokeDashArray = new DoubleCollection { 3, 3 },
            IsHitTestVisible = false
        };
        Canvas.SetLeft(guide, 52);
        Canvas.SetTop(guide, 55);
        PageCanvas.Children.Add(guide);
    }

    private void PageCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_activeTool != WorkspaceTool.TextFrame)
            return;

        _dragStart = e.GetPosition(PageCanvas);
        _framePreview = new Border
        {
            BorderBrush = new SolidColorBrush(Color.FromRgb(213, 138, 50)),
            BorderThickness = new Thickness(1),
            Background = new SolidColorBrush(Color.FromArgb(22, 213, 138, 50)),
            IsHitTestVisible = false
        };
        Canvas.SetLeft(_framePreview, _dragStart.X);
        Canvas.SetTop(_framePreview, _dragStart.Y);
        PageCanvas.Children.Add(_framePreview);
        PageCanvas.CaptureMouse();
        e.Handled = true;
    }

    private void PageCanvas_MouseMove(object sender, MouseEventArgs e)
    {
        if (_framePreview is null || e.LeftButton != MouseButtonState.Pressed)
            return;

        var current = e.GetPosition(PageCanvas);
        var left = Math.Min(_dragStart.X, current.X);
        var top = Math.Min(_dragStart.Y, current.Y);
        _framePreview.Width = Math.Max(1, Math.Abs(current.X - _dragStart.X));
        _framePreview.Height = Math.Max(1, Math.Abs(current.Y - _dragStart.Y));
        Canvas.SetLeft(_framePreview, left);
        Canvas.SetTop(_framePreview, top);
    }

    private void PageCanvas_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_framePreview is null)
            return;

        var current = e.GetPosition(PageCanvas);
        var left = Math.Min(_dragStart.X, current.X);
        var top = Math.Min(_dragStart.Y, current.Y);
        var width = Math.Abs(current.X - _dragStart.X);
        var height = Math.Abs(current.Y - _dragStart.Y);

        PageCanvas.Children.Remove(_framePreview);
        _framePreview = null;
        PageCanvas.ReleaseMouseCapture();

        if (width < 12 || height < 12)
        {
            SetStatus("המסגרת קטנה מדי. גרור שטח גדול יותר כדי ליצור מסגרת טקסט.");
            return;
        }

        CreateTextFrame(left, top, width, height);
        e.Handled = true;
    }

    private void CreateTextFrame(double left, double top, double width, double height)
    {
        _frameNumber++;
        var frame = new TextBox
        {
            Name = $"TextFrame{_frameNumber}",
            Text = "הקלד כאן את הטקסט…",
            AcceptsReturn = true,
            TextWrapping = TextWrapping.Wrap,
            FlowDirection = FlowDirection.RightToLeft,
            TextAlignment = TextAlignment.Right,
            FontFamily = new FontFamily("Frank Ruhl Libre"),
            FontSize = 14,
            Foreground = new SolidColorBrush(Color.FromRgb(45, 45, 45)),
            Background = new SolidColorBrush(Color.FromArgb(12, 213, 138, 50)),
            BorderBrush = new SolidColorBrush(Color.FromRgb(213, 138, 50)),
            BorderThickness = new Thickness(1),
            Padding = new Thickness(5),
            VerticalScrollBarVisibility = ScrollBarVisibility.Auto,
            HorizontalScrollBarVisibility = ScrollBarVisibility.Disabled,
            ToolTip = "מסגרת טקסט — אפשר לערוך את התוכן"
        };

        Canvas.SetLeft(frame, left);
        Canvas.SetTop(frame, top);
        frame.Width = Math.Max(50, width);
        frame.Height = Math.Max(30, height);
        PageCanvas.Children.Add(frame);
        var modelFrame = new TextFrameModel
        {
            Id = Guid.NewGuid(),
            X = left,
            Y = top,
            Width = frame.Width,
            Height = frame.Height,
            Text = frame.Text
        };
        _document.Pages[0].TextFrames.Add(modelFrame);
        frame.TextChanged += (_, _) => modelFrame.Text = frame.Text;
        frame.SizeChanged += (_, _) =>
        {
            modelFrame.Width = frame.ActualWidth;
            modelFrame.Height = frame.ActualHeight;
        };
        frame.Focus();
        frame.SelectAll();
        SetStatus($"נוצרה מסגרת טקסט {_frameNumber}. אפשר להקליד בעברית או באנגלית.");
    }

    private void SelectTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.Selection, "כלי בחירה פעיל");
    private void DirectSelectTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.DirectSelection, "כלי בחירה ישירה פעיל");
    private void TextTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.TextFrame, "כלי טקסט פעיל — גרור על העמוד ליצירת מסגרת");
    private void FrameTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.TextFrame, "כלי מסגרת טקסט פעיל — גרור על העמוד ליצירת מסגרת");
    private void RectangleTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.Rectangle, "כלי מלבן נבחר — יצירת צורות תתווסף בהמשך");
    private void EllipseTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.Ellipse, "כלי אליפסה נבחר — יצירת צורות תתווסף בהמשך");
    private void PenTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי עט — עדיין לא מחובר למנוע הצורות");
    private void HandTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.Hand, "כלי יד נבחר — גרירת משטח העבודה תתווסף בהמשך");
    private void ZoomTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.Zoom, "כלי זום נבחר — שינוי קנה מידה יתווסף בהמשך");

    private void NewDocument_Click(object sender, RoutedEventArgs e) =>
        SetStatus("יצירת מסמך חדש — אשף הגדרות מסמך יתווסף בהמשך");

    private void OpenDocument_Click(object sender, RoutedEventArgs e) =>
        SetStatus("פתיחת מסמך — מנגנון הקבצים עדיין בפיתוח");

    private void SaveDocument_Click(object sender, RoutedEventArgs e) =>
        SetStatus("שמירה — פורמט המסמך המקורי עדיין בפיתוח");

    private void SaveAsDocument_Click(object sender, RoutedEventArgs e) =>
        SetStatus("שמירה בשם — פורמט המסמך המקורי עדיין בפיתוח");

    private void ExportPdf_Click(object sender, RoutedEventArgs e) =>
        SetStatus("ייצוא PDF — מנוע הייצוא עדיין בפיתוח");

    private void Undo_Click(object sender, RoutedEventArgs e) => SetStatus("היסטוריית פעולות תתווסף יחד עם מודל המסמך");
    private void Redo_Click(object sender, RoutedEventArgs e) => SetStatus("היסטוריית פעולות תתווסף יחד עם מודל המסמך");
    private void Preferences_Click(object sender, RoutedEventArgs e) => SetStatus("חלון העדפות יתווסף בהמשך");
    private void DocumentSetup_Click(object sender, RoutedEventArgs e) => SetStatus("הגדרות מסמך יתווספו בהמשך");

    private void AddPage_Click(object sender, RoutedEventArgs e)
    {
        var page = _document.AddPage();
        PageCounterText.Text = $"עמוד 1 מתוך {_document.Pages.Count}";
        SetStatus($"נוסף עמוד {page.Number} למודל המסמך. הצגת עמודים נוספים על המשטח תתווסף בשלב הבא.");
    }

    private void ParagraphStyles_Click(object sender, RoutedEventArgs e) => DockTabs.SelectedIndex = 2;
    private void CharacterStyles_Click(object sender, RoutedEventArgs e) => DockTabs.SelectedIndex = 2;
    private void TogglePages_Click(object sender, RoutedEventArgs e) => DockTabs.SelectedIndex = 0;
    private void ToggleLayers_Click(object sender, RoutedEventArgs e) => DockTabs.SelectedIndex = 1;
    private void ToggleStyles_Click(object sender, RoutedEventArgs e) => DockTabs.SelectedIndex = 2;
    private void ShowPages_Click(object sender, RoutedEventArgs e) => DockTabs.SelectedIndex = 0;
    private void ShowLayers_Click(object sender, RoutedEventArgs e) => DockTabs.SelectedIndex = 1;
    private void ShowStyles_Click(object sender, RoutedEventArgs e) => DockTabs.SelectedIndex = 2;
    private void AddLayer_Click(object sender, RoutedEventArgs e) => SetStatus("יצירת שכבה — מודל השכבות יתווסף בהמשך");
    private void NewStyle_Click(object sender, RoutedEventArgs e) => SetStatus("יצירת סגנון — מנוע הסגנונות יתווסף בהמשך");
}
