using System.Windows;
using Microsoft.Win32;
namespace AeroDesk;
public partial class App : Application
{
 protected override void OnStartup(StartupEventArgs e)
 {
  base.OnStartup(e);
  CrashLogger.Initialize();
  if(e.Args.Any(x=>string.Equals(x,"--uninstall-cleanup",StringComparison.OrdinalIgnoreCase)))
  {
   var failures=FolderIconService.RestoreAll();
   try{using var key=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run",true);key?.DeleteValue("AeroDesk",false);}catch{}
   if(failures.Count>0)
   {
    var report=string.Join(Environment.NewLine,failures);
    try{File.WriteAllText(Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AeroDesk-uninstall-restore-errors.txt"),report);}catch{}
   }
   Shutdown(failures.Count==0?0:1);
   return;
  }
  var window=new MainWindow();
  MainWindow=window;
  window.Show();
 }
}