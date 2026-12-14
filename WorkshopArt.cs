using System;
using System.Windows;
using System.Windows.Media;
namespace Nova {
 static class WorkshopArt {
  public static Color ColorOf(string hex){return (Color)ColorConverter.ConvertFromString(hex);}
  static Color Shade(Color c,double k){return Color.FromRgb((byte)Math.Min(255,c.R*k),(byte)Math.Min(255,c.G*k),(byte)Math.Min(255,c.B*k));}
  public static Brush BrushOf(string hex){var b=new SolidColorBrush(ColorOf(hex));b.Freeze();return b;}
  public static Color VisorColor(string style){return style=="Tinted glass"?Color.FromRgb(17,40,59):style=="LED matrix"?Color.FromRgb(12,24,30):style=="Holographic"?Color.FromRgb(11,45,60):Color.FromRgb(4,12,22);}
  // Shared surface artwork for cached shell and native UV material. Glass/chrome are stylized, not physical refraction.
  static readonly System.Collections.Generic.Dictionary<string,Brush> Surfaces=new System.Collections.Generic.Dictionary<string,Brush>();
  public static Brush SurfaceMaterial(RobotAppearance a){string key=a.Material+"|"+a.ShellColor;Brush cached;if(Surfaces.TryGetValue(key,out cached))return cached;var c=ColorOf(a.ShellColor);var group=new DrawingGroup();using(var d=group.Open()){
   var baseRect=new Rect(0,0,100,100);Brush fill;
   if(a.Material=="Chrome"||a.Material=="Gold"){
    var g=new LinearGradientBrush{StartPoint=new Point(.1,0),EndPoint=new Point(.8,1)};g.GradientStops.Add(new GradientStop(a.Material=="Gold"?Color.FromRgb(255,242,207):Colors.White,0));g.GradientStops.Add(new GradientStop(c,.28));g.GradientStops.Add(new GradientStop(Shade(c,a.Material=="Gold"?.72:.30),.48));g.GradientStops.Add(new GradientStop(a.Material=="Gold"?Color.FromRgb(239,213,157):Colors.White,.53));g.GradientStops.Add(new GradientStop(Shade(c,a.Material=="Gold"?.80:.55),.78));g.GradientStops.Add(new GradientStop(c,1));fill=g;
   }else if(a.Material=="Matte")fill=new LinearGradientBrush(c,Shade(c,.78),90);
   else{var g=new RadialGradientBrush{Center=new Point(.34,.25),GradientOrigin=new Point(.28,.16),RadiusX=.85,RadiusY=.9};g.GradientStops.Add(new GradientStop(a.Material=="Carbon fiber"?Shade(c,1.12):Colors.White,0));g.GradientStops.Add(new GradientStop(c,.38));g.GradientStops.Add(new GradientStop(Shade(c,a.Material=="Glass"?.48:.38),1));fill=g;}
   d.DrawRectangle(fill,null,baseRect);
   if(a.Material=="Metallic"){for(int i=0;i<50;i++)d.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb((byte)(i%3==0?36:15),235,245,255)),.45),new Point(0,2*i),new Point(100,2*i));}
   else if(a.Material=="Carbon fiber"){for(int y=0;y<10;y++)for(int x=0;x<10;x++){bool flip=(x+y)%2==0;d.DrawRectangle(new SolidColorBrush(Color.FromArgb((byte)(flip?120:64),5,10,16)),null,new Rect(x*10,y*10,10,10));for(int k=0;k<3;k++){var pen=new Pen(new SolidColorBrush(Color.FromArgb(60,180,195,210)),.6);if(flip)d.DrawLine(pen,new Point(x*10+k*3,y*10),new Point(x*10+k*3,y*10+10));else d.DrawLine(pen,new Point(x*10,y*10+k*3),new Point(x*10+10,y*10+k*3));}}}
   else if(a.Material=="Glass"){var trace=new Pen(new SolidColorBrush(Color.FromArgb(150,180,248,255)),1.2);for(int i=0;i<4;i++){int y=12+i*22;d.DrawGeometry(null,trace,Geometry.Parse("M 4,"+y+" H 16 L 24,"+(y+6)+" H 76 L 84,"+y+" H 96"));d.DrawEllipse(Brushes.LightCyan,null,new Point(16,y),1.7,1.7);d.DrawEllipse(Brushes.LightCyan,null,new Point(84,y),1.7,1.7);}d.DrawRoundedRectangle(new SolidColorBrush(Color.FromArgb(75,205,245,255)),new Pen(Brushes.LightCyan,.8),new Rect(34,31,32,38),4,4);}
  }group.Freeze();var b=new DrawingBrush(group){Stretch=Stretch.Fill};b.Freeze();if(Surfaces.Count>=64)Surfaces.Clear();Surfaces[key]=b;return b;}
  public static void Shell(DrawingContext d,RobotAppearance a,string season){var body=SurfaceMaterial(a);var accent=BrushOf(a.Accent);var face=new RadialGradientBrush(ColorOf(a.Visor=="Holographic"?"#224D5F":"#192A3B"),VisorColor(a.Visor));var outline=new Pen(new SolidColorBrush(Color.FromRgb(95,116,137)),2);double side=a.Shape=="Oval"?43:a.Shape=="Capsule"?15:25;var ear=new Rect(side,94,36,60);var ear2=new Rect(220-side,94,36,60);
   foreach(var r in new[]{ear,ear2}){if(a.Ear=="None")continue;if(a.Ear=="Circular"){d.DrawEllipse(body,outline,new Point(r.X+18,r.Y+30),22,22);d.DrawEllipse(Brushes.DarkSlateGray,new Pen(accent,2),new Point(r.X+18,r.Y+30),14,14);d.DrawEllipse(accent,null,new Point(r.X+18,r.Y+30),5,5);}else if(a.Ear=="Fins"){d.DrawGeometry(body,outline,Geometry.Parse("M "+(r.X+18)+",77 L "+r.X+",155 L "+(r.X+36)+",140 Z"));d.DrawLine(new Pen(accent,3),new Point(r.X+18,93),new Point(r.X+10,141));}else if(a.Ear=="Headphones"){d.DrawRoundedRectangle(Brushes.DarkSlateGray,outline,new Rect(r.X-3,r.Y-6,42,72),10,10);d.DrawRoundedRectangle(body,new Pen(accent,2),new Rect(r.X+5,r.Y+5,26,50),9,9);}else{d.DrawRoundedRectangle(body,outline,r,13,13);d.DrawRoundedRectangle(accent,null,new Rect(r.X+13,r.Y+12,8,36),4,4);}}
   if(a.Shape=="Angular"){d.DrawGeometry(body,outline,Geometry.Parse("M 78,52 L 178,52 L 216,88 L 216,168 L 178,201 L 78,201 L 40,168 L 40,88 Z"));d.DrawGeometry(face,outline,Geometry.Parse("M 82,69 L 174,69 L 198,95 L 198,158 L 174,184 L 82,184 L 58,158 L 58,95 Z"));}
   else if(a.Shape=="Rounded square"){d.DrawRoundedRectangle(body,outline,new Rect(36,53,184,145),21,21);d.DrawRoundedRectangle(face,outline,new Rect(50,68,156,113),14,14);}
   else if(a.Shape=="Capsule"){d.DrawRoundedRectangle(body,outline,new Rect(27,76,202,112),52,52);d.DrawRoundedRectangle(face,outline,new Rect(45,88,166,88),37,37);d.DrawRoundedRectangle(accent,null,new Rect(71,181,30,6),3,3);d.DrawRoundedRectangle(accent,null,new Rect(155,181,30,6),3,3);}
   else{d.DrawEllipse(body,outline,new Point(128,126),a.Shape=="Oval"?65:88,a.Shape=="Oval"?84:75);d.DrawEllipse(face,outline,new Point(128,128),a.Shape=="Oval"?62:70,a.Shape=="Oval"?67:58);}
   if(season=="Classic"&&a.Antenna!="None"){foreach(int x in a.Antenna=="Double"?new[]{110,146}:new[]{128}){if(a.Antenna!="Orb")d.DrawLine(new Pen(body,5),new Point(x,54),new Point(x,30));d.DrawEllipse(accent,null,new Point(x,a.Antenna=="Orb"?21:28),7,7);}}
   if(season=="Classic"&&a.Accessory=="Glasses"){d.DrawRoundedRectangle(null,new Pen(accent,2),new Rect(78,105,42,34),8,8);d.DrawRoundedRectangle(null,new Pen(accent,2),new Rect(136,105,42,34),8,8);d.DrawLine(new Pen(accent,2),new Point(120,116),new Point(136,116));}
  }
 }
 sealed class WorkshopEffects:FrameworkElement {
  Face face;string key="";public void Set(Face f){face=f;var a=f.CustomAppearance;string next=a==null?"":a.Key+"|"+(a.Particles&&f.Motion&&a.Quality!="Low"?Math.Floor(f.MotionTime*12):0);if(next!=key){key=next;InvalidateVisual();}}
  protected override void OnRender(DrawingContext d){base.OnRender(d);if(face==null||ActualWidth<=0||ActualHeight<=0)return;var a=face.CustomAppearance;if(a==null||!a.Enabled||(!a.Ring&&!a.Particles))return;d.PushTransform(new ScaleTransform(ActualWidth/256,ActualHeight/256));var color=WorkshopArt.BrushOf(a.Accent);if(a.Ring){d.PushOpacity(.3+a.Glow*.004);d.DrawEllipse(null,new Pen(color,2),new Point(128,220),67,10);d.Pop();}if(a.Particles&&a.Quality!="Low"&&face.Motion){d.PushOpacity(.4);for(int i=0;i<(a.Quality=="Ultra"?10:5);i++){double angle=i*2.4+face.MotionTime;d.DrawEllipse(color,null,new Point(128+Math.Cos(angle)*89,214+Math.Sin(angle)*8),2,2);}d.Pop();}d.Pop();}
 }
}
