using System;
using System.Windows;
using System.Windows.Media;
namespace Nova {
 // Four independent silhouettes. The central aperture of tall housings is not painted,
 // so the separate transparent housing window does not cover the robot's face or drop target.
 sealed class DockArt:FrameworkElement {
  HousingSettings settings=new HousingSettings();double power,clock;bool charging;string color,last="";
  public void Set(HousingSettings s,double p,bool c,bool h,double t,string accent){settings=s;power=p;charging=c;clock=t;color=accent??s.Color;string key=s.Style+"|"+color+"|"+s.Secondary+"|"+s.Lighting+"|"+s.Decorations+"|"+s.Battery+"|"+Math.Floor(p)+"|"+c+"|"+h+"|"+(c&&s.Lighting!="Static"?Math.Floor(t*8):0);if(key!=last){last=key;InvalidateVisual();}}
  static Brush B(string hex){return new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));}
  static Brush G(string a,string b){return new LinearGradientBrush((Color)ColorConverter.ConvertFromString(a),(Color)ColorConverter.ConvertFromString(b),90);}
  static void Shape(DrawingContext d,Brush fill,Pen pen,string path){d.DrawGeometry(fill,pen,Geometry.Parse(path));}
  static void Line(DrawingContext d,Brush b,double w,double x,double y,double ex,double ey){d.DrawLine(new Pen(b,w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round},new Point(x,y),new Point(ex,ey));}
  protected override void OnRender(DrawingContext d){base.OnRender(d);if(ActualWidth<=0||ActualHeight<=0)return;d.PushTransform(new ScaleTransform(ActualWidth/180,ActualHeight/160));Brush light=B(color??settings.Color),secondary=B(settings.Secondary);if(charging&&settings.Lighting=="Rainbow"){double t=clock*2;light=new SolidColorBrush(Color.FromRgb((byte)(128+120*Math.Sin(t)),(byte)(128+120*Math.Sin(t+2.1)),(byte)(128+120*Math.Sin(t+4.2))));}double pulse=charging?(settings.Lighting=="Breathing"?.55+.35*Math.Sin(clock*4):.85):.24;
   switch(settings.Style){case "Cyberpunk":Cyberpunk(d,light,secondary,pulse);break;case "Capsule":Capsule(d,light,secondary,pulse);break;case "Home":Home(d,light,secondary,pulse);break;default:Standard(d,light,secondary,pulse);break;}
   if(settings.Battery){d.DrawRoundedRectangle(B("#08121C"),null,new Rect(62,145,56,8),3,3);if(power>0)d.DrawRoundedRectangle(power<=20?Brushes.OrangeRed:light,null,new Rect(63,146,54*HousingRules.Bound(power)/100,6),2,2);}d.Pop();
  }
  void Standard(DrawingContext d,Brush light,Brush secondary,double pulse){
   d.DrawEllipse(B("#263646"),null,new Point(90,133),84,20);
   d.DrawEllipse(G("#F3F7FA","#718396"),new Pen(secondary,1.4),new Point(90,95),85,51);
   d.DrawEllipse(G("#FFFFFF","#B9CDD9"),new Pen(secondary,1),new Point(90,76),85,45);
   d.DrawEllipse(B("#253747"),null,new Point(90,76),72,34);
   d.PushOpacity(pulse);d.DrawEllipse(null,new Pen(light,5),new Point(90,76),61,25);if(charging&&settings.Lighting!="Static")d.DrawEllipse(null,new Pen(light,1.5),new Point(90,76),45+8*Math.Sin(clock*2),17+3*Math.Sin(clock*2));d.Pop();
   d.DrawEllipse(B("#C8DCE4"),null,new Point(90,76),35,12);
  }
  void Cyberpunk(DrawingContext d,Brush light,Brush secondary,double pulse){
   Shape(d,B("#151B25"),new Pen(secondary,2),"M 6,100 L 30,76 L 150,76 L 174,100 L 164,140 L 142,156 L 38,156 L 16,140 Z");
   Shape(d,G("#526579","#1C2533"),new Pen(light,1.4),"M 6,100 L 30,76 L 150,76 L 174,100 L 148,126 L 32,126 Z");
   Shape(d,B("#0D1724"),new Pen(secondary,1),"M 44,88 L 136,88 L 150,103 L 136,116 L 44,116 L 30,103 Z");
   // Raised mechanical fins, open center for the robot.
   Shape(d,G("#394655","#101822"),new Pen(secondary,1.5),"M 7,100 L 7,48 L 20,26 L 30,37 L 30,80 L 20,99 Z");
   Shape(d,G("#394655","#101822"),new Pen(secondary,1.5),"M 173,100 L 173,48 L 160,26 L 150,37 L 150,80 L 160,99 Z");
   d.PushOpacity(pulse);foreach(double x in new[]{13.0,160.0})for(int j=0;j<3;j++)Line(d,light,2.5,x,48+j*12,x+7,43+j*12);for(int i=0;i<6;i++){double x=37+i*18;Line(d,light,3,x,121,x+9,121);}d.Pop();
   if(settings.Decorations){foreach(double x in new[]{22.0,148.0})for(int j=0;j<3;j++)Line(d,Brushes.Goldenrod,2,x+j*5,139,x+j*5+3,134);}
  }
  void Capsule(DrawingContext d,Brush light,Brush secondary,double pulse){
   // Tall open-front chamber: glass strips are confined to sides; no overlay on visor.
   Shape(d,G("#A9C1D0","#3B5266"),new Pen(secondary,1.4),"M 8,132 L 8,36 Q 8,8 36,5 L 144,5 Q 172,8 172,36 L 172,132 L 158,132 L 158,36 Q 158,20 142,18 L 38,18 Q 22,20 22,36 L 22,132 Z");
   var glass=new SolidColorBrush(Color.FromArgb(65,117,224,250));d.DrawRoundedRectangle(glass,new Pen(light,1),new Rect(10,29,10,103),5,5);d.DrawRoundedRectangle(glass,new Pen(light,1),new Rect(160,29,10,103),5,5);
   d.PushOpacity(pulse);Line(d,light,2.5,16,35,16,124);Line(d,light,2.5,164,35,164,124);Line(d,light,2,42,12,138,12);if(charging&&settings.Lighting!="Static"){double y=45+(clock*25)%70;Line(d,Brushes.White,3,16,y,16,y+10);Line(d,Brushes.White,3,164,y,164,y+10);}d.Pop();
   d.DrawRoundedRectangle(G("#506B7E","#182B3D"),new Pen(secondary,1.5),new Rect(7,130,166,28),7,7);d.DrawEllipse(B("#132739"),new Pen(light,1.5),new Point(90,132),64,9);if(settings.Decorations){d.DrawEllipse(light,null,new Point(31,145),3,3);d.DrawEllipse(light,null,new Point(149,145),3,3);}
  }
  void Home(DrawingContext d,Brush light,Brush secondary,double pulse){
   // Open miniature habitat, warm roof and wood floor, not a charging ring.
   Shape(d,G("#C98954","#6A4637"),new Pen(secondary,1.2),"M 4,40 L 90,3 L 176,40 L 166,49 L 90,16 L 14,49 Z");
   d.DrawRoundedRectangle(B("#795441"),null,new Rect(9,42,9,91),2,2);d.DrawRoundedRectangle(B("#795441"),null,new Rect(162,42,9,91),2,2);
   Shape(d,G("#E2B37F","#8A593D"),new Pen(secondary,1),"M 7,128 L 173,128 L 173,151 L 7,151 Z");
   for(int i=0;i<8;i++)Line(d,B("#98694B"),.7,14+i*21,129,14+i*21,151);
   d.DrawRoundedRectangle(G("#E8D8C2","#A68A77"),new Pen(B("#725D53"),1),new Rect(46,123,88,16),7,7);
   d.PushOpacity(pulse);Line(d,light,2,59,135,121,135);d.Pop();
   if(settings.Decorations){d.DrawRoundedRectangle(B("#A56A49"),null,new Rect(23,118,16,14),3,3);d.DrawEllipse(B("#70AD78"),null,new Point(30,112),5,10);d.DrawEllipse(B("#43885D"),null,new Point(36,109),5,9);Line(d,B("#7E5C3E"),2,150,102,150,128);d.PushOpacity(.45+.5*pulse);d.DrawEllipse(B("#FFDF92"),null,new Point(150,103),12,11);d.Pop();Shape(d,B("#EBC48D"),null,"M 142,94 L 158,94 L 162,106 L 138,106 Z");}
  }
 }
}
