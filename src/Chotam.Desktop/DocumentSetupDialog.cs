using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Chotam.Desktop;

public sealed class DocumentSetupDialog : Window
{
    private const double DipsPerCm = 96.0 / 2.54;
    private readonly Dictionary<string, TextBox> _fields = [];
    private readonly ComboBox _columns = new();
    private readonly CheckBox _facingPages = new() { Content = "מסמך עם עמודים ניצבים (שוליים פנימיים מתחלפים)", Margin = new Thickness(0, 12, 0, 0) };

    public DocumentSetupDialog(DocumentModel document)
    {
        Title = "הגדרות מסמך";
        Width = 430;
        Height = 660;
        MinWidth = 400;
        MinHeight = 520;
        WindowStartupLocation = WindowStartupLocation.CenterOwner;
        ResizeMode = ResizeMode.NoResize;
        FlowDirection = FlowDirection.RightToLeft;
        Background = System.Windows.Media.Brushes.WhiteSmoke;

        AddField("רוחב העמוד (ס״מ)", "width", document.PageWidth / DipsPerCm);
        AddField("גובה העמוד (ס״מ)", "height", document.PageHeight / DipsPerCm);
        AddField("שוליים עליונים (ס״מ)", "top", document.MarginTop / DipsPerCm);
        AddField("שוליים תחתונים (ס״מ)", "bottom", document.MarginBottom / DipsPerCm);
        AddField("שוליים פנימיים (ס״מ)", "inside", document.MarginInside / DipsPerCm);
        AddField("שוליים חיצוניים (ס״מ)", "outside", document.MarginOutside / DipsPerCm);
        AddField("רווח בין טורים (ס״מ)", "gutter", document.ColumnGutter / DipsPerCm);

        _columns.Items.Add("טור אחד");
        _columns.Items.Add("שני טורים");
        for (var i = 3; i <= 8; i++) _columns.Items.Add($"{i} טורים");
        _columns.SelectedIndex = Math.Clamp(document.Columns - 1, 0, 7);
        _facingPages.IsChecked = document.FacingPages;

        var root = new DockPanel { Margin = new Thickness(22) };
        var footer = new StackPanel { Orientation = Orientation.Horizontal, HorizontalAlignment = HorizontalAlignment.Left, Margin = new Thickness(0, 16, 0, 0) };
        var ok = new Button { Content = "אישור", Width = 90, Height = 32, IsDefault = true, Margin = new Thickness(0, 0, 8, 0) };
        var cancel = new Button { Content = "ביטול", Width = 90, Height = 32, IsCancel = true };
        ok.Click += (_, _) => ApplyAndClose();
        footer.Children.Add(ok);
        footer.Children.Add(cancel);
        DockPanel.SetDock(footer, Dock.Bottom);
        root.Children.Add(footer);

        var panel = new StackPanel();
        panel.Children.Add(new TextBlock { Text = "גודל עמוד", FontSize = 16, FontWeight = FontWeights.SemiBold, Margin = new Thickness(0, 0, 0, 8) });
        AddEditorRow(panel, "רוחב העמוד (ס״מ)", "width");
        AddEditorRow(panel, "גובה העמוד (ס״מ)", "height");
        panel.Children.Add(Section("שוליים"));
        AddEditorRow(panel, "שוליים עליונים (ס״מ)", "top");
        AddEditorRow(panel, "שוליים תחתונים (ס״מ)", "bottom");
        AddEditorRow(panel, "שוליים פנימיים (ס״מ)", "inside");
        AddEditorRow(panel, "שוליים חיצוניים (ס״מ)", "outside");
        panel.Children.Add(Section("טורים"));
        var colRow = new Grid { Margin = new Thickness(0, 4, 0, 8) };
        colRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        colRow.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        colRow.Children.Add(new TextBlock { Text = "מספר טורים", VerticalAlignment = VerticalAlignment.Center });
        _columns.Height = 28;
        Grid.SetColumn(_columns, 1);
        colRow.Children.Add(_columns);
        panel.Children.Add(colRow);
        AddEditorRow(panel, "רווח בין טורים (ס״מ)", "gutter");
        panel.Children.Add(_facingPages);
        panel.Children.Add(new TextBlock { Text = "המידות נשמרות במסמך ומומרות ליחידות תצוגה מדויקות של Windows.", TextWrapping = TextWrapping.Wrap, Foreground = System.Windows.Media.Brushes.DimGray, Margin = new Thickness(0, 12, 0, 0) });
        root.Children.Add(panel);
        Content = root;
    }

    private void AddField(string label, string key, double value) =>
        _fields[key] = new TextBox { Text = value.ToString("0.##", CultureInfo.InvariantCulture), Height = 28, VerticalContentAlignment = VerticalAlignment.Center };

    private static TextBlock Section(string title) => new()
    {
        Text = title,
        FontSize = 16,
        FontWeight = FontWeights.SemiBold,
        Margin = new Thickness(0, 16, 0, 8)
    };

    private void AddEditorRow(Panel panel, string label, string key)
    {
        var row = new Grid { Margin = new Thickness(0, 3, 0, 3) };
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(150) });
        row.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
        row.Children.Add(new TextBlock { Text = label, VerticalAlignment = VerticalAlignment.Center });
        Grid.SetColumn(_fields[key], 1);
        row.Children.Add(_fields[key]);
        panel.Children.Add(row);
    }

    private void ApplyAndClose()
    {
        if (!TryRead("width", out var width) || !TryRead("height", out var height) ||
            !TryRead("top", out var top) || !TryRead("bottom", out var bottom) ||
            !TryRead("inside", out var inside) || !TryRead("outside", out var outside) ||
            !TryRead("gutter", out var gutter))
        {
            MessageBox.Show(this, "יש להזין מספרים תקינים וחיוביים בכל השדות.", "ערכים לא תקינים",
                MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        var columns = _columns.SelectedIndex + 1;
        var pageWidth = width * DipsPerCm;
        var pageHeight = height * DipsPerCm;
        var usableWidth = pageWidth - (inside + outside) * DipsPerCm;
        var usableHeight = pageHeight - (top + bottom) * DipsPerCm;
        if (usableWidth <= 0 || usableHeight <= 0 ||
            usableWidth - (columns - 1) * gutter * DipsPerCm <= 0)
        {
            MessageBox.Show(this, "השוליים ורווח הטורים חייבים להשאיר שטח עבודה חיובי בתוך העמוד.",
                "הגדרות שאינן אפשריות", MessageBoxButton.OK, MessageBoxImage.Warning);
            return;
        }

        PageWidth = pageWidth;
        PageHeight = pageHeight;
        MarginTop = top * DipsPerCm;
        MarginBottom = bottom * DipsPerCm;
        MarginInside = inside * DipsPerCm;
        MarginOutside = outside * DipsPerCm;
        Columns = columns;
        FacingPages = _facingPages.IsChecked == true;
        ColumnGutter = gutter * DipsPerCm;
        DialogResult = true;
    }

    private bool TryRead(string key, out double value)
    {
        var raw = _fields[key].Text.Trim().Replace(',', '.');
        return double.TryParse(raw, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)
            && double.IsFinite(value) && value >= 0;
    }

    public double PageWidth { get; private set; }
    public double PageHeight { get; private set; }
    public double MarginTop { get; private set; }
    public double MarginBottom { get; private set; }
    public double MarginInside { get; private set; }
    public double MarginOutside { get; private set; }
    public int Columns { get; private set; }
    public bool FacingPages { get; private set; }
    public double ColumnGutter { get; private set; }
}
