using System.Runtime.InteropServices;
using System.Text;
namespace AeroDesk;
/// <summary>Reads the Windows GPU Engine performance-counter set through PDH. Returns null when the driver does not publish it.</summary>
internal static class GpuTelemetry {
 const uint PdhMoreData=unchecked((uint)0x800007D2);const uint PdhFmtDouble=0x200;
 static IntPtr query=IntPtr.Zero;static readonly List<IntPtr> counters=[];static bool initialized;
 [DllImport("pdh.dll",CharSet=CharSet.Unicode)]static extern uint PdhOpenQuery(string? source,IntPtr user,out IntPtr handle);
 [DllImport("pdh.dll",CharSet=CharSet.Unicode)]static extern uint PdhExpandWildCardPath(string? source,string path,StringBuilder? buffer,ref uint size,uint flags);
 [DllImport("pdh.dll",CharSet=CharSet.Unicode)]static extern uint PdhAddEnglishCounter(IntPtr q,string path,IntPtr user,out IntPtr counter);
 [DllImport("pdh.dll")]static extern uint PdhCollectQueryData(IntPtr q);
 [StructLayout(LayoutKind.Explicit)]struct CounterValue{[FieldOffset(0)]public uint Status;[FieldOffset(8)]public double Value;}
 [DllImport("pdh.dll")]static extern uint PdhGetFormattedCounterValue(IntPtr counter,uint format,out uint type,out CounterValue value);
 static void Initialize(){
  if(initialized)return;initialized=true;
  try{
   if(PdhOpenQuery(null,IntPtr.Zero,out query)!=0)return;
   const string path=@"\GPU Engine(*)\Utilization Percentage";
   uint size=0;var first=PdhExpandWildCardPath(null,path,null,ref size,0);
   if(first!=PdhMoreData||size==0)return;
   var buffer=new StringBuilder((int)size);
   if(PdhExpandWildCardPath(null,path,buffer,ref size,0)!=0)return;
   foreach(var item in buffer.ToString().Split('\0',StringSplitOptions.RemoveEmptyEntries))
    if(PdhAddEnglishCounter(query,item,IntPtr.Zero,out var c)==0)counters.Add(c);
   PdhCollectQueryData(query);
  }catch{counters.Clear();}
 }
 public static double? ReadPercent(){
  Initialize();if(query==IntPtr.Zero||counters.Count==0)return null;
  try{
   if(PdhCollectQueryData(query)!=0)return null;
   double peak=0;bool found=false;
   foreach(var c in counters)if(PdhGetFormattedCounterValue(c,PdhFmtDouble,out _,out var v)==0&&v.Status==0&&double.IsFinite(v.Value)){peak=Math.Max(peak,v.Value);found=true;}
   return found?Math.Clamp(peak,0,100):null;
  }catch{return null;}
 }
}