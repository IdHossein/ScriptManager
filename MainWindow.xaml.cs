using ScriptManager.Dialogs;
using ScriptManager.Models;
using ScriptManager.ViewModels;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;

namespace ScriptManager;

public partial class MainWindow : Window
{
    private readonly MainViewModel _vm = new();

    public MainWindow()
    {
        InitializeComponent();
        DataContext = _vm;

        _vm.RequestAddScript  += OpenAddDialog;
        _vm.RequestEditScript += OpenEditDialog;

        _vm.LoadScripts();
    }

    // ── dialogs ──────────────────────────────────────────────────────────

    private void OpenAddDialog()
    {
        var dlg = new AddEditDialog(this);
        if (dlg.ShowDialog() == true && dlg.Result is { } s)
            _vm.CommitAdd(s);
    }

    private void OpenEditDialog(Script existing)
    {
        var clone = new Script
        {
            Id          = existing.Id,
            Name        = existing.Name,
            Description = existing.Description,
            Code        = existing.Code,
            Language    = existing.Language,
            Tags        = existing.Tags,
            Color       = existing.Color,
        };
        var dlg = new AddEditDialog(this, clone);
        if (dlg.ShowDialog() == true && dlg.Result is { } result)
        {
            result.Id = existing.Id;
            _vm.CommitEdit(result);
        }
    }

    // ── tile click handlers ───────────────────────────────────────────────

    private void TileBody_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not ScriptSlot slot) return;
        if (slot.IsEmpty)
            OpenAddDialog();
        else
            _vm.EditSlot(slot);
    }

    private void TileRun_Click(object sender, RoutedEventArgs e)
    {
        if (sender is Button btn && btn.Tag is ScriptSlot slot)
            _vm.RunSlot(slot);
    }

    private void TileDelete_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not ScriptSlot slot) return;
        if (slot.Script is not { } s) return;

        var r = MessageBox.Show(
            $"Delete script '{s.Name}'?",
            "Confirm Delete",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (r == MessageBoxResult.Yes)
            _vm.DeleteSlot(slot);
    }

    private void TileOptions_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn || btn.Tag is not ScriptSlot slot || slot.IsEmpty) return;

        var menu = new ContextMenu
        {
            PlacementTarget = btn,
            Placement       = PlacementMode.Top,
        };

        var edit = new MenuItem { Header = "Edit  ✏" };
        edit.Click += (_, _) => _vm.EditSlot(slot);

        var copy = new MenuItem { Header = "Copy Code  📋" };
        copy.Click += (_, _) => _vm.CopySlot(slot);

        var colorItem = new MenuItem { Header = "Change Color  🎨" };
        colorItem.Click += (_, _) =>
        {
            var dlg = new ColorPickerDialog(this);
            if (dlg.ShowDialog() == true && dlg.SelectedColor is { } c)
                _vm.ChangeSlotColor(slot, c);
        };

        menu.Items.Add(edit);
        menu.Items.Add(copy);
        menu.Items.Add(colorItem);
        menu.IsOpen = true;
    }

    // ── settings (import / export) ────────────────────────────────────────

    private void Settings_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button btn) return;

        var menu = new ContextMenu
        {
            PlacementTarget = btn,
            Placement       = PlacementMode.Bottom,
        };

        var import = new MenuItem { Header = "↓  Import from JSON" };
        import.Click += (_, _) => _vm.ImportScriptsCommand.Execute(null);

        var export = new MenuItem { Header = "↑  Export to JSON" };
        export.Click += (_, _) => _vm.ExportScriptsCommand.Execute(null);

        menu.Items.Add(import);
        menu.Items.Add(export);
        menu.IsOpen = true;
    }
}
