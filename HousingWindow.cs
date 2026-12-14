using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Interop;
using System.Windows.Media;
using WF=System.Windows.Forms;
namespace Nova {
 // Separate small transparent window: never enlarge the wandering robot's hit-test rectangle.
 sealed class HousingWindow:Window {
  readonly DockArt art=new DockArt();readonly Robot robot;bool dragging,moved;bool? lastClickThrough;string tip;System.Drawing.Point previous;
  public HousingWindow(Robot owner){robot=owner;WindowStyle=WindowStyle.None;AllowsTransparency=true;Background=Brushes.Transparent;ResizeMode=ResizeMode.NoResize;ShowInTaskbar=false;ShowActivated=false;WindowStartupLocation=WindowStartupLocation.Manual;Content=art;
   var menu=new System.Windows.Controls.ContextMenu();Add(menu,"Charge now",robot.ChargeNow);Add(menu,"Leave dock",robot.LeaveDock);Add(menu,"Housing settings",robot.OpenHousingSettings);ContextMenu=menu;
   MouseLeftButtonDown+=(s,e)=>{if(e.ClickCount==2){robot.ChargeNow();e.Handled=true;return;}if(!robot.BeginHousingMove())return;previous=WF.Cursor.Position;dragging=CaptureMouse();moved=false;if(!dragging)robot.FinishHousingMove(false);e.Handled=true;};
   MouseMove+=(s,e)=>{if(!dragging)return;var p=WF.Cursor.Position;if(p==previous)return;robot.MoveHousing(previous,p);previous=p;moved=true;};
   MouseLeftButtonUp+=(s,e)=>{if(dragging)ReleaseMouseCapture();};LostMouseCapture+=(s,e)=>{if(dragging){dragging=false;robot.FinishHousingMove(moved);}};
  }
  void Add(System.Windows.Controls.ContextMenu m,string title,Action a){var item=new System.Windows.Controls.MenuItem{Header=title};item.Click+=(s,e)=>a();m.Items.Add(item);}
  public void UpdateDock(HousingSettings settings,double p,bool charging,bool atHome,double time,string accent){art.Set(settings,p,charging,atHome,time,accent);string next="NOVA · "+Math.Round(p)+"%"+(charging?" · Charging":atHome?" · Home":" · Away");if(tip!=next){tip=next;ToolTip=next;}}
  public bool ClickThrough(bool value){if(lastClickThrough==value)return true;bool ok=DesktopNative.SetClickThrough(new WindowInteropHelper(this).EnsureHandle(),value);if(ok)lastClickThrough=value;return ok;}
 }
}
