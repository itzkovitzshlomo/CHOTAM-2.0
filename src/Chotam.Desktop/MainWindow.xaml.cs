using System.Windows;
using System.Windows.Controls;

namespace Chotam.Desktop;

public partial class MainWindow : Window
{
    private int _pageCount = 1;

    public MainWindow()
    {
        InitializeComponent();
        SetStatus("סביבת העבודה נטענה. זהו אב־טיפוס ראשוני.");
    }

    private void SetStatus(string message) => StatusText.Text = message;

    private void SelectTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי בחירה פעיל");
    private void DirectSelectTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי בחירה ישירה פעיל");
    private void TextTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי טקסט פעיל — יצירת מסגרת טקסט תתווסף בשלב הבא");
    private void FrameTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי מסגרת טקסט פעיל");
    private void RectangleTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי מלבן פעיל");
    private void EllipseTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי אליפסה פעיל");
    private void PenTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי עט פעיל");
    private void HandTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי יד פעיל");
    private void ZoomTool_Click(object sender, RoutedEventArgs e) => SetStatus("כלי זום פעיל");

    private void NewDocument_Click(object sender, RoutedEventArgs e) =>
        SetStatus("יצירת מסמך חדש — אשף הגדרות מסמך יתווסף בשלב הבא");

    private void OpenDocument_Click(object sender, RoutedEventArgs e) =>
        SetStatus("פתיחת מסמך — מנגנון הקבצים עדיין בפיתוח");

    private void SaveDocument_Click(object sender, RoutedEventArgs e) =>
        SetStatus("שמירה — פורמט המסמך המקורי עדיין בפיתוח");

    private void SaveAsDocument_Click(object sender, RoutedEventArgs e) =>
        SetStatus("שמירה בשם — פורמט המסמך המקורי עדיין בפיתוח");

    private void ExportPdf_Click(object sender, RoutedEventArgs e) =>
        SetStatus("ייצוא PDF — מנוע הייצוא עדיין בפיתוח");

    private void Undo_Click(object sender, RoutedEventArgs e) => SetStatus("אין עדיין פעולות לביטול");
    private void Redo_Click(object sender, RoutedEventArgs e) => SetStatus("אין עדיין פעולות לביצוע חוזר");
    private void Preferences_Click(object sender, RoutedEventArgs e) => SetStatus("חלון העדפות יתווסף בהמשך");
    private void DocumentSetup_Click(object sender, RoutedEventArgs e) => SetStatus("הגדרות מסמך יתווספו בהמשך");

    private void AddPage_Click(object sender, RoutedEventArgs e)
    {
        _pageCount++;
        SetStatus($"נוספה בקשת הוספת עמוד. מספר העמודים המבוקש: {_pageCount} — מודל העמודים טרם חובר.");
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
