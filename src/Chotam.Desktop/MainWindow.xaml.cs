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

    private DocumentModel _document = DocumentModel.CreateUntitled();
    private PageModel _activePage = null!;
    private Border PageSurface = null!;
    private Canvas PageCanvas = null!;
    private readonly Dictionary<PageModel, (Border Surface, Canvas Canvas)> _pageViews = [];
    private readonly Dictionary<TextBox, PageModel> _frameOwners = [];
    private bool _isRefreshingPageList;
    private bool _isDirty;
    private string? _currentFilePath;
    private WorkspaceTool _activeTool = WorkspaceTool.Selection;
    private Point _dragStart;
    private Border? _framePreview;
    private int _frameNumber;
    private readonly List<TextBox> _textFrameControls = [];
    private TextBox? _movingFrame;
    private TextBox? _selectedFrame;
    private Point _movePointerStart;
    private double _frameStartX;
    private double _frameStartY;
    private GridLength _dockExpandedWidth = new(290);
    private double _zoom = 1.0;
    private bool _isPanning;
    private Point _panPointerStart;
    private double _panHorizontalStart;
    private double _panVerticalStart;

    public MainWindow()
    {
        InitializeComponent();
        _activePage = _document.Pages[0];
        Loaded += (_, _) =>
        {
            RefreshPageList();
            SelectPage(_activePage);
            DrawHorizontalRuler();
            DrawVerticalRuler();
        };
        Closing += MainWindow_Closing;
        SetStatus("סביבת העבודה נטענה. בחר בכלי מסגרת טקסט וגרור על העמוד.");
    }

    private void SetStatus(string message) => StatusText.Text = message;

    private void ApplyZoom(double percent)
    {
        _zoom = Math.Clamp(percent / 100.0, 0.25, 2.0);
        foreach (var view in _pageViews.Values)
            view.Surface.LayoutTransform = new ScaleTransform(_zoom, _zoom);
        ZoomPercentText.Text = $"{Math.Round(_zoom * 100)}%";
        if (Math.Abs(ZoomSlider.Value - _zoom * 100) > 0.1)
            ZoomSlider.Value = _zoom * 100;

        ScheduleHorizontalRulerRedraw();
    }

    private void WorkspaceScrollViewer_ScrollChanged(object sender, ScrollChangedEventArgs e)
    {
        DrawHorizontalRuler();
        DrawVerticalRuler();
    }

    private void WorkspaceScrollViewer_SizeChanged(object sender, SizeChangedEventArgs e) =>
        ScheduleHorizontalRulerRedraw();

    private void ScheduleHorizontalRulerRedraw()
    {
        if (!IsLoaded)
            return;

        Dispatcher.BeginInvoke(
            System.Windows.Threading.DispatcherPriority.Loaded,
            new Action(() =>
            {
                DrawHorizontalRuler();
                DrawVerticalRuler();
            }));
    }

    private void DrawHorizontalRuler()
    {
        if (!IsLoaded || HorizontalRulerCanvas is null ||
            WorkspaceScrollViewer is null || _pageViews.Count == 0)
            return;

        var canvasWidth = Math.Max(0, HorizontalRulerCanvas.ActualWidth);
        HorizontalRulerCanvas.Children.Clear();
        if (canvasWidth <= 0)
            return;

        HorizontalRulerCanvas.Width = canvasWidth;
        var dipPerMm = 96.0 / 25.4 * _zoom;
        var pageWidthMm = _document.PageWidth * 25.4 / 96.0;

        // Draw a shared horizontal ruler across the entire visible spread.
        // The horizontal coordinate origin is the left edge of the left-hand page.
        var visiblePages = _pageViews.Values
            .Select(view => new
            {
                Surface = view.Surface,
                Origin = view.Surface.TranslatePoint(new Point(0, 0), WorkspaceScrollViewer)
            })
            .OrderBy(view => view.Origin.X)
            .ToList();

        foreach (var page in visiblePages)
        {
            var pageLeft = page.Origin.X;
            var pageRight = pageLeft + pageWidthMm * dipPerMm;
            var visibleLeft = Math.Max(0, pageLeft);
            var visibleRight = Math.Min(canvasWidth, pageRight);
            if (visibleRight <= visibleLeft)
                continue;

            HorizontalRulerCanvas.Children.Add(new System.Windows.Shapes.Line
            {
                X1 = visibleLeft,
                X2 = visibleRight,
                Y1 = 23.5,
                Y2 = 23.5,
                Stroke = new SolidColorBrush(Color.FromRgb(112, 114, 118)),
                StrokeThickness = 0.7,
                IsHitTestVisible = false
            });

            var firstMillimeter = Math.Max(0, (int)Math.Ceiling((visibleLeft - pageLeft) / dipPerMm));
            var lastMillimeter = Math.Min((int)Math.Floor(pageWidthMm), (int)Math.Floor((visibleRight - pageLeft) / dipPerMm));

            for (var mm = firstMillimeter; mm <= lastMillimeter; mm++)
            {
                var x = pageLeft + mm * dipPerMm;
                var isMajor = mm % 10 == 0;
                var isMedium = mm % 5 == 0;
                var tickHeight = isMajor ? 13 : isMedium ? 8 : 4;
                HorizontalRulerCanvas.Children.Add(new System.Windows.Shapes.Line
                {
                    X1 = x,
                    X2 = x,
                    Y1 = 23,
                    Y2 = 23 - tickHeight,
                    Stroke = isMajor
                        ? new SolidColorBrush(Color.FromRgb(224, 181, 112))
                        : new SolidColorBrush(Color.FromRgb(145, 147, 151)),
                    StrokeThickness = isMajor ? 1.0 : 0.65,
                    IsHitTestVisible = false
                });

                if (isMajor)
                {
                    var label = new TextBlock
                    {
                        Text = mm.ToString(),
                        FontSize = 9,
                        Foreground = new SolidColorBrush(Color.FromRgb(205, 207, 210)),
                        IsHitTestVisible = false
                    };
                    Canvas.SetLeft(label, x + 2);
                    Canvas.SetTop(label, 1);
                    HorizontalRulerCanvas.Children.Add(label);
                }
            }
        }

        var unitLabel = new TextBlock
        {
            Text = "מ״מ",
            FontSize = 8,
            Foreground = new SolidColorBrush(Color.FromRgb(164, 166, 170)),
            IsHitTestVisible = false
        };
        Canvas.SetRight(unitLabel, 5);
        Canvas.SetTop(unitLabel, 1);
        HorizontalRulerCanvas.Children.Add(unitLabel);
    }

    private void DrawVerticalRuler()
    {
        if (!IsLoaded || VerticalRulerCanvas is null ||
            WorkspaceScrollViewer is null || PageSurface is null ||
            !PageSurface.IsLoaded)
            return;

        var canvasHeight = Math.Max(0, VerticalRulerCanvas.ActualHeight);
        VerticalRulerCanvas.Children.Clear();
        if (canvasHeight <= 0)
            return;

        VerticalRulerCanvas.Height = canvasHeight;
        var pageOrigin = PageSurface.TranslatePoint(new Point(0, 0), WorkspaceScrollViewer);
        var pageHeightMm = _document.PageHeight * 25.4 / 96.0;
        var dipPerMm = 96.0 / 25.4 * _zoom;
        var pageBottom = pageOrigin.Y + pageHeightMm * dipPerMm;

        var baseline = new System.Windows.Shapes.Line
        {
            X1 = 23.5,
            X2 = 23.5,
            Y1 = Math.Max(0, pageOrigin.Y),
            Y2 = Math.Min(canvasHeight, pageBottom),
            Stroke = new SolidColorBrush(Color.FromRgb(112, 114, 118)),
            StrokeThickness = 0.7,
            IsHitTestVisible = false
        };
        VerticalRulerCanvas.Children.Add(baseline);

        var firstMillimeter = Math.Max(0, (int)Math.Ceiling(-pageOrigin.Y / dipPerMm));
        var lastMillimeter = Math.Min((int)Math.Floor(pageHeightMm),
            (int)Math.Ceiling((canvasHeight - pageOrigin.Y) / dipPerMm));

        for (var mm = firstMillimeter; mm <= lastMillimeter; mm++)
        {
            var y = pageOrigin.Y + mm * dipPerMm;
            var isMajor = mm % 10 == 0;
            var isMedium = mm % 5 == 0;
            var tickWidth = isMajor ? 13 : isMedium ? 8 : 4;
            var tick = new System.Windows.Shapes.Line
            {
                X1 = 23,
                X2 = 23 - tickWidth,
                Y1 = y,
                Y2 = y,
                Stroke = isMajor
                    ? new SolidColorBrush(Color.FromRgb(224, 181, 112))
                    : new SolidColorBrush(Color.FromRgb(145, 147, 151)),
                StrokeThickness = isMajor ? 1.0 : 0.65,
                IsHitTestVisible = false
            };
            VerticalRulerCanvas.Children.Add(tick);

            if (isMajor)
            {
                var label = new TextBlock
                {
                    Text = mm.ToString(),
                    Width = 22,
                    Height = 10,
                    FontSize = 8,
                    TextAlignment = TextAlignment.Center,
                    Foreground = new SolidColorBrush(Color.FromRgb(205, 207, 210)),
                    LayoutTransform = new RotateTransform(-90),
                    IsHitTestVisible = false
                };
                Canvas.SetLeft(label, 7);
                Canvas.SetTop(label, y - 11);
                VerticalRulerCanvas.Children.Add(label);
            }
        }

        var unitLabel = new TextBlock
        {
            Text = "מ״מ",
            FontSize = 7,
            Foreground = new SolidColorBrush(Color.FromRgb(164, 166, 170)),
            LayoutTransform = new RotateTransform(-90),
            IsHitTestVisible = false
        };
        Canvas.SetLeft(unitLabel, 7);
        Canvas.SetTop(unitLabel, Math.Max(2, canvasHeight - 22));
        VerticalRulerCanvas.Children.Add(unitLabel);
    }

    private void ZoomSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (PageSurface is not null && ZoomPercentText is not null)
            ApplyZoom(e.NewValue);
    }

    private void ResetZoom_Click(object sender, RoutedEventArgs e) => ApplyZoom(100);

    private void FitPage_Click(object sender, RoutedEventArgs e)
    {
        var availableWidth = WorkspaceScrollViewer.ViewportWidth - 90;
        var availableHeight = WorkspaceScrollViewer.ViewportHeight - 90;
        if (availableWidth <= 0 || availableHeight <= 0)
        {
            SetStatus("לא ניתן לחשב התאמה לפני שמסגרת העבודה נטענה.");
            return;
        }

        var spreadWidth = _document.PageWidth * 2 + 96;
        var fit = Math.Min(availableWidth / spreadWidth, availableHeight / (_document.PageHeight + 70)) * 100;
        ApplyZoom(Math.Clamp(fit, 25, 200));
        SetStatus($"העמוד הותאם לחלון העבודה ({Math.Round(_zoom * 100)}%).");
    }

    private void MarkDirty()
    {
        if (_isDirty) return;
        _isDirty = true;
        UpdateWindowTitle();
    }

    private void UpdateWindowTitle()
    {
        var name = string.IsNullOrWhiteSpace(_currentFilePath) ? _document.Name : System.IO.Path.GetFileName(_currentFilePath);
        Title = $"CHOTAM 2.0 — {name}{(_isDirty ? " *" : string.Empty)}";
    }

    private bool ConfirmDiscardOrSaveChanges()
    {
        if (!_isDirty) return true;
        var answer = MessageBox.Show(this, "יש במסמך שינויים שטרם נשמרו. האם לשמור אותם לפני שממשיכים?",
            "שינויים שלא נשמרו", MessageBoxButton.YesNoCancel, MessageBoxImage.Warning, MessageBoxResult.Yes);
        if (answer == MessageBoxResult.Cancel) return false;
        if (answer == MessageBoxResult.No) return true;
        return string.IsNullOrWhiteSpace(_currentFilePath) ? SaveAsDocument() : SaveToPath(_currentFilePath);
    }

    private void MainWindow_Closing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        if (!ConfirmDiscardOrSaveChanges()) e.Cancel = true;
    }

    private void SetTool(WorkspaceTool tool, string message)
    {
        _activeTool = tool;
        foreach (var frame in _textFrameControls)
            frame.IsReadOnly = tool is WorkspaceTool.Selection or WorkspaceTool.DirectSelection;
        SetStatus(message);
        Mouse.OverrideCursor = tool switch
        {
            WorkspaceTool.TextFrame or WorkspaceTool.Rectangle or WorkspaceTool.Ellipse => Cursors.Cross,
            WorkspaceTool.Hand => Cursors.Hand,
            WorkspaceTool.Zoom => Cursors.SizeAll,
            _ => Cursors.Arrow
        };
    }

    private void AddPageGuides(PageModel page, Canvas canvas)
    {
        var isRightHandPage = page.Number % 2 == 1;
        var leftMargin = _document.FacingPages && !isRightHandPage
            ? _document.MarginOutside : _document.MarginInside;
        var rightMargin = _document.FacingPages && !isRightHandPage
            ? _document.MarginInside : _document.MarginOutside;
        var contentWidth = _document.PageWidth - leftMargin - rightMargin;
        var contentHeight = _document.PageHeight - _document.MarginTop - _document.MarginBottom;
        var guideBrush = new SolidColorBrush(Color.FromRgb(220, 80, 150));
        var marginGuide = new Rectangle
        {
            Width = contentWidth,
            Height = contentHeight,
            Stroke = guideBrush,
            StrokeThickness = 0.8,
            StrokeDashArray = new DoubleCollection { 3, 3 },
            IsHitTestVisible = false
        };
        Canvas.SetLeft(marginGuide, leftMargin);
        Canvas.SetTop(marginGuide, _document.MarginTop);
        canvas.Children.Add(marginGuide);

        var columnWidth = (contentWidth - (_document.Columns - 1) * _document.ColumnGutter) / _document.Columns;
        for (var i = 1; i < _document.Columns; i++)
        {
            var x = leftMargin + i * columnWidth + (i - 1) * _document.ColumnGutter
                + _document.ColumnGutter / 2;
            var separator = new Line
            {
                X1 = x, X2 = x,
                Y1 = _document.MarginTop,
                Y2 = _document.MarginTop + contentHeight,
                Stroke = new SolidColorBrush(Color.FromRgb(105, 145, 190)),
                StrokeThickness = 0.7,
                StrokeDashArray = new DoubleCollection { 2, 3 },
                IsHitTestVisible = false
            };
            canvas.Children.Add(separator);
        }
    }

    private void PageCanvas_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is Canvas canvas) ActivatePageView(canvas);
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
        if (sender is Canvas canvas) ActivatePageView(canvas);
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
        if (sender is Canvas canvas) ActivatePageView(canvas);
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
        var modelFrame = new TextFrameModel
        {
            Id = Guid.NewGuid(),
            X = left,
            Y = top,
            Width = Math.Max(50, width),
            Height = Math.Max(30, height),
            Text = "הקלד כאן את הטקסט…"
        };
        _activePage.TextFrames.Add(modelFrame);
        MarkDirty();
        var frame = AddTextFrameControl(modelFrame, _activePage, PageCanvas);
        frame.Focus();
        frame.SelectAll();
        SetStatus($"נוצרה מסגרת טקסט {_frameNumber}. אפשר להקליד בעברית או באנגלית.");
    }

    private TextBox AddTextFrameControl(TextFrameModel modelFrame, PageModel ownerPage, Canvas ownerCanvas)
    {
        _frameNumber++;
        var frame = new TextBox
        {
            Name = $"TextFrame{_frameNumber}",
            Text = modelFrame.Text,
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
            ToolTip = "מסגרת טקסט — אפשר לערוך את התוכן",
            Tag = modelFrame,
            IsReadOnly = _activeTool is WorkspaceTool.Selection or WorkspaceTool.DirectSelection,
            Width = modelFrame.Width,
            Height = modelFrame.Height
        };

        Canvas.SetLeft(frame, modelFrame.X);
        Canvas.SetTop(frame, modelFrame.Y);
        ownerCanvas.Children.Add(frame);
        frame.PreviewMouseLeftButtonDown += TextFrame_PreviewMouseLeftButtonDown;
        frame.PreviewMouseMove += TextFrame_PreviewMouseMove;
        frame.PreviewMouseLeftButtonUp += TextFrame_PreviewMouseLeftButtonUp;
        frame.TextChanged += (_, _) => { if (modelFrame.Text == frame.Text) return; modelFrame.Text = frame.Text; MarkDirty(); };
        frame.SizeChanged += (_, _) =>
        {
            modelFrame.Width = frame.ActualWidth;
            modelFrame.Height = frame.ActualHeight;
        };
        _textFrameControls.Add(frame);
        _frameOwners[frame] = ownerPage;
        return frame;
    }


    private void TextFrame_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_activeTool is not (WorkspaceTool.Selection or WorkspaceTool.DirectSelection) || sender is not TextBox frame)
            return;
        if (_frameOwners.TryGetValue(frame, out var ownerPage)) ActivatePageView(ownerPage);

        if (_selectedFrame is not null)
            _selectedFrame.BorderBrush = new SolidColorBrush(Color.FromRgb(213, 138, 50));

        _selectedFrame = frame;
        frame.BorderBrush = Brushes.DodgerBlue;
        _movingFrame = frame;
        _movePointerStart = e.GetPosition(PageCanvas);
        _frameStartX = Canvas.GetLeft(frame);
        _frameStartY = Canvas.GetTop(frame);
        frame.CaptureMouse();
        e.Handled = true;
        SetStatus("מסגרת נבחרה — גרור כדי להזיז אותה. Delete למחיקה.");
    }

    private void TextFrame_PreviewMouseMove(object sender, MouseEventArgs e)
    {
        if (_movingFrame is null || e.LeftButton != MouseButtonState.Pressed)
            return;

        var ownerCanvas = FindOwningCanvas(_movingFrame);
        if (ownerCanvas is null) return;
        var current = e.GetPosition(ownerCanvas);
        var dx = current.X - _movePointerStart.X;
        var dy = current.Y - _movePointerStart.Y;
        Canvas.SetLeft(_movingFrame, Math.Max(0, _frameStartX + dx));
        Canvas.SetTop(_movingFrame, Math.Max(0, _frameStartY + dy));

        if (_movingFrame.Tag is TextFrameModel model)
        {
            model.X = Canvas.GetLeft(_movingFrame);
            model.Y = Canvas.GetTop(_movingFrame);
            MarkDirty();
        }
    }

    private void TextFrame_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (_movingFrame is null)
            return;

        _movingFrame.ReleaseMouseCapture();
        _movingFrame = null;
        e.Handled = true;
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (Keyboard.FocusedElement is TextBox focusedTextBox && !focusedTextBox.IsReadOnly)
            return;

        if (e.Key == Key.Delete && _selectedFrame is not null)
        {
            if (_selectedFrame.Tag is TextFrameModel model && _frameOwners.TryGetValue(_selectedFrame, out var ownerPage))
                ownerPage.TextFrames.Remove(model);
            var ownerCanvas = FindOwningCanvas(_selectedFrame);
            ownerCanvas?.Children.Remove(_selectedFrame);
            _frameOwners.Remove(_selectedFrame);
            _textFrameControls.Remove(_selectedFrame);
            _selectedFrame = null;
            MarkDirty();
            SetStatus("מסגרת הטקסט נמחקה.");
            e.Handled = true;
            return;
        }

        switch (e.Key)
        {
            case Key.V:
                SetTool(WorkspaceTool.Selection, "כלי בחירה פעיל (V)");
                e.Handled = true;
                break;
            case Key.T:
                SetTool(WorkspaceTool.TextFrame, "כלי טקסט פעיל (T) — גרור ליצירת מסגרת");
                e.Handled = true;
                break;
        }
    }

    private void SelectTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.Selection, "כלי בחירה פעיל");
    private void DirectSelectTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.DirectSelection, "כלי בחירה ישירה פעיל");
    private void TextTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.TextFrame, "כלי טקסט פעיל — גרור על העמוד ליצירת מסגרת");
    private void FrameTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.TextFrame, "כלי מסגרת טקסט פעיל — גרור על העמוד ליצירת מסגרת");
    private void RectangleTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.Rectangle, "כלי מלבן נבחר — יצירת צורות תתווסף בהמשך");
    private void EllipseTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.Ellipse, "כלי אליפסה נבחר — יצירת צורות תתווסף בהמשך");
    private void PenTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי עט — עדיין לא מחובר למנוע הצורות");
    private void HandTool_Click(object sender, RoutedEventArgs e) => SetTool(WorkspaceTool.Hand, "כלי יד פעיל — גרור כדי להזיז את משטח העבודה");

    private void WorkspaceScrollViewer_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
    {
        if (_activeTool != WorkspaceTool.Hand || e.ChangedButton != MouseButton.Left)
            return;

        _isPanning = true;
        _panPointerStart = e.GetPosition(WorkspaceScrollViewer);
        _panHorizontalStart = WorkspaceScrollViewer.HorizontalOffset;
        _panVerticalStart = WorkspaceScrollViewer.VerticalOffset;
        WorkspaceScrollViewer.CaptureMouse();
        Mouse.OverrideCursor = Cursors.Hand;
        e.Handled = true;
    }

    private void WorkspaceScrollViewer_MouseMove(object sender, MouseEventArgs e)
    {
        if (!_isPanning || e.LeftButton != MouseButtonState.Pressed)
            return;

        var current = e.GetPosition(WorkspaceScrollViewer);
        var delta = current - _panPointerStart;
        WorkspaceScrollViewer.ScrollToHorizontalOffset(_panHorizontalStart - delta.X);
        WorkspaceScrollViewer.ScrollToVerticalOffset(_panVerticalStart - delta.Y);
        e.Handled = true;
    }

    private void WorkspaceScrollViewer_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
    {
        if (!_isPanning)
            return;

        _isPanning = false;
        WorkspaceScrollViewer.ReleaseMouseCapture();
        Mouse.OverrideCursor = Cursors.Hand;
        e.Handled = true;
    }
    private void ZoomTool_Click(object sender, RoutedEventArgs e) => ApplyZoom(Math.Min(200, _zoom * 100 + 25));

    private void NewDocument_Click(object sender, RoutedEventArgs e)
    {
        if (!ConfirmDiscardOrSaveChanges()) return;
        _document = DocumentModel.CreateUntitled();
        _currentFilePath = null;
        _frameNumber = 0;
        _selectedFrame = null;
        _movingFrame = null;
        _isDirty = false;
        UpdateWindowTitle();
        RefreshPageList();
        SelectPage(_document.Pages[0]);
        SetStatus("נוצר מסמך חדש.");
    }

    private void OpenDocument_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new Microsoft.Win32.OpenFileDialog
        {
            Title = "פתיחת מסמך CHOTAM",
            Filter = "מסמכי CHOTAM (*.chotam)|*.chotam|קובצי JSON (*.json)|*.json",
            CheckFileExists = true
        };

        if (dialog.ShowDialog(this) != true)
            return;
        if (!ConfirmDiscardOrSaveChanges()) return;

        try
        {
            var loaded = DocumentFileService.Load(dialog.FileName);
            _document = loaded;
            _currentFilePath = dialog.FileName;
            _isDirty = false;
            _selectedFrame = null;
            _movingFrame = null;
            _frameNumber = 0;
            RefreshPageList();
            SelectPage(_document.Pages[0]);
            UpdateWindowTitle();
            SetStatus($"המסמך נטען: {System.IO.Path.GetFileName(_currentFilePath)}");
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"לא ניתן לפתוח את המסמך.\n{ex.Message}", "שגיאה בפתיחת מסמך",
                MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void SaveDocument_Click(object sender, RoutedEventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_currentFilePath))
        {
            SaveAsDocument_Click(sender, e);
            return;
        }

        SaveToPath(_currentFilePath);
    }

    private void SaveAsDocument_Click(object sender, RoutedEventArgs e) => SaveAsDocument();

    private bool SaveAsDocument()
    {
        var dialog = new Microsoft.Win32.SaveFileDialog
        {
            Title = "שמירת מסמך CHOTAM",
            Filter = "מסמכי CHOTAM (*.chotam)|*.chotam",
            DefaultExt = ".chotam",
            AddExtension = true,
            FileName = string.IsNullOrWhiteSpace(_document.Name) || _document.Name == "ללא שם"
                ? "מסמך חדש"
                : _document.Name
        };

        return dialog.ShowDialog(this) == true && SaveToPath(dialog.FileName);
    }

    private bool SaveToPath(string path)
    {
        try
        {
            _document.Name = System.IO.Path.GetFileNameWithoutExtension(path);
            DocumentFileService.Save(_document, path);
            _currentFilePath = path;
            _isDirty = false;
            UpdateWindowTitle();
            SetStatus($"המסמך נשמר: {System.IO.Path.GetFileName(path)}");
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(this, $"לא ניתן לשמור את המסמך.\n{ex.Message}", "שגיאה בשמירת מסמך",
                MessageBoxButton.OK, MessageBoxImage.Error);
            return false;
        }
    }

    private void ExportPdf_Click(object sender, RoutedEventArgs e) =>
        SetStatus("ייצוא PDF — מנוע הייצוא עדיין בפיתוח");

    private void Undo_Click(object sender, RoutedEventArgs e) => SetStatus("היסטוריית פעולות תתווסף יחד עם מודל המסמך");
    private void Redo_Click(object sender, RoutedEventArgs e) => SetStatus("היסטוריית פעולות תתווסף יחד עם מודל המסמך");
    private void Preferences_Click(object sender, RoutedEventArgs e) => SetStatus("חלון העדפות יתווסף בהמשך");
    private void DocumentSetup_Click(object sender, RoutedEventArgs e)
    {
        var dialog = new DocumentSetupDialog(_document) { Owner = this };
        if (dialog.ShowDialog() != true) return;

        _document.PageWidth = dialog.PageWidth;
        _document.PageHeight = dialog.PageHeight;
        _document.MarginTop = dialog.MarginTop;
        _document.MarginBottom = dialog.MarginBottom;
        _document.MarginInside = dialog.MarginInside;
        _document.MarginOutside = dialog.MarginOutside;
        _document.Columns = dialog.Columns;
        _document.FacingPages = dialog.FacingPages;
        _document.ColumnGutter = dialog.ColumnGutter;

        DocumentFileService.ValidateLayout(_document);
        SelectPage(_activePage);
        MarkDirty();
        SetStatus("הגדרות העמוד עודכנו. יש לשמור את המסמך כדי לשמור את השינויים.");
    }

    private void AddPage_Click(object sender, RoutedEventArgs e)
    {
        var page = _document.AddPage();
        MarkDirty();
        RefreshPageList();
        SelectPage(page);
        SetStatus($"נוסף עמוד {page.Number}.");
    }

    private void RefreshPageList()
    {
        _isRefreshingPageList = true;
        PageList.Items.Clear();

        foreach (var page in _document.Pages)
        {
            PageList.Items.Add(new ListBoxItem
            {
                Content = $"עמוד {page.Number}",
                Tag = page
            });
        }

        var selectedItem = PageList.Items
            .OfType<ListBoxItem>()
            .FirstOrDefault(item => ReferenceEquals(item.Tag, _activePage));
        PageList.SelectedItem = selectedItem;
        _isRefreshingPageList = false;
    }

    private void SelectPage(PageModel page)
    {
        if (!_document.Pages.Contains(page))
            return;

        _activePage = page;
        _selectedFrame = null;
        _movingFrame = null;
        _textFrameControls.Clear();
        _frameOwners.Clear();
        _pageViews.Clear();
        SpreadHost.Children.Clear();
        SpreadHost.Width = _document.PageWidth * 2 + 96;
        SpreadHost.Height = _document.PageHeight + 70;

        // Hebrew books open from the right: odd page on the right, following even page on the left.
        var firstIndex = ((page.Number - 1) / 2) * 2;
        var spreadPages = _document.Pages.Skip(firstIndex).Take(2).ToList();
        foreach (var spreadPage in spreadPages)
        {
            var canvas = new Canvas
            {
                Width = _document.PageWidth,
                Height = _document.PageHeight,
                HorizontalAlignment = HorizontalAlignment.Left,
                VerticalAlignment = VerticalAlignment.Top,
                Background = Brushes.Transparent,
                ClipToBounds = true
            };
            canvas.MouseLeftButtonDown += PageCanvas_MouseLeftButtonDown;
            canvas.MouseMove += PageCanvas_MouseMove;
            canvas.MouseLeftButtonUp += PageCanvas_MouseLeftButtonUp;

            var surface = new Border
            {
                Width = _document.PageWidth,
                Height = _document.PageHeight,
                Background = new SolidColorBrush(Color.FromRgb(253, 252, 248)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(23, 23, 23)),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(12),
                Effect = (System.Windows.Media.Effects.DropShadowEffect)FindResource(SystemParameters.DropShadowKey),
                LayoutTransform = new ScaleTransform(_zoom, _zoom),
                Child = canvas
            };

            var column = spreadPage.Number % 2 == 1 ? 2 : 0;
            Grid.SetColumn(surface, column);
            SpreadHost.Children.Add(surface);
            _pageViews[spreadPage] = (surface, canvas);
            AddPageGuides(spreadPage, canvas);
            foreach (var frame in spreadPage.TextFrames)
                AddTextFrameControl(frame, spreadPage, canvas);
        }

        // Keep the facing-page composition visually complete when the last spread has an uncreated page.
        if (spreadPages.Count == 1 && spreadPages[0].Number % 2 == 1)
        {
            var blankLeftPage = new Border
            {
                Width = _document.PageWidth,
                Height = _document.PageHeight,
                Background = new SolidColorBrush(Color.FromRgb(253, 252, 248)),
                BorderBrush = new SolidColorBrush(Color.FromRgb(23, 23, 23)),
                BorderThickness = new Thickness(1),
                Margin = new Thickness(12),
                Effect = (System.Windows.Media.Effects.DropShadowEffect)FindResource(SystemParameters.DropShadowKey),
                LayoutTransform = new ScaleTransform(_zoom, _zoom),
                IsHitTestVisible = false
            };
            Grid.SetColumn(blankLeftPage, 0);
            SpreadHost.Children.Add(blankLeftPage);
        }

        ActivatePageView(page);
        var selectedItem = PageList.Items.OfType<ListBoxItem>()
            .FirstOrDefault(item => ReferenceEquals(item.Tag, page));
        if (selectedItem is not null)
            PageList.SelectedItem = selectedItem;

        PageCounterText.Text = $"עמוד {page.Number} מתוך {_document.Pages.Count}";
        ActivePageLabel.Text = $"עמוד {page.Number}";
        ScheduleHorizontalRulerRedraw();
    }

    private void ActivatePageView(Canvas canvas)
    {
        var owner = _pageViews.FirstOrDefault(pair => ReferenceEquals(pair.Value.Canvas, canvas));
        if (owner.Key is not null)
            ActivatePageView(owner.Key);
    }

    private void ActivatePageView(PageModel page)
    {
        if (!_pageViews.TryGetValue(page, out var view))
            return;

        if (_selectedFrame is not null)
            _selectedFrame.BorderBrush = new SolidColorBrush(Color.FromRgb(213, 138, 50));
        _selectedFrame = null;
        _movingFrame = null;
        _activePage = page;
        PageSurface = view.Surface;
        PageCanvas = view.Canvas;

        _isRefreshingPageList = true;
        var pageItem = PageList.Items.OfType<ListBoxItem>()
            .FirstOrDefault(item => ReferenceEquals(item.Tag, page));
        if (pageItem is not null)
            PageList.SelectedItem = pageItem;
        _isRefreshingPageList = false;

        PageCounterText.Text = $"עמוד {page.Number} מתוך {_document.Pages.Count}";
        ActivePageLabel.Text = $"עמוד {page.Number}";
        ScheduleHorizontalRulerRedraw();
    }

    private static Canvas? FindOwningCanvas(DependencyObject element)
    {
        DependencyObject? current = element;
        while (current is not null && current is not Canvas)
            current = VisualTreeHelper.GetParent(current);
        return current as Canvas;
    }

    private void PageList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_isRefreshingPageList || PageList.SelectedItem is not ListBoxItem item ||
            item.Tag is not PageModel page || ReferenceEquals(page, _activePage))
            return;

        SelectPage(page);
        SetStatus($"נבחר עמוד {page.Number}.");
    }


    private void ToggleDock_Click(object sender, RoutedEventArgs e)
    {
        if (RightDock.Visibility == Visibility.Visible)
        {
            _dockExpandedWidth = RightDockColumn.Width;
            RightDock.Visibility = Visibility.Collapsed;
            RightDockColumn.Width = new GridLength(0);
            DockSplitter.Visibility = Visibility.Collapsed;
            SetStatus("חלוניות הצד הוסתרו.");
        }
        else
        {
            RightDockColumn.Width = _dockExpandedWidth.Value > 0 ? _dockExpandedWidth : new GridLength(290);
            RightDock.Visibility = Visibility.Visible;
            DockSplitter.Visibility = Visibility.Visible;
            SetStatus("חלוניות הצד הוצגו.");
        }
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
