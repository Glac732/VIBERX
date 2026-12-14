using System.IO;
using System.Text.Json;
using System.Windows;
using Microsoft.Win32;

namespace AeroDesk;

public partial class MainWindow : Window
{
    private readonly List<FloatingWidget> widgets = [];
    private readonly string settingsFile = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "AeroDesk", "settings.json");
    private bool lightTheme;

    public MainWindow()
    {
        InitializeComponent();
        try
        {
            if (!File.Exists(settingsFile)) return;
            var settings = JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(settingsFile));
            if (settings is null) return;

            lightTheme = string.Equals(settings.Theme, "Light", StringComparison.OrdinalIgnoreCase);
            OpacitySlider.Value = Math.Clamp(settings.Opacity, 0.25, 1.0);
            foreach (var placement in settings.Widgets)
                Add(placement.Kind, placement.Left, placement.Top, save: false);
            Save();
        }
        catch
        {
            // A damaged settings file should never prevent AeroDesk from opening.
        }
    }

    private void AddClock(object sender, RoutedEventArgs e) => Add("Clock", 150, 140);
    private void AddMonitor(object sender, RoutedEventArgs e) => Add("System monitor", 180, 180);

    private void Add(string kind, double left, double top, bool save = true)
    {
        var widget = new FloatingWidget(kind, OpacitySlider.Value, lightTheme)
        {
            Left = left,
            Top = top
        };
        widget.Closed += (_, _) =>
        {
            widgets.Remove(widget);
            Save();
        };
        widgets.Add(widget);
        widget.Show();
        if (save) Save();
    }

    private void ToggleTheme(object sender, RoutedEventArgs e)
    {
        lightTheme = !lightTheme;
        foreach (var widget in widgets) widget.SetTheme(lightTheme, OpacitySlider.Value);
        Save();
    }

    private void ChangeOpacity(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (widgets is not null)
            foreach (var widget in widgets) widget.SetOpacity(e.NewValue);
        Save();
    }

    private void Save()
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(settingsFile)!);
            var settings = new UserSettings
            {
                Theme = lightTheme ? "Light" : "Dark",
                Opacity = OpacitySlider.Value,
                Widgets = widgets.Select(widget => new WidgetPlacement
                {
                    Kind = widget.Kind,
                    Left = widget.Left,
                    Top = widget.Top
                }).ToList()
            };
            File.WriteAllText(settingsFile, JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch
        {
            // Settings are best-effort; UI actions should remain usable if disk writes fail.
        }
    }

    private void CreateShortcut(object sender, RoutedEventArgs e)
    {
        var target = new OpenFileDialog { Filter = "Programs and files|*.exe;*.*" };
        if (target.ShowDialog() != true) return;
        var icon = new OpenFileDialog { Filter = "Icon files|*.ico" };
        if (icon.ShowDialog() != true) return;
        var output = new SaveFileDialog { Filter = "Shortcut|*.lnk" };
        if (output.ShowDialog() == true)
        {
            try
            {
                ShortcutMaker.Create(target.FileName, output.FileName, icon.FileName);
                MessageBox.Show("Shortcut created.");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }

    protected override void OnClosed(EventArgs e)
    {
        Save();
        base.OnClosed(e);
    }
}