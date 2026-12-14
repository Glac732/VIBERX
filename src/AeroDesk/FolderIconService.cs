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
 public static void ValidateIconFile(string iconFile){
  if(!File.Exists(iconFile)||!Path.GetExtension(iconFile).Equals(".ico",StringComparison.OrdinalIgnoreCase))
   throw new InvalidDataException("Choose a valid .ico file.");
  var data=File.ReadAllBytes(iconFile);
  if(data.Length<22||data.Length>10*1024*1024||data[0]!=0||data[1]!=0||data[2]!=1||data[3]!=0)
   throw new InvalidDataException("The selected file is not a valid ICO image.");
  var count=BitConverter.ToUInt16(data,4);
  if(count==0||count>256||data.Length<6+count*16)
   throw new InvalidDataException("The ICO image directory is invalid.");
  for(int i=0;i<count;i++){
   int entry=6+i*16;uint size=BitConverter.ToUInt32(data,entry+8);uint offset=BitConverter.ToUInt32(data,entry+12);
   if(size==0||offset<6+count*16||offset>data.LongLength||size>data.LongLength-offset)
    throw new InvalidDataException("The ICO image contains an invalid image entry.");
  }
 }
 public static void ImportIconPack(string zipPath,string destination){
  using var archive=System.IO.Compression.ZipFile.OpenRead(zipPath);
  if(archive.Entries.Count>300||archive.Entries.Sum(e=>e.Length)>64L*1024*1024)
   throw new InvalidDataException("Icon pack exceeds the 300-file or 64 MB import limit.");
  Directory.CreateDirectory(destination);
  int imported=0;
  foreach(var entry in archive.Entries){
   if(!Path.GetExtension(entry.FullName).Equals(".ico",StringComparison.OrdinalIgnoreCase)||string.IsNullOrWhiteSpace(Path.GetFileName(entry.FullName)))continue;
   var name=Path.GetFileName(entry.FullName);
   if(name.Length>100)continue;
   var target=Path.Combine(destination,name);
   var stem=Path.GetFileNameWithoutExtension(name);var suffix=1;
   while(File.Exists(target)){target=Path.Combine(destination,stem+"-"+suffix+".ico");suffix++;}
   using(var input=entry.Open())using(var output=File.Create(target))input.CopyTo(output);
   try{ValidateIconFile(target);imported++;}
   catch{File.Delete(target);}
  }
  if(imported==0)throw new InvalidDataException("The pack contained no valid .ico files.");
 }
 public static void Apply(string folder,string iconFile){
  if(!Directory.Exists(folder))throw new DirectoryNotFoundException(folder);
  ValidateIconFile(iconFile);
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