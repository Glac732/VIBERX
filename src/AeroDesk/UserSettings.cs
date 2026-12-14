namespace AeroDesk;
public sealed class UserSettings
{
 public string Theme {get;set;}="Dark";
 public double Opacity {get;set;}=.94;
 public bool UseDesktopLayer {get;set;}=true;
 public bool ReducedMotion {get;set;}
 public bool EnableDock {get;set;}=true;
 public bool Paused {get;set;}=false;
 public bool WallpapersPaused {get;set;}=false;
 public bool WallpapersMuted {get;set;}=true;
 public bool StartWithWindows {get;set;}=false;
 public bool OnboardingCompleted {get;set;}
 public string WeatherApiKey {get;set;}="";
 public string WeatherLocation {get;set;}="Doha";
 public List<WidgetPlacement> Widgets {get;set;}=[];
 public List<string> DockItems {get;set;}=[];
 public Dictionary<string,string> WallpaperByMonitor {get;set;}=new();
}
public sealed class WidgetPlacement
{
 public string Id {get;set;}=Guid.NewGuid().ToString("N");
 public string Kind {get;set;}="Clock";
 public string Title {get;set;}="";
 public string Data {get;set;}="";
 public string Accent {get;set;}="#8EA7FF";

 public double Left {get;set;}=120;
 public double Top {get;set;}=120;
 public double Width {get;set;}=280;
 public double Height {get;set;}=160;
 public string MonitorDevice {get;set;}="";
 public bool Locked {get;set;}
 public bool ClickThrough {get;set;}
 public bool Visible {get;set;}=true;
}