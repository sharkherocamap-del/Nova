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
 sealed class DockArt:FrameworkElement {
  HousingSettings settings=new HousingSettings();double power,clock;bool charging,home;string color;string last="";
  public void Set(HousingSettings s,double p,bool c,bool h,double t,string accent){settings=s;power=p;charging=c;home=h;clock=t;color=accent??s.Color;string key=s.Style+"|"+color+"|"+s.Secondary+"|"+s.Lighting+"|"+s.Decorations+"|"+s.Battery+"|"+Math.Floor(p)+"|"+c+"|"+h+"|"+(c&&s.Lighting!="Static"?Math.Floor(t*8):0);if(key!=last){last=key;InvalidateVisual();}}
  static Brush B(string hex){return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));}
  protected override void OnRender(DrawingContext d){base.OnRender(d);if(ActualWidth<=0||ActualHeight<=0)return;d.PushTransform(new ScaleTransform(ActualWidth/180,ActualHeight/56));Brush light=B(color??settings.Color),secondary=B(settings.Secondary);if(charging&&settings.Lighting=="Rainbow"){double t=clock*2;light=new SolidColorBrush(Color.FromRgb((byte)(128+120*Math.Sin(t)),(byte)(128+120*Math.Sin(t+2.1)),(byte)(128+120*Math.Sin(t+4.2))));}
   // Housing silhouettes extend upward only within the small dock window, away from the visor.
   if(settings.Style=="Home"){d.DrawGeometry(secondary,new Pen(light,1),Geometry.Parse("M 8,34 L 8,15 L 28,2 L 48,15 L 132,15 L 152,2 L 172,15 L 172,34 Z"));if(settings.Decorations){d.DrawEllipse(Brushes.Goldenrod,null,new Point(26,19),4,4);d.DrawEllipse(Brushes.SeaGreen,null,new Point(153,20),7,9);}}
   else if(settings.Style=="Capsule"){d.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(70,100,180,220)),new Pen(light,1),new Rect(12,2,156,43),22,22);}
   else if(settings.Style=="Cyberpunk"){d.DrawGeometry(secondary,new Pen(light,1),Geometry.Parse("M 5,28 L 18,10 L 162,10 L 175,28 L 160,49 L 20,49 Z"));}
   d.DrawEllipse(new SolidColorBrush(Color.FromArgb(75,0,0,0)),null,new Point(90,42),84,13);d.DrawEllipse(secondary,new Pen(Brushes.DimGray,1),new Point(90,32),83,17);d.DrawEllipse(B("#142337"),new Pen(light,1.5),new Point(90,24),80,14);
   if(charging){double a=settings.Lighting=="Breathing"?.35+.25*Math.Sin(clock*4):.55;d.PushOpacity(a);d.DrawEllipse(light,null,new Point(90,23),62,11);d.Pop();}d.DrawEllipse(null,new Pen(light,1),new Point(90,23),60,10);
   if(settings.Battery){d.DrawRoundedRectangle(B("#0B1422"),null,new Rect(62,39,56,5),2,2);if(power>0)d.DrawRoundedRectangle(power<=20?Brushes.OrangeRed:light,null,new Rect(62,39,56*power/100,5),2,2);}
   if(settings.Decorations&&settings.Style=="Cyberpunk"){d.DrawRectangle(light,null,new Rect(15,31,12,2));d.DrawRectangle(light,null,new Rect(153,31,12,2));}d.Pop();
  }
 }
}
