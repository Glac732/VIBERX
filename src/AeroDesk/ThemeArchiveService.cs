using System.IO.Compression;
using System.Text.Json;
namespace AeroDesk;
public static class ThemeArchiveService {
 static readonly JsonSerializerOptions Options=new(){WriteIndented=true};
 public static void Export(UserSettings settings,string destination){
  var copy=JsonSerializer.Deserialize<UserSettings>(JsonSerializer.Serialize(settings))!;
  copy.WeatherApiKey = ""; // API credentials are device-local secrets, never part of a shareable theme.
  using var zip=ZipFile.Open(destination,ZipArchiveMode.Create);
  var index=0;
  foreach(var monitor in copy.WallpaperByMonitor.Keys.ToArray()){
   var source=copy.WallpaperByMonitor[monitor];
   if(!File.Exists(source)){copy.WallpaperByMonitor.Remove(monitor);continue;}
   var name=index.ToString("D2")+"_"+Path.GetFileName(source);
   zip.CreateEntryFromFile(source,"media/"+name,CompressionLevel.Optimal);
   copy.WallpaperByMonitor[monitor]="theme-media/"+name;
   index++;
  }
  using var stream=zip.CreateEntry("aerodesk-theme.json",CompressionLevel.Optimal).Open();
  JsonSerializer.Serialize(stream,copy,Options);
 }
 public static UserSettings Import(string source,string importRoot){
  using var zip=ZipFile.OpenRead(source);
  if(zip.Entries.Count>256||zip.Entries.Sum(e=>e.Length)>150_000_000)throw new InvalidDataException("Theme archive exceeds the import limits.");
  var config=zip.GetEntry("aerodesk-theme.json")??throw new InvalidDataException("AeroDesk theme manifest not found.");
  if(config.Length>2_000_000)throw new InvalidDataException("Theme configuration is too large.");
  var root=Path.GetFullPath(importRoot);Directory.CreateDirectory(root);
  foreach(var entry in zip.Entries){
   var normalized=entry.FullName.Replace('\\','/');
   if(Path.IsPathRooted(normalized)||normalized.Split('/').Any(p=>p==".."))throw new InvalidDataException("Unsafe path in theme archive.");
   if(!normalized.StartsWith("media/",StringComparison.OrdinalIgnoreCase))continue;
   var ext=Path.GetExtension(normalized).ToLowerInvariant();
   if(!new[]{".mp4",".wmv",".avi",".mov",".gif",".png",".jpg",".jpeg",".bmp"}.Contains(ext))throw new InvalidDataException("Unsupported theme media type.");
   var target=Path.GetFullPath(Path.Combine(root,normalized.Replace('/',Path.DirectorySeparatorChar)));
   if(!target.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Unsafe theme media path.");
   Directory.CreateDirectory(Path.GetDirectoryName(target)!);entry.ExtractToFile(target,true);
  }
  using var input=config.Open();
  var settings=JsonSerializer.Deserialize<UserSettings>(input)??throw new InvalidDataException("Theme settings are invalid.");
  settings.WeatherApiKey = ""; // Imported themes cannot inject or replace local API credentials.
  settings.Opacity=Math.Clamp(settings.Opacity,.3,1);
  settings.Widgets=settings.Widgets.Where(w=>w!=null&&double.IsFinite(w.Left)&&double.IsFinite(w.Top)&&w.Left>-100000&&w.Left<100000&&w.Top>-100000&&w.Top<100000).ToList();
  foreach(var key in settings.WallpaperByMonitor.Keys.ToArray()){
   var value=settings.WallpaperByMonitor[key];
   if(value.StartsWith("theme-media/",StringComparison.OrdinalIgnoreCase)){
    var name=Path.GetFileName(value);var file=Path.Combine(root,"media",name);
    if(File.Exists(file))settings.WallpaperByMonitor[key]=file;else settings.WallpaperByMonitor.Remove(key);
   } else settings.WallpaperByMonitor.Remove(key);
  }
  return settings;
 }
 public static void Backup(UserSettings settings,string path)=>File.WriteAllText(path,JsonSerializer.Serialize(settings,Options));
 public static UserSettings Restore(string path)=>JsonSerializer.Deserialize<UserSettings>(File.ReadAllText(path))??throw new InvalidDataException("Backup file is invalid.");
}