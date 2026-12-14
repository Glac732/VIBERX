using System;
using System.IO;
using System.Linq;
using System.IO.Compression;
using System.Text.Json;
using AeroDesk;
using Microsoft.VisualStudio.TestTools.UnitTesting;
namespace AeroDesk.Tests;
[TestClass]
public class SettingsTests {
 [TestMethod]
 public void SettingsRoundTripPreservesThemeAndWidgets(){var value=new UserSettings{Theme="Light",Opacity=.8,Widgets=[new WidgetPlacement{Kind="Clock",Left=123,Top=456}]};var copy=JsonSerializer.Deserialize<UserSettings>(JsonSerializer.Serialize(value))!;Assert.AreEqual("Light",copy.Theme);Assert.AreEqual(.8,copy.Opacity,.001);Assert.AreEqual("Clock",copy.Widgets.Single().Kind);Assert.AreEqual(123,copy.Widgets.Single().Left);}
 [TestMethod]
 public void SettingsRoundTripPreservesPerMonitorWallpaperAndDock(){var value=new UserSettings{WallpaperByMonitor=new Dictionary<string,string>{{"DISPLAY1","C:\\wallpaper.mp4"}},DockItems=["C:\\Windows\\notepad.exe"],ReducedMotion=true};var copy=JsonSerializer.Deserialize<UserSettings>(JsonSerializer.Serialize(value))!;Assert.IsTrue(copy.ReducedMotion);Assert.AreEqual("C:\\wallpaper.mp4",copy.WallpaperByMonitor["DISPLAY1"]);Assert.AreEqual("C:\\Windows\\notepad.exe",copy.DockItems.Single());}
 [TestMethod]
 public void WidgetPlacementPreservesSizeLockAndClickThrough(){var value=new WidgetPlacement{Kind="Notes",Width=420,Height=310,Locked=true,ClickThrough=true,MonitorDevice="DISPLAY2"};var copy=JsonSerializer.Deserialize<WidgetPlacement>(JsonSerializer.Serialize(value))!;Assert.AreEqual(420,copy.Width);Assert.AreEqual(310,copy.Height);Assert.IsTrue(copy.Locked);Assert.IsTrue(copy.ClickThrough);Assert.AreEqual("DISPLAY2",copy.MonitorDevice);}
 [TestMethod]
 public void ThemeArchiveRoundTripsSettings(){var root=Path.Combine(Path.GetTempPath(),"AeroDesk-Test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);try{var path=Path.Combine(root,"theme.aerotheme");var value=new UserSettings{Theme="Light",Opacity=.72,WeatherApiKey="private-key-not-for-export",Widgets=[new WidgetPlacement{Kind="Notes",Data="test"}]};ThemeArchiveService.Export(value,path);var imported=ThemeArchiveService.Import(path,Path.Combine(root,"imported"));Assert.AreEqual("Light",imported.Theme);Assert.AreEqual(.72,imported.Opacity,.001);Assert.AreEqual("test",imported.Widgets.Single().Data);Assert.AreEqual("",imported.WeatherApiKey,"Shareable themes must not carry API credentials.");}finally{Directory.Delete(root,true);}}
 [TestMethod]
 public void CustomWidgetPackageExportsAndImports()
 {
  var root=Path.Combine(Path.GetTempPath(),"AeroDesk-PluginExport-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
  try{
   var path=Path.Combine(root,"custom-widget.zip");
   PluginPackage.Export(new WidgetPlacement{Kind="Custom",Title="My widget",Data="Hello",Accent="#43D9C4"},path);
   var imported=PluginPackage.Import(path,Path.Combine(root,"plugins"));
   Assert.AreEqual("My widget",imported.Name);Assert.AreEqual("Hello",imported.Text);Assert.AreEqual("#43D9C4",imported.Accent);
  }finally{Directory.Delete(root,true);}
 }
 [TestMethod]
 public void FolderIconValidatorRejectsInvalidIco()
 {
  var root=Path.Combine(Path.GetTempPath(),"AeroDesk-Ico-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
  try{var file=Path.Combine(root,"bad.ico");File.WriteAllBytes(file,new byte[]{1,2,3,4});Assert.ThrowsException<InvalidDataException>(()=>FolderIconService.ValidateIconFile(file));}
  finally{Directory.Delete(root,true);}
 }
 [TestMethod]
 public void SafeWidgetPackageImportsManifestOnly(){var root=Path.Combine(Path.GetTempPath(),"AeroDesk-Plugin-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);try{var path=Path.Combine(root,"sample.zip");using(var zip=ZipFile.Open(path,ZipArchiveMode.Create)){var entry=zip.CreateEntry("widget.json");using var stream=entry.Open();JsonSerializer.Serialize(stream,new SafeWidgetPlugin{Name="Test Widget",Description="A declarative sample",Text="Hello"});}var plugin=PluginPackage.Import(path,Path.Combine(root,"plugins"));Assert.AreEqual("Test Widget",plugin.Name);Assert.AreEqual("Hello",plugin.Text);Assert.IsTrue(File.Exists(Path.Combine(root,"plugins",plugin.Id+".json")));}finally{Directory.Delete(root,true);}}
 [TestMethod]
 public void SafeWidgetPackageRejectsExtraFiles(){var root=Path.Combine(Path.GetTempPath(),"AeroDesk-Plugin-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);try{var path=Path.Combine(root,"bad.zip");using(var zip=ZipFile.Open(path,ZipArchiveMode.Create)){zip.CreateEntry("widget.json");zip.CreateEntry("run.exe");}Assert.ThrowsException<InvalidDataException>(()=>PluginPackage.Import(path,Path.Combine(root,"plugins")));}finally{Directory.Delete(root,true);}}
}