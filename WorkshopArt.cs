using System;
using System.Windows;
using System.Windows.Media;
namespace Nova {
 static class WorkshopArt {
  public static Color ColorOf(string hex){return (Color)ColorConverter.ConvertFromString(hex);}
  static Color Shade(Color c,double k){return Color.FromRgb((byte)Math.Min(255,c.R*k),(byte)Math.Min(255,c.G*k),(byte)Math.Min(255,c.B*k));}
  public static Brush BrushOf(string hex){var b=new SolidColorBrush(ColorOf(hex));b.Freeze();return b;}
  public static Color VisorColor(string style){return style=="Tinted glass"?Color.FromRgb(17,40,59):style=="LED matrix"?Color.FromRgb(12,24,30):style=="Holographic"?Color.FromRgb(11,45,60):Color.FromRgb(4,12,22);}
  static Brush Material(RobotAppearance a){var c=ColorOf(a.ShellColor);var g=new RadialGradientBrush{Center=new Point(.34,.25),GradientOrigin=new Point(.28,.16),RadiusX=.85,RadiusY=.9};g.GradientStops.Add(new GradientStop(a.Material=="Matte"?Shade(c,1.18):Colors.White,0));g.GradientStops.Add(new GradientStop(c,a.Material=="Chrome"?.20:.38));g.GradientStops.Add(new GradientStop(Shade(c,a.Material=="Glass"?.62:.38),1));g.Freeze();return g;}
  public static void Shell(DrawingContext d,RobotAppearance a,string season){var body=Material(a);var accent=BrushOf(a.Accent);var face=new RadialGradientBrush(ColorOf(a.Visor=="Holographic"?"#224D5F":"#192A3B"),VisorColor(a.Visor));var outline=new Pen(new SolidColorBrush(Color.FromRgb(95,116,137)),2);var ear=new Rect(25,94,36,60);var ear2=new Rect(195,94,36,60);
   foreach(var r in new[]{ear,ear2}){if(a.Ear=="None")continue;if(a.Ear=="Circular")d.DrawEllipse(body,outline,new Point(r.X+r.Width/2,r.Y+r.Height/2),21,21);else if(a.Ear=="Fins")d.DrawGeometry(body,outline,Geometry.Parse("M "+(r.X+18)+",83 L "+r.X+",150 L "+(r.X+36)+",145 Z"));else d.DrawRoundedRectangle(a.Ear=="Headphones"?Brushes.DarkSlateGray:body,outline,r,13,13);d.DrawRoundedRectangle(accent,null,new Rect(r.X+13,r.Y+12,8,36),4,4);}
   if(a.Shape=="Angular"){d.DrawGeometry(body,outline,Geometry.Parse("M 78,52 L 178,52 L 216,88 L 216,168 L 178,201 L 78,201 L 40,168 L 40,88 Z"));d.DrawGeometry(face,outline,Geometry.Parse("M 82,69 L 174,69 L 198,95 L 198,158 L 174,184 L 82,184 L 58,158 L 58,95 Z"));}
   else if(a.Shape=="Rounded square"||a.Shape=="Capsule"){double radius=a.Shape=="Capsule"?59:34;d.DrawRoundedRectangle(body,outline,new Rect(40,52,176,150),radius,radius);d.DrawRoundedRectangle(face,outline,new Rect(58,69,140,116),radius*.7,radius*.7);}
   else{d.DrawEllipse(body,outline,new Point(128,126),a.Shape=="Oval"?94:88,75);d.DrawEllipse(face,outline,new Point(128,128),a.Shape=="Oval"?75:70,58);}
   if(a.Material=="Carbon fiber"){var p=new Pen(new SolidColorBrush(Color.FromArgb(65,5,12,18)),2);for(int i=0;i<8;i++)d.DrawLine(p,new Point(83+i*12,57),new Point(88+i*12,63));}
   if(season=="Classic"&&a.Antenna!="None"){foreach(int x in a.Antenna=="Double"?new[]{110,146}:new[]{128}){if(a.Antenna!="Orb")d.DrawLine(new Pen(body,5),new Point(x,54),new Point(x,30));d.DrawEllipse(accent,null,new Point(x,a.Antenna=="Orb"?21:28),7,7);}}
   if(season=="Classic"&&a.Accessory=="Glasses"){d.DrawRoundedRectangle(null,new Pen(accent,2),new Rect(78,105,42,34),8,8);d.DrawRoundedRectangle(null,new Pen(accent,2),new Rect(136,105,42,34),8,8);d.DrawLine(new Pen(accent,2),new Point(120,116),new Point(136,116));}
  }
 }
 sealed class WorkshopEffects:FrameworkElement {
  Face face;string key="";public void Set(Face f){face=f;var a=f.CustomAppearance;string next=a==null?"":a.Key+"|"+(a.Particles&&f.Motion&&a.Quality!="Low"?Math.Floor(f.MotionTime*12):0);if(next!=key){key=next;InvalidateVisual();}}
  protected override void OnRender(DrawingContext d){base.OnRender(d);if(face==null||ActualWidth<=0||ActualHeight<=0)return;var a=face.CustomAppearance;if(a==null||!a.Enabled||(!a.Ring&&!a.Particles))return;d.PushTransform(new ScaleTransform(ActualWidth/256,ActualHeight/256));var color=WorkshopArt.BrushOf(a.Accent);if(a.Ring){d.PushOpacity(.3+a.Glow*.004);d.DrawEllipse(null,new Pen(color,2),new Point(128,220),67,10);d.Pop();}if(a.Particles&&a.Quality!="Low"&&face.Motion){d.PushOpacity(.4);for(int i=0;i<(a.Quality=="Ultra"?10:5);i++){double angle=i*2.4+face.MotionTime;d.DrawEllipse(color,null,new Point(128+Math.Cos(angle)*89,214+Math.Sin(angle)*8),2,2);}d.Pop();}d.Pop();}
 }
}
