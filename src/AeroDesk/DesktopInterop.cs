using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
namespace AeroDesk;
internal static class DesktopInterop {
 const uint ProgmanMessage=0x052C; const int GwlStyle=-16,GwlExStyle=-20;
 const long WsChild=0x40000000L,WsPopup=unchecked((long)0x80000000),WsExTransparent=0x20L,WsExLayered=0x80000L;
 const uint SwpNoSize=1,SwpNoZOrder=4,SwpNoActivate=0x10,SwpFrameChanged=0x20;
 delegate bool EnumWindowsProc(IntPtr hwnd,IntPtr param);
 [DllImport("user32.dll",CharSet=CharSet.Auto)] static extern IntPtr FindWindow(string? cls,string? title);
 [DllImport("user32.dll",CharSet=CharSet.Auto)] static extern IntPtr FindWindowEx(IntPtr parent,IntPtr after,string? cls,string? title);
 [DllImport("user32.dll")] static extern bool EnumWindows(EnumWindowsProc cb,IntPtr param);
 [DllImport("user32.dll")] static extern IntPtr SetParent(IntPtr child,IntPtr parent);
 [DllImport("user32.dll",SetLastError=true)] static extern bool SetWindowPos(IntPtr h,IntPtr after,int x,int y,int cx,int cy,uint flags);
 [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW",SetLastError=true)] static extern IntPtr GetLong64(IntPtr h,int i);
 [DllImport("user32.dll",EntryPoint="SetWindowLongPtrW",SetLastError=true)] static extern IntPtr SetLong64(IntPtr h,int i,IntPtr v);
 [DllImport("user32.dll",EntryPoint="GetWindowLongW",SetLastError=true)] static extern int GetLong32(IntPtr h,int i);
 [DllImport("user32.dll",EntryPoint="SetWindowLongW",SetLastError=true)] static extern int SetLong32(IntPtr h,int i,int v);
 [DllImport("user32.dll",SetLastError=true)] static extern IntPtr SendMessageTimeout(IntPtr h,uint msg,IntPtr wp,IntPtr lp,uint flags,uint timeout,out IntPtr result);
 static long Get(IntPtr h,int i)=>IntPtr.Size==8?GetLong64(h,i).ToInt64():GetLong32(h,i);
 static void Set(IntPtr h,int i,long v){if(IntPtr.Size==8)SetLong64(h,i,new IntPtr(v));else SetLong32(h,i,unchecked((int)v));}
 static IntPtr FindWorker() {
  var p=FindWindow("Progman",null); if(p!=IntPtr.Zero) SendMessageTimeout(p,ProgmanMessage,new IntPtr(0xD),IntPtr.Zero,0,1000,out _);
  var result=IntPtr.Zero;
  EnumWindows((top,_)=>{if(FindWindowEx(top,IntPtr.Zero,"SHELLDLL_DefView",null)==IntPtr.Zero)return true;result=FindWindowEx(IntPtr.Zero,top,"WorkerW",null);return false;},IntPtr.Zero);
  return result;
 }
 public static bool Attach(Window w) {
  try {var h=new WindowInteropHelper(w).Handle;var worker=FindWorker();if(h==IntPtr.Zero||worker==IntPtr.Zero)return false;
   Set(h,GwlStyle,(Get(h,GwlStyle)|WsChild)&~WsPopup);SetParent(h,worker);
   SetWindowPos(h,IntPtr.Zero,(int)w.Left,(int)w.Top,(int)w.Width,(int)w.Height,SwpNoZOrder|SwpNoActivate|SwpFrameChanged);return true;
  }catch{return false;}
 }
 public static void ClickThrough(Window w,bool enabled){var h=new WindowInteropHelper(w).Handle;if(h==IntPtr.Zero)return;var ex=Get(h,GwlExStyle)|WsExLayered;Set(h,GwlExStyle,enabled?ex|WsExTransparent:ex&~WsExTransparent);SetWindowPos(h,IntPtr.Zero,0,0,0,0,SwpNoSize|SwpNoZOrder|SwpNoActivate|SwpFrameChanged);}
 public static void Move(Window w){var h=new WindowInteropHelper(w).Handle;if(h!=IntPtr.Zero)SetWindowPos(h,IntPtr.Zero,(int)w.Left,(int)w.Top,(int)w.Width,(int)w.Height,SwpNoZOrder|SwpNoActivate);}
}