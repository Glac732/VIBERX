using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace AeroDesk;
public sealed class DockWindow:Window {
 readonly StackPanel items=new(){Orientation=Orientation.Horizontal};readonly List<string> pinned;public event Action? PinsChanged;
 public DockWindow(List<string> paths){pinned=paths;Title="AeroDesk Dock";Width=520;Height=78;WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=Brushes.Transparent;ShowInTaskbar=false;Topmost=true;WindowStartupLocation=WindowStartupLocation.Manual;
 Loaded+=(_,_)=>{Left=(SystemParameters.PrimaryScreenWidth-Width)/2;Top=SystemParameters.PrimaryScreenHeight-Height-24;RefreshItems();};
 var border=new Border{Background=new SolidColorBrush(Color.FromArgb(230,25,32,48)),BorderBrush=new SolidColorBrush(Color.FromRgb(85,104,145)),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(22),Padding=new Thickness(10)};border.Child=items;Content=border;
 var add=new MenuItem{Header="Pin application…"};add.Click+=(_,_)=>AddApp();var hide=new MenuItem{Header="Hide dock"};hide.Click+=(_,_)=>Hide();ContextMenu=new ContextMenu();ContextMenu.Items.Add(add);ContextMenu.Items.Add(hide);}
 void RefreshItems(){items.Children.Clear();foreach(var path in pinned.ToArray()){var b=new Button{Content=System.IO.Path.GetFileNameWithoutExtension(path),Margin=new Thickness(4),Padding=new Thickness(9,7,9,7),ToolTip=path};b.Click+=(_,_)=>{try{Process.Start(new ProcessStartInfo(path){UseShellExecute=true});}catch{}};items.Children.Add(b);}if(pinned.Count==0)items.Children.Add(new TextBlock{Text="Right-click to pin apps",Foreground=Brushes.White,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(12)});}
 void AddApp(){var d=new Microsoft.Win32.OpenFileDialog{Filter="Applications and shortcuts|*.exe;*.lnk"};if(d.ShowDialog()==true&&!pinned.Contains(d.FileName,StringComparer.OrdinalIgnoreCase)){pinned.Add(d.FileName);RefreshItems();PinsChanged?.Invoke();}}
}