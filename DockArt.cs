using System;
using System.Windows;
using System.Windows.Media;
namespace Nova {
 // Four independent silhouettes. Tall housings have recessed back walls, but no front overlay.
 // The separate housing window stays behind the robot and its drop target.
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
  // Perspective depth is baked into the drawing, so no extra 3D viewport or timer is needed.
  static Brush Gradient(string a,string b,double angle){return new LinearGradientBrush((Color)ColorConverter.ConvertFromString(a),(Color)ColorConverter.ConvertFromString(b),angle);}
  static Brush Glow(string hex){var c=(Color)ColorConverter.ConvertFromString(hex);return new RadialGradientBrush(c,Color.FromArgb(0,c.R,c.G,c.B));}
  void Capsule(DrawingContext d,Brush light,Brush secondary,double pulse){
   // Recessed cylindrical chamber: the back is behind NOVA, front is open.
   var edge=new Pen(secondary,.85);var darkEdge=new Pen(B("#192B3B"),.8);
   d.DrawEllipse(Glow("#4B000000"),null,new Point(90,148),88,12);
   Shape(d,Gradient("#243C50","#0B1826",0),edge,"M 25,32 Q 25,15 90,15 Q 155,15 155,32 L 155,124 Q 90,142 25,124 Z");
   // Curved rear wall and inset brushed-metal panels, dark in the middle to set off the face.
   Shape(d,Gradient("#466678","#142638",0),null,"M 29,38 Q 42,28 55,32 L 55,125 Q 42,126 29,119 Z");
   Shape(d,Gradient("#152637","#567586",0),null,"M 125,32 Q 144,30 151,38 L 151,119 Q 138,126 125,125 Z");
   for(int j=0;j<5;j++){double yy=45+j*15;Line(d,B("#526E80"),.65,30,yy,49,yy+3);Line(d,B("#526E80"),.65,131,yy+3,150,yy);}
   d.PushOpacity(.20+pulse*.24);d.DrawEllipse(Glow("#A25BE5FF"),null,new Point(90,83),56,60);d.Pop();
   // The transparent side walls are shaded as curved glass rather than solid bars.
   var glass=new LinearGradientBrush(Color.FromArgb(110,125,218,241),Color.FromArgb(16,70,149,189),0);
   Shape(d,glass,new Pen(B("#78A9BF"),.7),"M 14,40 Q 17,26 34,24 L 38,123 Q 23,126 14,132 Z");
   Shape(d,glass,new Pen(B("#78A9BF"),.7),"M 146,24 Q 163,26 166,40 L 166,132 Q 157,126 142,123 Z");
   Line(d,B("#B8DEEB"),1.4,19,42,19,120);Line(d,B("#B8DEEB"),1,161,42,161,120);
   // Elliptical upper canopy, bevel, underside, and recessed light channel.
   d.DrawEllipse(Gradient("#607B8C","#14283A",90),darkEdge,new Point(90,28),78,18);
   d.DrawEllipse(Gradient("#D4E4EA","#416072",90),edge,new Point(90,18),78,14);
   d.DrawEllipse(Gradient("#29485A","#101F2D",90),edge,new Point(90,18),59,9);
   d.DrawEllipse(null,new Pen(light,1.8),new Point(90,20),47,6.5);
   // Side pistons and illuminated conduits, kept clear of the central visor.
   foreach(double xx in new[]{12.0,168.0}){d.DrawRoundedRectangle(Gradient("#7996A6","#253F53",0),darkEdge,new Rect(xx-5,38,10,87),4,4);d.DrawRoundedRectangle(B("#112636"),null,new Rect(xx-2,46,4,70),2,2);d.PushOpacity(pulse);Line(d,light,2,xx,48,xx,114);if(charging&&settings.Lighting!="Static"){double yy=48+(clock*22)%56;Line(d,Brushes.White,2.8,xx,yy,xx,yy+8);}d.Pop();}
   // Thick elliptical plinth: top deck lands at y=131.2; front wall and trim show depth.
   Shape(d,Gradient("#647C8D","#14283A",90),edge,"M 8,132 L 8,145 Q 90,170 172,145 L 172,132 Z");
   d.DrawEllipse(Gradient("#A9C2D0","#365266",90),darkEdge,new Point(90,130),82,15);
   d.DrawEllipse(Gradient("#263F51","#091924",90),edge,new Point(90,131.2),63,10);
   d.PushOpacity(pulse);d.DrawEllipse(null,new Pen(light,2),new Point(90,131.2),51,7);d.DrawEllipse(null,new Pen(light,.7),new Point(90,131.2),39,5);d.Pop();
   if(settings.Decorations){foreach(double xx in new[]{28.0,152.0}){d.DrawRoundedRectangle(B("#152738"),edge,new Rect(xx-8,139,16,7),2,2);d.DrawEllipse(light,null,new Point(xx,142.5),1.8,1.8);} }
  }
  void Home(DrawingContext d,Brush light,Brush secondary,double pulse){
   // Miniature cutaway room. Receding floorboards, bevelled walls, roof overhang and shadows.
   var woodEdge=new Pen(B("#60473A"),.8);var trim=new Pen(B("#E3C8A0"),.75);
   d.DrawEllipse(Glow("#4D000000"),null,new Point(90,149),88,11);
   Shape(d,Gradient("#6D5447","#30292A",90),woodEdge,"M 8,132 L 90,114 L 172,132 L 172,146 L 90,158 L 8,146 Z");
   // Recessed rear wall and side returns: three different light levels give a real room-like depth.
   Shape(d,Gradient("#E2D2B9","#A48C78",90),woodEdge,"M 25,48 L 90,15 L 155,48 L 155,116 L 90,126 L 25,116 Z");
   Shape(d,Gradient("#BA9C7B","#74584B",0),woodEdge,"M 8,46 L 25,48 L 25,116 L 8,132 Z");
   Shape(d,Gradient("#72594B","#C4A686",0),woodEdge,"M 155,48 L 172,46 L 172,132 L 155,116 Z");
   // Small recessed window in the back wall; the center stays visually calm behind the face.
   d.DrawRoundedRectangle(B("#886A58"),null,new Rect(113,52,30,33),3,3);
   d.DrawRoundedRectangle(Gradient("#264C64","#8DB8C4",90),trim,new Rect(116,55,24,27),2,2);
   Line(d,B("#D8C1A1"),1.5,128,55,128,82);Line(d,B("#D8C1A1"),1.5,116,68,140,68);
   // Roof surfaces, fascia and tiles show depth rather than a single outline.
   Shape(d,Gradient("#D6A577","#85583E",40),woodEdge,"M 1,44 L 74,4 L 90,7 L 17,52 Z");
   Shape(d,Gradient("#AF7C55","#684735",140),woodEdge,"M 90,7 L 106,4 L 179,44 L 163,52 Z");
   Shape(d,Gradient("#C88E5D","#80523B",90),woodEdge,"M 1,44 L 90,7 L 179,44 L 172,53 L 90,17 L 8,53 Z");
   Line(d,B("#F0D2A5"),1.4,9,44,90,10);Line(d,B("#D6A477"),1.2,90,10,171,44);
   // Floor plane follows perspective, landing surface at y=128 (same shared geometry).
   Shape(d,Gradient("#DAB687","#A47754",90),woodEdge,"M 25,116 L 155,116 L 172,134 L 90,147 L 8,134 Z");
   for(int j=0;j<8;j++){double x=25+j*18.5;Line(d,B("#A27B59"),.65,x,116,8+j*23.4,134+Math.Min(j,7-j)*3.2);}
   for(int j=0;j<3;j++){double yy=120+j*5;Line(d,B("#AE8766"),.45,24-j*5,yy,156+j*5,yy);}
   // Rug, cushion and contact shadow add layered furniture volumes.
   d.DrawEllipse(B("#765A4E"),null,new Point(90,134),53,8);
   d.DrawEllipse(Gradient("#9DB4A9","#536F69",90),trim,new Point(90,130),51,10);d.DrawEllipse(null,new Pen(secondary,1),new Point(90,130),46,8);
   d.DrawEllipse(B("#847565"),null,new Point(90,130),37,7);
   d.DrawEllipse(Gradient("#FFF1D6","#B6A28C",90),new Pen(B("#A7927D"),.7),new Point(90,125),38,9);
   d.DrawEllipse(null,new Pen(B("#E8D6BA"),.6),new Point(90,125),32,6);
   d.PushOpacity(pulse*.75);Line(d,light,1.5,68,135,112,135);d.Pop();
   if(settings.Decorations){
    // Shelf and tiny objects. Potted plant and lamp have elliptical top planes and soft shadows.
    Shape(d,Gradient("#D6B18A","#795640",90),woodEdge,"M 30,81 L 56,81 L 61,85 L 34,87 Z");
    d.DrawRoundedRectangle(Gradient("#708C87","#334F50",0),null,new Rect(33,72,5,10),1,1);d.DrawRoundedRectangle(B("#C38363"),null,new Rect(39,70,5,12),1,1);d.DrawRoundedRectangle(B("#D6B278"),null,new Rect(45,73,5,9),1,1);
    d.DrawEllipse(B("#806450"),null,new Point(29,132),13,3);Shape(d,Gradient("#D6A17F","#88533F",0),woodEdge,"M 20,116 L 38,116 L 35,130 L 23,130 Z");d.DrawEllipse(B("#534033"),null,new Point(29,116),9,3);
    Line(d,B("#52734D"),1.4,29,115,29,101);d.DrawEllipse(Gradient("#A0BE7C","#426D4D",40),null,new Point(23,104),5,9);d.DrawEllipse(Gradient("#9BC37B","#446E4D",140),null,new Point(35,101),5,10);
    d.DrawEllipse(B("#81634E"),null,new Point(149,129),12,3);Line(d,B("#9A794F"),2,149,101,149,127);d.PushOpacity(.42+pulse*.40);d.DrawEllipse(Glow("#A6FFD18B"),null,new Point(149,102),23,24);d.Pop();
    Shape(d,Gradient("#FFE8B8","#C8944F",0),new Pen(B("#B58A57"),.7),"M 142,89 L 156,89 L 162,103 Q 149,108 136,103 Z");d.DrawEllipse(B("#FFF0C6"),null,new Point(149,103),13,2.5);
   }
  }
 }
}
