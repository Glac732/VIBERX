using System.IO;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
namespace AeroDesk;
public static class FolderIconService {
 const uint ShcneAssocChanged=0x08000000;
 static readonly string DataRoot=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"AeroDesk");
 static readonly string RecordsFile=Path.Combine(DataRoot,"folder-icons.json");
 [DllImport("shell32.dll")]static extern void SHChangeNotify(uint eventId,uint flags,IntPtr item1,IntPtr item2);
 sealed class FolderRecord { public string Folder {get;set;}=""; public int OriginalFolderAttributes {get;set;} public bool HadDesktopIni {get;set;} public int OriginalIniAttributes {get;set;} }
 static List<FolderRecord> Load(){try{return File.Exists(RecordsFile)?JsonSerializer.Deserialize<List<FolderRecord>>(File.ReadAllText(RecordsFile))??[]:[];}catch{return [];}}
 static void Save(List<FolderRecord> records){Directory.CreateDirectory(DataRoot);var temp=RecordsFile+".tmp";File.WriteAllText(temp,JsonSerializer.Serialize(records,new JsonSerializerOptions{WriteIndented=true}));File.Move(temp,RecordsFile,true);}
 static string BackupPath(string folder){var root=Path.Combine(DataRoot,"FolderIconBackups");Directory.CreateDirectory(root);var hash=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(Path.GetFullPath(folder))));return Path.Combine(root,hash+".ini");}
 static void RefreshShell()=>SHChangeNotify(ShcneAssocChanged,0,IntPtr.Zero,IntPtr.Zero);
 public static void Apply(string folder,string iconFile){
  if(!Directory.Exists(folder))throw new DirectoryNotFoundException(folder);
  if(!File.Exists(iconFile)||!Path.GetExtension(iconFile).Equals(".ico",StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Choose a valid .ico file.");
  folder=Path.GetFullPath(folder);var ini=Path.Combine(folder,"desktop.ini");var backup=BackupPath(folder);
  var records=Load();var record=records.FirstOrDefault(r=>string.Equals(r.Folder,folder,StringComparison.OrdinalIgnoreCase));
  if(record==null){record=new FolderRecord{Folder=folder,OriginalFolderAttributes=(int)File.GetAttributes(folder),HadDesktopIni=File.Exists(ini),OriginalIniAttributes=File.Exists(ini)?(int)File.GetAttributes(ini):0};records.Add(record);}
  if(record.HadDesktopIni&&File.Exists(ini)&&!File.Exists(backup)){File.SetAttributes(ini,FileAttributes.Normal);File.Copy(ini,backup);}
  var icon=Path.Combine(folder,".aerodesk-folder.ico");File.Copy(iconFile,icon,true);
  if(File.Exists(ini))File.SetAttributes(ini,FileAttributes.Normal);
  File.WriteAllText(ini,"[.ShellClassInfo]\r\nIconResource=.aerodesk-folder.ico,0\r\n");
  File.SetAttributes(ini,FileAttributes.Hidden|FileAttributes.System|FileAttributes.ReadOnly);
  File.SetAttributes(folder,File.GetAttributes(folder)|FileAttributes.ReadOnly);
  Save(records);RefreshShell();
 }
 public static void Reset(string folder){
  if(!Directory.Exists(folder))return;folder=Path.GetFullPath(folder);
  var ini=Path.Combine(folder,"desktop.ini");var icon=Path.Combine(folder,".aerodesk-folder.ico");var backup=BackupPath(folder);
  var records=Load();var record=records.FirstOrDefault(r=>string.Equals(r.Folder,folder,StringComparison.OrdinalIgnoreCase));
  try{
   bool managed=File.Exists(ini)&&File.ReadAllText(ini).Contains(".aerodesk-folder.ico",StringComparison.OrdinalIgnoreCase);
   if(managed){File.SetAttributes(ini,FileAttributes.Normal);File.Delete(ini);}
   if(record?.HadDesktopIni==true&&File.Exists(backup)){File.Copy(backup,ini,true);File.SetAttributes(ini,(FileAttributes)record.OriginalIniAttributes);}
   else if(record==null&&File.Exists(backup)){File.Copy(backup,ini,true);File.SetAttributes(ini,FileAttributes.Normal);}
   if(File.Exists(icon))File.Delete(icon);
   var attr=record==null?(File.GetAttributes(folder)&~FileAttributes.ReadOnly):(FileAttributes)record.OriginalFolderAttributes;
   File.SetAttributes(folder,attr);
   if(record!=null){records.Remove(record);Save(records);}
   if(File.Exists(backup))File.Delete(backup);
   RefreshShell();
  }catch(UnauthorizedAccessException ex){throw new InvalidOperationException("Windows denied access. Choose an ordinary folder owned by your account.",ex);}
 }
 public static IReadOnlyList<string> RestoreAll(){
  var failures=new List<string>();
  foreach(var entry in Load().ToArray()){
   try{if(Directory.Exists(entry.Folder))Reset(entry.Folder);}
   catch(Exception ex){failures.Add(entry.Folder+": "+ex.Message);}
  }
  return failures;
 }
}