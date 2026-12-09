using System;
using System.Windows;
using System.Windows.Media;
namespace Nova {
// Lightweight noninteractive overlay shared by the native and cached renderers.
// Marks stay within the original robot footprint: no moving window expansion.
sealed class RushEffects:FrameworkElement {
 RushPose pose=RushPose.Neutral;
 static Pen Make(byte a,byte r,byte g,byte b,double w){var pen=new Pen(new SolidColorBrush(Color.FromArgb(a,r,g,b)),w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};pen.Freeze();return pen;}
 static readonly Pen TrailStrong=Make(220,110,238,255,4),TrailSoft=Make(125,110,238,255,3),AlertPen=Make(255,255,209,102,5);
 public void Set(RushPose p){bool changed=Math.Abs(p.Trail-pose.Trail)>.015||Math.Abs(p.Surprise-pose.Surprise)>.015||Math.Abs(p.DX-pose.DX)>.01||Math.Abs(p.DY-pose.DY)>.01||((p.Trail==0&&p.Surprise==0)!=(pose.Trail==0&&pose.Surprise==0));pose=p;if(changed)InvalidateVisual();}
 protected override void OnRender(DrawingContext d){base.OnRender(d);if(ActualWidth<=0||ActualHeight<=0)return;d.PushTransform(new ScaleTransform(ActualWidth/128,ActualHeight/128));
  if(pose.Trail>.015){d.PushOpacity(Math.Min(1,pose.Trail));for(int i=-1;i<=1;i++){double side=i*17;double x=64-pose.DX*39-pose.DY*side,y=64-pose.DY*39+pose.DX*side;d.DrawLine(i==0?TrailStrong:TrailSoft,new Point(x,y),new Point(x-pose.DX*(i==0?17:12),y-pose.DY*(i==0?17:12)));}d.Pop();}
  if(pose.Surprise>.015){d.PushOpacity(pose.Surprise);d.DrawLine(AlertPen,new Point(108,12),new Point(108,25));d.DrawEllipse(AlertPen.Brush,null,new Point(108,32),2.6,2.6);d.Pop();}d.Pop();
 }
}
}
