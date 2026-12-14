using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Forms=System.Windows.Forms;
namespace AeroDesk;
public static class WallpaperManager {
 [System.Runtime.InteropServices.DllImport("user32.dll",CharSet=System.Runtime.InteropServices.CharSet.Auto,SetLastError=true)]
 static extern bool SystemParametersInfo(uint action,uint parameter,string value,uint flags);
 internal static void SetStaticFallback(string path){
  if(Forms.Screen.AllScreens.Length!=1)return;
  var ext=Path.GetExtension(path).ToLowerInvariant();
  if(!new[]{".jpg",".jpeg",".png",".bmp"}.Contains(ext))return;
  const uint SPI_SETDESKWALLPAPER=20,SPIF_UPDATEINIFILE=1,SPIF_SENDCHANGE=2;
  SystemParametersInfo(SPI_SETDESKWALLPAPER,0,path,SPIF_UPDATEINIFILE|SPIF_SENDCHANGE);
 }
 static readonly Dictionary<string,WallpaperWindow> OpenWindows=new(StringComparer.OrdinalIgnoreCase);static bool UserPaused,UserMuted=true;
 public static void Apply(UserSettings settings){UserPaused=settings.WallpapersPaused;UserMuted=settings.WallpapersMuted;foreach(var s in Forms.Screen.AllScreens)if(settings.WallpaperByMonitor.TryGetValue(s.DeviceName,out var p)&&File.Exists(p))SetForMonitor(p,s.DeviceName,settings.ReducedMotion,UserPaused,UserMuted);}
 public static void SetForMonitor(string path,string device,bool reducedMotion=false,bool paused=false,bool muted=true){UserPaused=paused;UserMuted=muted;if(!File.Exists(path))throw new FileNotFoundException("Wallpaper not found.",path);if(OpenWindows.Remove(device,out var old))old.Close();var screen=Forms.Screen.AllScreens.FirstOrDefault(s=>string.Equals(s.DeviceName,device,StringComparison.OrdinalIgnoreCase))??Forms.Screen.PrimaryScreen;if(screen==null)return;var window=new WallpaperWindow(path,screen.Bounds.Left,screen.Bounds.Top,screen.Bounds.Width,screen.Bounds.Height,reducedMotion,UserPaused,UserMuted);OpenWindows[device]=window;window.Show();}
 public static void SetPaused(bool paused){UserPaused=paused;foreach(var w in OpenWindows.Values)w.SetUserPaused(paused);}
 public static void SetMuted(bool muted){UserMuted=muted;foreach(var w in OpenWindows.Values)w.SetMuted(muted);}
 public static void CloseAll(){foreach(var w in OpenWindows.Values.ToArray())w.Close();OpenWindows.Clear();}
}
internal sealed class WallpaperWindow:Window {
 readonly DispatcherTimer gifTimer=new(){Interval=TimeSpan.FromMilliseconds(100)};
 readonly DispatcherTimer policyTimer=new(){Interval=TimeSpan.FromSeconds(3)};
 readonly List<BitmapSource> frames=[];Image? image;MediaElement? player;int frameIndex;readonly bool reducedMotion;bool policyPaused,userPaused,userMuted;
 public WallpaperWindow(string path,int x,int y,int width,int height,bool reduce,bool paused,bool muted){reducedMotion=reduce;userPaused=paused;userMuted=muted;Left=x;Top=y;Width=width;Height=height;WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;ShowActivated=false;Background=Brushes.Black;
 var ext=Path.GetExtension(path).ToLowerInvariant();if(ext==".gif")BuildGif(path);else if(new[]{".mp4",".wmv",".avi",".mov"}.Contains(ext))BuildVideo(path);else BuildImage(path);
 SourceInitialized+=(_,_)=>{
  if(!DesktopInterop.Attach(this)){
   Hide();
   WallpaperManager.SetStaticFallback(path);
  }
 };
 gifTimer.Tick+=(_,_)=>{if(frames.Count==0||image==null)return;frameIndex=(frameIndex+1)%frames.Count;image.Source=frames[frameIndex];};
 policyTimer.Tick+=(_,_)=>ApplyPlaybackPolicy();Loaded+=(_,_)=>{policyTimer.Start();ApplyPlaybackPolicy();};
 Closed+=(_,_)=>{gifTimer.Stop();policyTimer.Stop();player?.Stop();};
 }
 void BuildImage(string path){image=new Image{Source=new BitmapImage(new Uri(path)),Stretch=Stretch.UniformToFill};Content=image;}
 void BuildVideo(string path){player=new MediaElement{Source=new Uri(path),LoadedBehavior=MediaState.Manual,UnloadedBehavior=MediaState.Manual,Stretch=Stretch.UniformToFill,IsMuted=userMuted};player.MediaEnded+=(_,_)=>{player.Position=TimeSpan.Zero;player.Play();};player.Loaded+=(_,_)=>player.Play();Content=player;}
 void BuildGif(string path){var decoder=new GifBitmapDecoder(new Uri(path),BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);foreach(var f in decoder.Frames){var copy=new WriteableBitmap(f);copy.Freeze();frames.Add(copy);}image=new Image{Source=frames.FirstOrDefault(),Stretch=Stretch.UniformToFill};Content=image;if(!reducedMotion)gifTimer.Start();}
 public void SetUserPaused(bool paused){userPaused=paused;ApplyPlaybackPolicy();}
 public void SetMuted(bool muted){userMuted=muted;if(player!=null)player.IsMuted=muted;}
 void ApplyPlaybackPolicy(){bool pause=userPaused||reducedMotion||WidgetServices.OnBattery()||WidgetServices.FullScreen();if(pause==policyPaused)return;policyPaused=pause;if(player!=null){if(pause)player.Pause();else player.Play();}if(frames.Count>1){if(pause)gifTimer.Stop();else gifTimer.Start();}}
}