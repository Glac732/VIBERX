using System.Diagnostics;
using System.Net.NetworkInformation;
using System.Runtime.InteropServices;
using System.Text.Json;
namespace AeroDesk;
internal static class WidgetServices {
 static readonly HttpClient Http=new(){Timeout=TimeSpan.FromSeconds(8)};
 static ulong oldIdle,oldTotal;static long oldRx,oldTx;static DateTime oldNet=DateTime.UtcNow;
 [StructLayout(LayoutKind.Sequential)]struct FT{public uint Lo,Hi;public ulong Value=>((ulong)Hi<<32)|Lo;}
 [DllImport("kernel32.dll")]static extern bool GetSystemTimes(out FT idle,out FT kernel,out FT user);
 [StructLayout(LayoutKind.Sequential)]struct Power{public byte Ac,Battery,Percent,Reserved;public uint Life,Full;}
 [DllImport("kernel32.dll")]static extern bool GetSystemPowerStatus(out Power status);
 public static (double Cpu,double MemoryMb) CpuMemory(){double cpu=0;if(GetSystemTimes(out var i,out var k,out var u)){ulong total=k.Value+u.Value,delta=total-oldTotal;if(oldTotal!=0&&delta>0)cpu=Math.Clamp(100d*(delta-(i.Value-oldIdle))/delta,0,100);oldIdle=i.Value;oldTotal=total;}using var p=Process.GetCurrentProcess();return(cpu,p.WorkingSet64/1048576d);}
 public static string Battery(){if(!GetSystemPowerStatus(out var s))return "Battery telemetry unavailable";if(s.Battery==128)return "No battery detected";return (s.Percent==255?"—":s.Percent+"%")+(s.Ac==1?" · Plugged in":s.Ac==0?" · On battery":"");}
 public static string Network(){long rx=0,tx=0;foreach(var n in NetworkInterface.GetAllNetworkInterfaces())if(n.OperationalStatus==OperationalStatus.Up&&n.NetworkInterfaceType!=NetworkInterfaceType.Loopback){var s=n.GetIPv4Statistics();rx+=s.BytesReceived;tx+=s.BytesSent;}var now=DateTime.UtcNow;var sec=Math.Max(.2,(now-oldNet).TotalSeconds);var down=Math.Max(0,rx-oldRx)/sec/1024d;var up=Math.Max(0,tx-oldTx)/sec/1024d;oldRx=rx;oldTx=tx;oldNet=now;return $"DOWN {down:0.0} KB/s   UP {up:0.0} KB/s";}
 public static async Task<string> Weather(string key,string city){if(string.IsNullOrWhiteSpace(key))return "Add your WeatherAPI.com key in settings";try{var url="https://api.weatherapi.com/v1/current.json?key="+Uri.EscapeDataString(key)+"&q="+Uri.EscapeDataString(city);using var response=await Http.GetAsync(url);response.EnsureSuccessStatusCode();using var stream=await response.Content.ReadAsStreamAsync();using var doc=await JsonDocument.ParseAsync(stream);var root=doc.RootElement;var c=root.GetProperty("current");return root.GetProperty("location").GetProperty("name").GetString()+" · "+c.GetProperty("temp_c").GetDouble().ToString("0")+"°C\n"+c.GetProperty("condition").GetProperty("text").GetString()+" · Humidity "+c.GetProperty("humidity").GetInt32()+"%";}catch(Exception e){return "Weather unavailable: "+e.Message;}}
 [StructLayout(LayoutKind.Sequential)]struct Input{public uint Type;public Union Data;}
 [StructLayout(LayoutKind.Explicit)]struct Union{[FieldOffset(0)]public Key Key;}
 [StructLayout(LayoutKind.Sequential)]struct Key{public ushort Vk,Scan;public uint Flags,Time;public IntPtr Extra;}
 [DllImport("user32.dll",SetLastError=true)]static extern uint SendInput(uint count,Input[] inputs,int size);
 public static void MediaKey(ushort key){var i=new Input{Type=1,Data=new Union{Key=new Key{Vk=key}}};SendInput(1,new[]{i},Marshal.SizeOf<Input>());i.Data.Key.Flags=2;SendInput(1,new[]{i},Marshal.SizeOf<Input>());}
 [StructLayout(LayoutKind.Sequential)]struct Rect{public int L,T,R,B;}
 [DllImport("user32.dll")]static extern IntPtr GetForegroundWindow();[DllImport("user32.dll")]static extern bool GetWindowRect(IntPtr h,out Rect r);
 public static bool FullScreen(){var h=GetForegroundWindow();if(h==IntPtr.Zero||!GetWindowRect(h,out var r))return false;return Math.Abs(r.R-r.L-System.Windows.SystemParameters.PrimaryScreenWidth)<8&&Math.Abs(r.B-r.T-System.Windows.SystemParameters.PrimaryScreenHeight)<8;}
}