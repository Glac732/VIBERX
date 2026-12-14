using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms=System.Windows.Forms;
namespace AeroDesk;
public sealed class FloatingWidget:Window {
 readonly WidgetPlacement placement;readonly UserSettings settings;readonly Border card=new(){CornerRadius=new CornerRadius(17),Padding=new Thickness(16),BorderThickness=new Thickness(1)};
 readonly TextBlock value=new(){FontSize=26,FontWeight=FontWeights.SemiBold,TextWrapping=TextWrapping.Wrap};readonly TextBlock detail=new(){FontSize=12,TextWrapping=TextWrapping.Wrap};
 readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromSeconds(1)};TextBox? note;DateTime lastWeather=DateTime.MinValue;bool light,attached;
 public WidgetPlacement Placement=>placement;public string Kind=>placement.Kind;public event Action<FloatingWidget>? Changed,DuplicateRequested,DeleteRequested,ExportRequested;
 public FloatingWidget(WidgetPlacement p,UserSettings s){placement=p;settings=s;Title="AeroDesk · "+p.Kind;Width=Math.Clamp(p.Width,160,900);Height=Math.Clamp(p.Height,100,900);Left=p.Left;Top=p.Top;WindowStyle=WindowStyle.None;ResizeMode=p.Locked?ResizeMode.NoResize:ResizeMode.CanResizeWithGrip;AllowsTransparency=true;Background=Brushes.Transparent;ShowInTaskbar=false;light=s.Theme=="Light";
 var header=new DockPanel{Margin=new Thickness(0,0,0,12)};var close=new Button{Content="×",Width=27,Height=25,Padding=new Thickness(0)};close.Click+=(_,_)=>DeleteRequested?.Invoke(this);DockPanel.SetDock(close,Dock.Right);header.Children.Add(close);
 header.Children.Add(new TextBlock{Text=string.IsNullOrWhiteSpace(p.Title)?p.Kind.ToUpperInvariant():p.Title,FontSize=11,FontWeight=FontWeights.Bold,VerticalAlignment=VerticalAlignment.Center});
 header.MouseLeftButtonDown+=(_,e)=>{if(!p.Locked&&!p.ClickThrough&&e.ButtonState==MouseButtonState.Pressed){try{DragMove();}catch{}SaveBounds();}};header.MouseRightButtonUp+=(_,_)=>OpenContext();
 var panel=new StackPanel();panel.Children.Add(header);panel.Children.Add(BuildBody());card.Child=panel;Content=card;ApplyTheme();
 SourceInitialized+=(_,_)=>{if(s.UseDesktopLayer)attached=DesktopInterop.Attach(this);DesktopInterop.ClickThrough(this,p.ClickThrough);};
 LocationChanged+=(_,_)=>{if(attached)DesktopInterop.Move(this);};SizeChanged+=(_,_)=>{if(attached)DesktopInterop.Move(this);};
 timer.Interval=s.ReducedMotion?TimeSpan.FromSeconds(5):TimeSpan.FromSeconds(1);timer.Tick+=async(_,_)=>await Refresh();timer.Start();Loaded+=async(_,_)=>await Refresh();Closed+=(_,_)=>timer.Stop();
 }
 UIElement BuildBody(){var k=Kind.ToLowerInvariant();if(k=="notes"){note=new TextBox{Text=placement.Data,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MinHeight=90,Background=Brushes.Transparent,BorderThickness=new Thickness(0),Foreground=light?Brushes.Black:Brushes.White};note.TextChanged+=(_,_)=>{placement.Data=note.Text;Changed?.Invoke(this);};return note;}
 if(k=="calendar")return new Calendar{DisplayDate=DateTime.Today,SelectedDate=DateTime.Today,Background=Brushes.Transparent};
 if(k=="photo"){
  try{if(File.Exists(placement.Data))return new Image{Source=new BitmapImage(new Uri(Path.GetFullPath(placement.Data))),Stretch=Stretch.Uniform,MaxHeight=420,MaxWidth=700};}catch{}
  return new TextBlock{Text="Choose a photo from the AeroDesk manager.",TextWrapping=TextWrapping.Wrap,Foreground=light?Brushes.DimGray:Brushes.White};
 }
 var stack=new StackPanel();stack.Children.Add(value);stack.Children.Add(detail);
 if(k=="media"){var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};row.Children.Add(MediaButton("PREV",0xB1));row.Children.Add(MediaButton("PLAY / PAUSE",0xB3));row.Children.Add(MediaButton("NEXT",0xB0));stack.Children.Add(row);}return stack;}
 static Button MediaButton(string t,ushort key){var b=new Button{Content=t,Margin=new Thickness(4),Padding=new Thickness(8,5,8,5)};b.Click+=(_,_)=>WidgetServices.MediaKey(key);return b;}
 async Task Refresh(){if(!IsVisible||WidgetServices.FullScreen()||(WidgetServices.OnBattery()&&(Kind.Equals("System",StringComparison.OrdinalIgnoreCase)||Kind.Equals("Network",StringComparison.OrdinalIgnoreCase)||Kind.Equals("GPU",StringComparison.OrdinalIgnoreCase))))return;switch(Kind.ToLowerInvariant()){
 case "clock":value.Text=DateTime.Now.ToString("h:mm:ss tt");detail.Text=DateTime.Now.ToString("dddd, MMMM d");break;
 case "calendar":value.Text=DateTime.Today.ToString("dddd");detail.Text=DateTime.Today.ToString("MMMM d, yyyy");break;
 case "countdown":if(DateTime.TryParse(placement.Data,out var target)){var d=target-DateTime.Now;value.Text=d<=TimeSpan.Zero?"Time's up":$"{d.Days}d {d.Hours:00}:{d.Minutes:00}:{d.Seconds:00}";detail.Text=target.ToString("d MMM yyyy h:mm tt");}else{value.Text="Set target date";detail.Text="Right-click to configure";}break;
 case "system":var m=WidgetServices.CpuMemory();value.Text=$"CPU {m.Cpu:0}%   RAM {m.RamPercent:0}%";detail.Text=$"AeroDesk process {m.ProcessMemoryMb:0} MB";break;
 case "disk":var disk=WidgetServices.DiskUsage();value.Text=$"{disk.Name} · {disk.UsedPercent:0}% used";detail.Text=$"{disk.FreeBytes/1073741824d:0.0} GB free";break;
 case "battery":value.Text=WidgetServices.Battery();detail.Text="Windows battery status";break;
 case "network":value.Text=WidgetServices.Network();detail.Text="Live network throughput";break;
 case "gpu":var gpu=WidgetServices.GpuPercent();value.Text=gpu.HasValue?$"GPU engine {gpu.Value:0}%":"GPU unavailable";detail.Text=gpu.HasValue?"Peak utilization of the Windows GPU Engine counters.":"This display driver does not expose GPU Engine counters.";break;
 case "weather":value.Text="WEATHER";if(DateTime.UtcNow-lastWeather>TimeSpan.FromMinutes(10)){lastWeather=DateTime.UtcNow;detail.Text=await WidgetServices.Weather(settings.WeatherApiKey,string.IsNullOrWhiteSpace(placement.Data)?settings.WeatherLocation:placement.Data);}break;
 case "media":value.Text="Media controls";detail.Text="Controls the active Windows media session using standard media keys.";break;
 case "custom":value.Text=placement.Title;detail.Text=placement.Data;break;
 default:value.Text=Kind;detail.Text=placement.Data;break;}}
 void OpenContext(){var menu=new ContextMenu();menu.Items.Add(MakeMenu(placement.Locked?"Unlock position":"Lock position",(_,_)=>SetLocked(!placement.Locked)));menu.Items.Add(MakeMenu(placement.ClickThrough?"Enable interaction":"Click through",(_,_)=>{placement.ClickThrough=!placement.ClickThrough;DesktopInterop.ClickThrough(this,placement.ClickThrough);Changed?.Invoke(this);}));menu.Items.Add(MakeMenu("Duplicate widget",(_,_)=>DuplicateRequested?.Invoke(this)));menu.Items.Add(MakeMenu("Configure",(_,_)=>Configure()));if(string.Equals(Kind,"Custom",StringComparison.OrdinalIgnoreCase))menu.Items.Add(MakeMenu("Export safe widget package",(_,_)=>ExportRequested?.Invoke(this)));menu.Items.Add(MakeMenu("Hide widget",(_,_)=>SetWidgetVisible(false)));menu.Items.Add(new Separator());menu.Items.Add(MakeMenu("Close widget",(_,_)=>DeleteRequested?.Invoke(this)));ContextMenu=menu;menu.IsOpen=true;}
 static MenuItem MakeMenu(string text,RoutedEventHandler handler){var i=new MenuItem{Header=text};i.Click+=handler;return i;}
 void Configure(){
  var dialog=new Window{Title="Widget visual editor",Width=410,Height=390,Owner=Application.Current.MainWindow,WindowStartupLocation=WindowStartupLocation.CenterOwner,ResizeMode=ResizeMode.NoResize};
  var title=new TextBox{Text=placement.Title,Margin=new Thickness(0,5,0,9)};
  var data=new TextBox{Text=placement.Data,AcceptsReturn=true,TextWrapping=TextWrapping.Wrap,Height=70,Margin=new Thickness(0,5,0,9)};
  var widthBox=new TextBox{Text=placement.Width.ToString("0"),Margin=new Thickness(0,4,0,9)};
  var heightBox=new TextBox{Text=placement.Height.ToString("0"),Margin=new Thickness(0,4,0,9)};
  var accent=new ComboBox{ItemsSource=new[]{"#8EA7FF","#43D9C4","#C49BFF","#FFB86B","#FF7B92"},SelectedItem=placement.Accent,Margin=new Thickness(0,4,0,12)};
  if(accent.SelectedItem==null)accent.SelectedIndex=0;
  var save=new Button{Content="Apply changes",HorizontalAlignment=HorizontalAlignment.Right};
  save.Click+=(_,_)=>{
   placement.Title=title.Text.Trim();placement.Data=data.Text.Trim();
   if(double.TryParse(widthBox.Text,out var w))placement.Width=Math.Clamp(w,160,900);
   if(double.TryParse(heightBox.Text,out var h))placement.Height=Math.Clamp(h,100,900);
   placement.Accent=accent.SelectedItem?.ToString()??"#8EA7FF";
   Width=placement.Width;Height=placement.Height;dialog.DialogResult=true;dialog.Close();
  };
  var panel=new StackPanel{Margin=new Thickness(18)};
  panel.Children.Add(new TextBlock{Text="Widget title"});panel.Children.Add(title);
  panel.Children.Add(new TextBlock{Text="Text, note or location"});panel.Children.Add(data);
  var size=new Grid();size.ColumnDefinitions.Add(new ColumnDefinition());size.ColumnDefinitions.Add(new ColumnDefinition());
  var left=new StackPanel{Margin=new Thickness(0,0,8,0)};left.Children.Add(new TextBlock{Text="Width"});left.Children.Add(widthBox);
  var right=new StackPanel();right.Children.Add(new TextBlock{Text="Height"});right.Children.Add(heightBox);
  Grid.SetColumn(right,1);size.Children.Add(left);size.Children.Add(right);panel.Children.Add(size);
  panel.Children.Add(new TextBlock{Text="Accent color"});panel.Children.Add(accent);panel.Children.Add(save);dialog.Content=panel;
  if(dialog.ShowDialog()==true){ApplyTheme();_ = Refresh();Changed?.Invoke(this);}
 }
 void ApplyTheme(){
  if(SystemParameters.HighContrast){card.Background=SystemColors.WindowBrush;card.BorderBrush=SystemColors.WindowTextBrush;value.Foreground=SystemColors.WindowTextBrush;detail.Foreground=SystemColors.WindowTextBrush;card.Opacity=1;return;}
  Color accent=Color.FromRgb(142,167,255);try{accent=(Color)ColorConverter.ConvertFromString(placement.Accent);}catch{}
  card.Background=new SolidColorBrush(light?Color.FromArgb(240,245,248,252):Color.FromArgb(238,24,32,49));
  card.BorderBrush=new SolidColorBrush(accent);
  value.Foreground=light?Brushes.DarkSlateBlue:Brushes.White;detail.Foreground=light?Brushes.DimGray:new SolidColorBrush(Color.FromRgb(174,187,210));card.Opacity=Math.Clamp(settings.Opacity,.3,1);
 }
 public void SetTheme(bool isLight){light=isLight;ApplyTheme();if(note!=null)note.Foreground=light?Brushes.Black:Brushes.White;}
 public void SetOpacity(double opacity)=>card.Opacity=Math.Clamp(opacity,.3,1);
 public void SetWidgetVisible(bool visible){placement.Visible=visible;if(visible&&!settings.Paused)Show();else Hide();Changed?.Invoke(this);}
 public void SetClickThrough(bool enabled){placement.ClickThrough=enabled;DesktopInterop.ClickThrough(this,enabled);}
 public void SetLocked(bool locked){placement.Locked=locked;ResizeMode=locked?ResizeMode.NoResize:ResizeMode.CanResizeWithGrip;Changed?.Invoke(this);}
 void SaveBounds(){const double grid=24;var snappedLeft=Math.Round(Left/grid)*grid;var snappedTop=Math.Round(Top/grid)*grid;if(Math.Abs(Left-snappedLeft)>1)Left=snappedLeft;if(Math.Abs(Top-snappedTop)>1)Top=snappedTop;placement.Left=Left;placement.Top=Top;placement.Width=Width;placement.Height=Height;try{placement.MonitorDevice=Forms.Screen.FromPoint(new System.Drawing.Point((int)(Left+Width/2),(int)(Top+Height/2))).DeviceName;}catch{}Changed?.Invoke(this);}
 protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e){base.OnMouseLeftButtonUp(e);SaveBounds();}
}