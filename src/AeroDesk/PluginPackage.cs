using System.IO.Compression;
using System.Text.Json;
namespace AeroDesk;
public sealed class SafeWidgetPlugin { public string Id {get;set;}=""; public string Name {get;set;}=""; public string Description {get;set;}=""; public string Text {get;set;}=""; public string Accent {get;set;}="#8EA7FF"; }
/// <summary>Declarative JSON widgets only. This package never loads assemblies, scripts, HTML or executables.</summary>
public static class PluginPackage {
 public static SafeWidgetPlugin Import(string zipPath,string pluginRoot){
  using var zip=ZipFile.OpenRead(zipPath);
  if(zip.Entries.Count!=1||!zip.Entries[0].FullName.Equals("widget.json",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Safe widget packages must contain only widget.json.");
  var manifest=zip.GetEntry("widget.json")!;
  if(manifest.Length>128*1024)throw new InvalidDataException("Widget manifest exceeds 128 KB.");
  using var stream=manifest.Open();
  var plugin=JsonSerializer.Deserialize<SafeWidgetPlugin>(stream)??throw new InvalidDataException("Invalid widget manifest.");
  if(string.IsNullOrWhiteSpace(plugin.Name)||plugin.Name.Length>48||plugin.Text.Length>1000||plugin.Description.Length>250)throw new InvalidDataException("Widget name or content is too long.");
  if(plugin.Accent.Length!=7||!plugin.Accent.StartsWith('#')||!plugin.Accent.Skip(1).All(Uri.IsHexDigit))plugin.Accent="#8EA7FF";
  plugin.Id=Guid.NewGuid().ToString("N");Directory.CreateDirectory(pluginRoot);
  File.WriteAllText(Path.Combine(pluginRoot,plugin.Id+".json"),JsonSerializer.Serialize(plugin));return plugin;
 }
 public static void Export(WidgetPlacement placement,string destination){
  if(!string.Equals(placement.Kind,"Custom",StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Only declarative custom widgets can be exported.");
  var manifest=new SafeWidgetPlugin{Name=string.IsNullOrWhiteSpace(placement.Title)?"Custom widget":placement.Title,Description="AeroDesk declarative text widget",Text=placement.Data,Accent=placement.Accent};
  if(manifest.Name.Length>48||manifest.Text.Length>1000)throw new InvalidDataException("Widget content is too long to export.");
  using var zip=ZipFile.Open(destination,ZipArchiveMode.Create);
  using var stream=zip.CreateEntry("widget.json",CompressionLevel.Optimal).Open();
  JsonSerializer.Serialize(stream,manifest,new JsonSerializerOptions{WriteIndented=true});
 }
}