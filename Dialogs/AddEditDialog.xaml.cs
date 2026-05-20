using ICSharpCode.AvalonEdit.Highlighting;
using ScriptManager.Models;
using System.Windows.Media;

namespace ScriptManager.Dialogs;

public partial class AddEditDialog : System.Windows.Window
{
    public Script? Result { get; private set; }

    private string _selectedColor;

    private static readonly string[] _langs =
        ["Python", "PowerShell", "Bash", "JavaScript", "TypeScript", "SQL", "Batch", "Other"];

    private static readonly Dictionary<string, string> _extMap = new()
    {
        { "Python",     ".py"  },
        { "PowerShell", ".ps1" },
        { "Bash",       ".sh"  },
        { "JavaScript", ".js"  },
        { "TypeScript", ".ts"  },
        { "SQL",        ".sql" },
        { "Batch",      ".bat" },
        { "Other",      ".txt" },
    };

    public AddEditDialog(System.Windows.Window owner, Script? existing = null)
    {
        InitializeComponent();
        Owner = owner;

        // Pick a random color for new scripts; keep existing color for edits
        var rng = new Random();
        _selectedColor = existing?.Color
                         ?? ColorPickerDialog.Palette[rng.Next(ColorPickerDialog.Palette.Length)];

        LangBox.ItemsSource   = _langs;
        LangBox.SelectedIndex = 0;

        if (existing is not null)
        {
            Title                = "Edit Script";
            NameBox.Text         = existing.Name;
            DescBox.Text         = existing.Description;
            TagsBox.Text         = existing.Tags;
            LangBox.SelectedItem = existing.Language;
            CodeEditor.Text      = existing.Code;
            ApplyHighlighting(existing.Language);
        }

        ApplyColorSwatch(_selectedColor);

        LangBox.SelectionChanged += (_, _) =>
            ApplyHighlighting(LangBox.SelectedItem as string ?? "Other");
    }

    private void ApplyHighlighting(string lang)
    {
        var ext = _extMap.GetValueOrDefault(lang, ".txt");
        CodeEditor.SyntaxHighlighting = HighlightingManager.Instance.GetDefinitionByExtension(ext);
    }

    private void ApplyColorSwatch(string hex)
    {
        try
        {
            ColorBtn.Background = new SolidColorBrush(
                (Color)ColorConverter.ConvertFromString(hex));
        }
        catch { /* ignore bad color */ }
    }

    private void ColorBtn_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var dlg = new ColorPickerDialog(this);
        if (dlg.ShowDialog() == true && dlg.SelectedColor is { } color)
        {
            _selectedColor = color;
            ApplyColorSwatch(color);
        }
    }

    private void Save_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        var name = NameBox.Text.Trim();
        var code = CodeEditor.Text.Trim();

        if (string.IsNullOrWhiteSpace(name))
        {
            ShowError("Script name is required.");
            NameBox.Focus();
            return;
        }
        if (string.IsNullOrWhiteSpace(code))
        {
            ShowError("Script code cannot be empty.");
            CodeEditor.Focus();
            return;
        }

        Result = new Script
        {
            Name        = name,
            Description = DescBox.Text.Trim(),
            Language    = LangBox.SelectedItem as string ?? "Other",
            Tags        = TagsBox.Text.Trim(),
            Color       = _selectedColor,
            Code        = code,
        };
        DialogResult = true;
    }

    private void Cancel_Click(object sender, System.Windows.RoutedEventArgs e)
        => DialogResult = false;

    private void ShowError(string msg)
    {
        ErrorText.Text       = msg;
        ErrorText.Visibility = System.Windows.Visibility.Visible;
    }
}
