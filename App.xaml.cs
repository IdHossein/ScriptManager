using System.IO;
using System.Windows;
using System.Windows.Threading;

namespace ScriptManager;

public partial class App : Application
{
    private static readonly string _logPath =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Desktop), "ScriptManager_crash.log");

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        DispatcherUnhandledException += OnDispatcherException;
        AppDomain.CurrentDomain.UnhandledException += OnDomainException;
    }

    private void OnDispatcherException(object sender, DispatcherUnhandledExceptionEventArgs e)
    {
        Log(e.Exception);
        MessageBox.Show(e.Exception.Message + "\n\nDetails saved to crash log on Desktop.",
                        "Error", MessageBoxButton.OK, MessageBoxImage.Error);
        e.Handled = true;
    }

    private static void OnDomainException(object sender, UnhandledExceptionEventArgs e)
    {
        if (e.ExceptionObject is Exception ex) Log(ex);
    }

    private static void Log(Exception ex)
    {
        try
        {
            File.AppendAllText(_logPath,
                $"[{DateTime.Now:yyyy-MM-dd HH:mm:ss}]\n{ex}\n\n{new string('-', 60)}\n\n");
        }
        catch { /* ignore logging errors */ }
    }
}
