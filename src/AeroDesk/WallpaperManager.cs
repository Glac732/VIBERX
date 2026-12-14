using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms = System.Windows.Forms;
namespace AeroDesk;
public static class WallpaperManager {
 static readonly Dictionary<string,WallpaperWindow> OpenWindows=new(StringComparer.OrdinalIgnoreCase);
 public static void Apply(UserSettings settings){foreach(var s in Forms.Screen.AllScreens)if(settings.WallpaperByMonitor.TryGetValue(s.DeviceName,out var p)&&File.Exists(p))SetForMonitor(p,s.DeviceName);}
 public static void SetForMonitor(string path,string device){if(!File.Exists(path))throw new FileNotFoundException("Wallpaper not found.",path);if(OpenWindows.Remove(device,out var old))old.Close();var screen=Forms.Screen.AllScreens.FirstOrDefault(s=>string.Equals(s.DeviceName,device,StringComparison.OrdinalIgnoreCase))??Forms.Screen.PrimaryScreen;if(screen==null)return;var window=new WallpaperWindow(path,screen.Bounds.Left,screen.Bounds.Top,screen.Bounds.Width,screen.Bounds.Height);OpenWindows[device]=window;window.Show();}
 public static void CloseAll(){foreach(var w in OpenWindows.Values.ToArray())w.Close();OpenWindows.Clear();}
}
internal sealed class WallpaperWindow:Window {
 readonly DispatcherTimer gifTimer=new(){Interval=TimeSpan.FromMilliseconds(100)};readonly List<BitmapSource> frames=[];Image? image;int frameIndex;
 public WallpaperWindow(string path,int x,int y,int width,int height){Left=x;Top=y;Width=width;Height=height;WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;ShowActivated=false;Background=Brushes.Black;
 var ext=Path.GetExtension(path).ToLowerInvariant();if(ext==".gif")BuildGif(path);else if(new[]{".mp4",".wmv",".avi",".mov"}.Contains(ext))BuildVideo(path);else BuildImage(path);
 SourceInitialized+=(_,_)=>DesktopInterop.Attach(this);Closed+=(_,_)=>gifTimer.Stop();}
 void BuildImage(string path){image=new Image{Source=new BitmapImage(new Uri(path)),Stretch=Stretch.UniformToFill};Content=image;}
 void BuildVideo(string path){var player=new MediaElement{Source=new Uri(path),LoadedBehavior=MediaState.Manual,UnloadedBehavior=MediaState.Manual,Stretch=Stretch.UniformToFill,IsMuted=true};player.MediaEnded+=(_,_)=>{player.Position=TimeSpan.Zero;player.Play();};player.Loaded+=(_,_)=>player.Play();Content=player;}
 void BuildGif(string path){var decoder=new GifBitmapDecoder(new Uri(path),BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);foreach(var f in decoder.Frames){var copy=new WriteableBitmap(f);copy.Freeze();frames.Add(copy);}image=new Image{Source=frames.FirstOrDefault(),Stretch=Stretch.UniformToFill};Content=image;gifTimer.Tick+=(_,_)=>{if(frames.Count==0||image==null)return;frameIndex=(frameIndex+1)%frames.Count;image.Source=frames[frameIndex];};gifTimer.Start();}
}