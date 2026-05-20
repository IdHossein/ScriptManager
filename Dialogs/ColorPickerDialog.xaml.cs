using System.Windows.Controls;

namespace ScriptManager.Dialogs;

public partial class ColorPickerDialog : System.Windows.Window
{
    public string? SelectedColor { get; private set; }

    internal static readonly string[] Palette =
    [
        "#E53935", "#43A047", "#1E88E5", "#FB8C00", "#FDD835",
        "#B71C1C", "#1B5E20", "#0D47A1", "#E65100", "#F57F17",
        "#AB47BC", "#2E7D32", "#00695C", "#4527A0", "#00838F",
        "#F06292", "#7E57C2", "#26C6DA", "#78909C", "#37474F",
    ];

    public ColorPickerDialog(System.Windows.Window owner)
    {
        InitializeComponent();
        Owner = owner;
        ColorGrid.ItemsSource = Palette;
    }

    private void Swatch_Click(object sender, System.Windows.RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is string color)
        {
            SelectedColor = color;
            DialogResult  = true;
        }
    }
}
