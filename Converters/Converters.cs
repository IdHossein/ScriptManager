using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace ScriptManager.Converters;

[ValueConversion(typeof(string), typeof(Brush))]
public class StringToBrushConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        try
        {
            var hex = value as string;
            if (string.IsNullOrEmpty(hex)) hex = "#2E3A48";
            return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
        }
        catch { return new SolidColorBrush(Color.FromRgb(46, 58, 72)); }
    }
    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}

[ValueConversion(typeof(string), typeof(Brush))]
public class LanguageToBrushConverter : IValueConverter
{
    private static readonly Dictionary<string, string> _colors = new()
    {
        { "Python",     "#3572A5" },
        { "PowerShell", "#5391FE" },
        { "Bash",       "#4EAA25" },
        { "JavaScript", "#F1E05A" },
        { "TypeScript", "#2B7489" },
        { "SQL",        "#E38C00" },
        { "Batch",      "#C1F12E" },
        { "Other",      "#888888" },
    };

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var lang = value as string ?? "Other";
        var hex  = _colors.GetValueOrDefault(lang, "#888888");
        return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}

[ValueConversion(typeof(string), typeof(Brush))]
public class LanguageToDimBrushConverter : IValueConverter
{
    private static readonly Dictionary<string, string> _colors = new()
    {
        { "Python",     "#3572A5" },
        { "PowerShell", "#5391FE" },
        { "Bash",       "#4EAA25" },
        { "JavaScript", "#F1E05A" },
        { "TypeScript", "#2B7489" },
        { "SQL",        "#E38C00" },
        { "Batch",      "#C1F12E" },
        { "Other",      "#888888" },
    };

    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var lang  = value as string ?? "Other";
        var hex   = _colors.GetValueOrDefault(lang, "#888888");
        var color = (Color)ColorConverter.ConvertFromString(hex);
        return new SolidColorBrush(Color.FromArgb(46, color.R, color.G, color.B));
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}

[ValueConversion(typeof(bool), typeof(Visibility))]
public class BoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool show = value switch
        {
            bool b   => b,
            string s => !string.IsNullOrEmpty(s),
            int i    => i > 0,
            null     => false,
            _        => true,
        };
        return show ? Visibility.Visible : Visibility.Collapsed;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}

[ValueConversion(typeof(object), typeof(Visibility))]
public class InverseBoolToVisibilityConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        bool hide = value switch
        {
            bool b   => b,
            string s => !string.IsNullOrEmpty(s),
            int i    => i > 0,
            null     => false,
            _        => true,
        };
        return hide ? Visibility.Collapsed : Visibility.Visible;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}

[ValueConversion(typeof(string), typeof(string))]
public class TruncateConverter : IValueConverter
{
    public object Convert(object value, Type targetType, object parameter, CultureInfo culture)
    {
        var s   = value as string ?? "";
        var max = parameter is string p && int.TryParse(p, out var n) ? n : 60;
        return s.Length > max ? s[..max] + "…" : s;
    }

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
        => Binding.DoNothing;
}
