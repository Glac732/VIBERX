using System.Windows;
using System.Diagnostics;
namespace AeroDesk;
public static class CrashLogger
{
 static readonly string LogDirectory=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AeroDesk","Logs");
 public static string LogFile=>Path.Combine(LogDirectory,"AeroDesk.log");
 public static void Initialize()
 {
  AppDomain.CurrentDomain.UnhandledException+=(_,e)=>Write("AppDomain unhandled exception",e.ExceptionObject as Exception);
  TaskScheduler.UnobservedTaskException+=(_,e)=>{Write("Unobserved task exception",e.Exception);e.SetObserved();};
  if(Application.Current!=null)Application.Current.DispatcherUnhandledException+=(_,e)=>Write("WPF dispatcher exception",e.Exception);
 }
 public static void Write(string source,Exception? exception)
 {
  try{Directory.CreateDirectory(LogDirectory);File.AppendAllText(LogFile,$"[{DateTime.Now:O}] {source}{Environment.NewLine}{exception}{Environment.NewLine}{Environment.NewLine}");}catch{}
 }
 public static void OpenLog()
 {
  Directory.CreateDirectory(LogDirectory);
  if(!File.Exists(LogFile))File.WriteAllText(LogFile,"AeroDesk diagnostic log. No errors have been recorded yet."+Environment.NewLine);
  Process.Start(new ProcessStartInfo("notepad.exe",$"\"{LogFile}\""){UseShellExecute=true});
 }
}