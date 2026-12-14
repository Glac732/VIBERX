namespace AeroDesk;

public sealed class UserSettings
{
    public string Theme { get; set; } = "Dark";
    public double Opacity { get; set; } = 0.92;
    public List<WidgetPlacement> Widgets { get; set; } = [];
}

public sealed class WidgetPlacement
{
    public string Kind { get; set; } = "Clock";
    public double Left { get; set; }
    public double Top { get; set; }
}
