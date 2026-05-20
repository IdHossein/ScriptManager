using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Win32;
using ScriptManager.Data;
using ScriptManager.Models;

namespace ScriptManager.ViewModels;

public partial class MainViewModel : ObservableObject
{
    private readonly Database _db = new();
    private const int PageSize = 12;
    private List<Script> _allScripts = [];

    [ObservableProperty] private ObservableCollection<ScriptSlot> _pageSlots = [];
    [ObservableProperty] private int    _currentPage;
    [ObservableProperty] private string _pageTitle     = "Wall Script 1";
    [ObservableProperty] private string _statusMessage = "Ready";
    [ObservableProperty] private bool   _canGoNext;
    [ObservableProperty] private bool   _canGoPrev;

    public static string[] Languages =>
        ["Python", "PowerShell", "Bash", "JavaScript", "TypeScript", "SQL", "Batch", "Other"];

    // ── events so code-behind can react ──────────────────────────────────

    public event Action?         RequestAddScript;
    public event Action<Script>? RequestEditScript;

    // ── load ─────────────────────────────────────────────────────────────

    public void LoadScripts()
    {
        _allScripts = _db.GetAll();
        if (CurrentPage > 0 && CurrentPage * PageSize >= _allScripts.Count)
            CurrentPage = Math.Max(0, (_allScripts.Count - 1) / PageSize);
        RefreshPage();
    }

    private void RefreshPage()
    {
        var items = _allScripts
            .Skip(CurrentPage * PageSize)
            .Take(PageSize)
            .Select(s => new ScriptSlot { Script = s })
            .ToList();

        while (items.Count < PageSize)
            items.Add(new ScriptSlot());

        PageSlots     = new ObservableCollection<ScriptSlot>(items);
        PageTitle     = $"Wall Script {CurrentPage + 1}";
        CanGoPrev     = CurrentPage > 0;
        CanGoNext     = _allScripts.Count > CurrentPage * PageSize;
        StatusMessage = $"{_allScripts.Count} scripts  ·  Page {CurrentPage + 1}";
    }

    // ── navigation ────────────────────────────────────────────────────────

    [RelayCommand]
    private void NextPage()
    {
        if (CanGoNext) { CurrentPage++; RefreshPage(); }
    }

    [RelayCommand]
    private void PrevPage()
    {
        if (CanGoPrev) { CurrentPage--; RefreshPage(); }
    }

    // ── script actions ────────────────────────────────────────────────────

    [RelayCommand]
    private void AddScript() => RequestAddScript?.Invoke();

    public void EditSlot(ScriptSlot slot)
    {
        if (slot.Script is { } s) RequestEditScript?.Invoke(s);
    }

    public void RunSlot(ScriptSlot slot)
    {
        if (slot.Script is not { } s) return;
        _db.IncrementUsage(s.Id);

        var (ext, runner) = s.Language switch
        {
            "Python"     => (".py",  "python"),
            "PowerShell" => (".ps1", "powershell -ExecutionPolicy Bypass -File"),
            "Batch"      => (".bat", ""),
            "Bash"       => (".sh",  "bash"),
            _            => ("", ""),
        };

        if (string.IsNullOrEmpty(ext))
        {
            System.Windows.Clipboard.SetText(s.Code);
            StatusMessage = $"'{s.Name}' code copied  ({s.Language} can't run directly)  ✓";
            return;
        }

        var tmp = Path.Combine(Path.GetTempPath(), $"sm_run{ext}");
        File.WriteAllText(tmp, s.Code, System.Text.Encoding.UTF8);
        System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
        {
            FileName        = "cmd.exe",
            Arguments       = s.Language == "Batch"
                                  ? $"/c \"{tmp}\""
                                  : $"/c {runner} \"{tmp}\" & pause",
            UseShellExecute = true,
        });
        StatusMessage = $"Running: '{s.Name}'";
    }

    public void DeleteSlot(ScriptSlot slot)
    {
        if (slot.Script is not { } s) return;
        _db.Delete(s.Id);
        LoadScripts();
        StatusMessage = $"'{s.Name}' deleted";
    }

    public void CopySlot(ScriptSlot slot)
    {
        if (slot.Script is not { } s) return;
        System.Windows.Clipboard.SetText(s.Code);
        StatusMessage = $"'{s.Name}' code copied  ✓";
    }

    public void ChangeSlotColor(ScriptSlot slot, string color)
    {
        if (slot.Script is not { } s) return;
        _db.UpdateColor(s.Id, color);
        s.Color = color;
        RefreshPage();
        StatusMessage = $"'{s.Name}' color updated";
    }

    // ── commit from dialogs ───────────────────────────────────────────────

    public void CommitAdd(Script s)
    {
        _db.Add(s);
        LoadScripts();
        StatusMessage = $"'{s.Name}' added  ✓";
    }

    public void CommitEdit(Script s)
    {
        _db.Update(s);
        LoadScripts();
        StatusMessage = $"'{s.Name}' updated  ✓";
    }

    // ── import / export ───────────────────────────────────────────────────

    [RelayCommand]
    private void ExportScripts()
    {
        var dlg = new SaveFileDialog
        {
            Title      = "ذخیره بک‌آپ",
            Filter     = "JSON Files|*.json",
            FileName   = "scripts_backup.json",
            DefaultExt = ".json",
        };
        if (dlg.ShowDialog() != true) return;
        var all  = _db.GetAll();
        var json = JsonSerializer.Serialize(all, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(dlg.FileName, json, System.Text.Encoding.UTF8);
        StatusMessage = $"{all.Count} scripts exported  ✓";
    }

    [RelayCommand]
    private void ImportScripts()
    {
        var dlg = new OpenFileDialog { Title = "بارگذاری بک‌آپ", Filter = "JSON Files|*.json" };
        if (dlg.ShowDialog() != true) return;
        try
        {
            var json    = File.ReadAllText(dlg.FileName, System.Text.Encoding.UTF8);
            var scripts = JsonSerializer.Deserialize<List<Script>>(json) ?? [];
            int count   = 0;
            foreach (var s in scripts.Where(x => !string.IsNullOrWhiteSpace(x.Name)
                                                   && !string.IsNullOrWhiteSpace(x.Code)))
            {
                _db.Add(s);
                count++;
            }
            LoadScripts();
            StatusMessage = $"{count} scripts imported  ✓";
        }
        catch (Exception ex)
        {
            System.Windows.MessageBox.Show($"Error:\n{ex.Message}", "Import Error",
                System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
        }
    }
}
