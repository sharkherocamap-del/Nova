using System;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using WF=System.Windows.Forms;

namespace Nova {
// System-DPI-aware process: use one desktop-wide scale between Win32 screen coordinates and WPF DIPs.
internal static class DesktopNative {
 [StructLayout(LayoutKind.Sequential)] struct NativeRect {public int Left,Top,Right,Bottom;}
 [StructLayout(LayoutKind.Sequential)] struct LastInput {public uint Size,Time;}
 [DllImport("user32.dll")] static extern bool GetLastInputInfo(ref LastInput info);
 public static bool InputStamp(out uint stamp,out uint idle){var info=new LastInput{Size=(uint)Marshal.SizeOf(typeof(LastInput))};bool ok=GetLastInputInfo(ref info);stamp=info.Time;idle=ok?WanderRules.IdleMilliseconds(unchecked((uint)Environment.TickCount),stamp):0;if(idle>0x7fffffffU)idle=0;return ok;}
 public static bool ForegroundBounds(out int l,out int t,out int r,out int b){l=t=r=b=0;var hwnd=GetForegroundWindow();if(hwnd==IntPtr.Zero||IsIconic(hwnd))return false;uint pid;GetWindowThreadProcessId(hwnd,out pid);if(pid==OwnPid)return false;var name=new StringBuilder(256);GetClassName(hwnd,name,name.Capacity);string cls=name.ToString();if(cls=="Progman"||cls=="WorkerW"||cls=="Shell_TrayWnd"||cls=="Shell_SecondaryTrayWnd")return false;NativeRect rect;if(!GetWindowRect(hwnd,out rect))return false;l=rect.Left;t=rect.Top;r=rect.Right;b=rect.Bottom;return r>l&&b>t;}
 [DllImport("user32.dll")] static extern IntPtr GetForegroundWindow();
 [DllImport("user32.dll")] static extern bool GetWindowRect(IntPtr hwnd,out NativeRect rect);
 [DllImport("user32.dll")] static extern bool IsIconic(IntPtr hwnd);
 [DllImport("user32.dll")] static extern bool IsZoomed(IntPtr hwnd);
 [DllImport("user32.dll")] static extern uint GetWindowThreadProcessId(IntPtr hwnd,out uint pid);
 [DllImport("user32.dll",CharSet=CharSet.Unicode)] static extern int GetClassName(IntPtr hwnd,StringBuilder name,int capacity);
 [DllImport("user32.dll",EntryPoint="GetWindowLongW",SetLastError=true)] static extern int GetWindowLong(IntPtr hwnd,int index);
 [DllImport("user32.dll",EntryPoint="SetWindowLongW",SetLastError=true)] static extern int SetWindowLong(IntPtr hwnd,int index,int value);
 [DllImport("kernel32.dll")] static extern void SetLastError(uint error);
 [DllImport("user32.dll",SetLastError=true)] internal static extern bool RegisterHotKey(IntPtr hwnd,int id,uint modifiers,uint key);
 [DllImport("user32.dll",SetLastError=true)] internal static extern bool UnregisterHotKey(IntPtr hwnd,int id);
 static readonly uint OwnPid=(uint)System.Diagnostics.Process.GetCurrentProcess().Id;
 public static bool Fullscreen(WF.Screen screen){
  if(screen==null)return false;IntPtr hwnd=GetForegroundWindow();if(hwnd==IntPtr.Zero||IsIconic(hwnd))return false;
  uint pid;GetWindowThreadProcessId(hwnd,out pid);if(pid==OwnPid)return false;
  var name=new StringBuilder(256);GetClassName(hwnd,name,name.Capacity);string cls=name.ToString();if(cls=="Progman"||cls=="WorkerW"||cls=="Shell_TrayWnd"||cls=="Shell_SecondaryTrayWnd")return false;
  // A normal maximized captioned window is not fullscreen even with an auto-hidden taskbar.
  const int caption=0x00C00000;if(IsZoomed(hwnd)&&(GetWindowLong(hwnd,-16)&caption)==caption)return false;
  NativeRect r;if(!GetWindowRect(hwnd,out r))return false;var b=screen.Bounds;return DesktopRules.Covers(r.Left,r.Top,r.Right,r.Bottom,b.Left,b.Top,b.Right,b.Bottom);
 }
 public static bool SetClickThrough(IntPtr hwnd,bool enabled){if(hwnd==IntPtr.Zero)return false;const int transparent=0x20;SetLastError(0);int style=GetWindowLong(hwnd,-20);if(style==0&&Marshal.GetLastWin32Error()!=0)return false;int next=enabled?style|transparent:style&~transparent;if(next==style)return true;SetLastError(0);int prior=SetWindowLong(hwnd,-20,next);return prior!=0||Marshal.GetLastWin32Error()==0;}
 [DllImport("user32.dll",SetLastError=true)] static extern bool SetWindowPos(IntPtr hwnd,IntPtr after,int x,int y,int cx,int cy,uint flags);
 public static void Behind(IntPtr hwnd,IntPtr front){if(hwnd!=IntPtr.Zero&&front!=IntPtr.Zero&&hwnd!=front)SetWindowPos(hwnd,front,0,0,0,0,0x0213);}
 public static WF.Screen Primary(){return WF.Screen.PrimaryScreen??WF.Screen.AllScreens.First();}
 public static WF.Screen Find(string id){return WF.Screen.AllScreens.FirstOrDefault(s=>string.Equals(s.DeviceName,id,StringComparison.OrdinalIgnoreCase));}
 public static string Signature(){return string.Join(";",WF.Screen.AllScreens.OrderBy(s=>s.DeviceName).Select(s=>s.DeviceName+":"+s.Bounds+":"+s.WorkingArea+":"+s.Primary));}
}
internal sealed class DesktopHotkeys : IDisposable {
 const int First=0x4E10,Message=0x0312;readonly HwndSource source;readonly Action<int> action;readonly bool[] active=new bool[4];bool disposed;
 public static readonly string[] Names={"Ctrl+Alt+N — dashboard","","Ctrl+Alt+H — hide/show","Ctrl+Alt+T — click-through"};
 static readonly uint[] Keys={0x4E,0x51,0x48,0x54};
 public DesktopHotkeys(HwndSource s,Action<int> a){source=s;action=a;source.AddHook(Hook);}
 public void Configure(bool enabled){if(disposed||source.IsDisposed)return;for(int i=0;i<active.Length;i++){if(i==1)continue;if(active[i]&&!enabled){DesktopNative.UnregisterHotKey(source.Handle,First+i);active[i]=false;}else if(enabled&&!active[i])active[i]=DesktopNative.RegisterHotKey(source.Handle,First+i,0x4003,Keys[i]);}}
 public string Status(bool enabled){return !enabled?"Global shortcuts disabled.":string.Join("\n",Names.Select((n,i)=>string.IsNullOrEmpty(n)?null:n+(active[i]?" (active)":" (unavailable — shortcut may be in use)")).Where(n=>n!=null));}
 IntPtr Hook(IntPtr hwnd,int msg,IntPtr wParam,IntPtr lParam,ref bool handled){int id=msg==Message?wParam.ToInt32()-First:-1;if(id>=0&&id<active.Length&&active[id]){handled=true;source.Dispatcher.BeginInvoke(DispatcherPriority.Normal,new Action(()=>{if(!disposed&&active[id])action(id);}));}return IntPtr.Zero;}
 public void Dispose(){if(disposed)return;Configure(false);disposed=true;if(!source.IsDisposed)source.RemoveHook(Hook);}
}
}
