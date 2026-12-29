using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
namespace Nova {
// Real-time native WPF scene or V2.2 cached shell, with shared expressions.
class Face:Grid {
 public string Renderer="Cached 3D";public double Yaw,Pitch,EyeX,EyeY,MotionTime;public double DocumentMouth,DockPose;public WizardPose WizardPose;
 public RobotAppearance CustomAppearance;
 readonly WorkshopEffects workshopEffects=new WorkshopEffects{IsHitTestVisible=false};
 bool Custom {get{return CustomAppearance!=null&&CustomAppearance.Enabled;}}
 LivingScene scene;readonly SeasonalEffects seasonal=new SeasonalEffects{IsHitTestVisible=false};bool failed;string previousRenderer="";
 public bool Live {get{return !failed&&LivingRules.Use3D(Renderer,RenderCapability.Tier>>16);}}
 public string RendererStatus {get{return failed?"Cached 3D (initialization/update fallback)":Live?"Native real-time 3D":"Cached 3D";}}
 public Face(){Background=Brushes.Transparent;Children.Add(workshopEffects);Children.Add(seasonal);Loaded+=(s,e)=>Refresh();}
 public void Refresh(){bool hadScene=scene!=null;if(previousRenderer!=Renderer){previousRenderer=Renderer;failed=false;}
  if(Live){try{if(scene==null){scene=new LivingScene();Children.Insert(0,scene.View);}scene.Update(this);scene.View.Visibility=Visibility.Visible;}catch(Exception ex) when (ex is InvalidOperationException||ex is ArgumentException||ex is NotSupportedException||ex is System.Runtime.InteropServices.COMException||ex is TypeInitializationException){failed=true;}}
  if(!Live&&scene!=null){Children.Remove(scene.View);scene=null;}workshopEffects.Set(this);seasonal.Set(this,Live&&scene!=null);if(scene==null||!hadScene)InvalidateVisual();
 }

 public string Mood="Idle",Skin="Pearl",Accessory="None",Season="Classic",SeasonIntensity="Festive";public bool SeasonParticles=true;public int Phase;public bool Blink,Talking,Motion,WorkFocus;
 static readonly Dictionary<string,BitmapSource> Shells=new Dictionary<string,BitmapSource>();
 static BitmapSource LoadShell(string skin){if(Array.IndexOf(Personality.Skins,skin)<0)skin="Pearl";BitmapSource cached;if(Shells.TryGetValue(skin,out cached))return cached;var b=new BitmapImage();b.BeginInit();b.UriSource=new Uri("pack://application:,,,/Assets/robot-"+(skin=="Pearl"?"shell":skin)+".png",UriKind.Absolute);b.CacheOption=BitmapCacheOption.OnLoad;b.EndInit();b.Freeze();Shells[skin]=b;return b;}
 static Brush BrushOf(byte r,byte g,byte b){var brush=new SolidColorBrush(Color.FromRgb(r,g,b));brush.Freeze();return brush;}
 static readonly Brush Cyan=BrushOf(111,240,251),Amber=BrushOf(255,211,122),Rose=BrushOf(255,139,155),Mint=BrushOf(140,251,192),Lavender=BrushOf(192,193,253);
 static readonly Brush GlowBlue=new SolidColorBrush(Color.FromArgb(42,110,237,251));
 protected override void OnRender(DrawingContext d){base.OnRender(d);if(Live&&scene!=null)return;if(ActualWidth<=0||ActualHeight<=0)return;d.DrawRectangle(Brushes.Transparent,null,new Rect(0,0,ActualWidth,ActualHeight));d.PushTransform(new ScaleTransform(ActualWidth/256,ActualHeight/256));double y=(Motion?Math.Sin(MotionTime*2.24)*2.7:0)+DockPose*5;d.PushTransform(new TranslateTransform(0,y));if(Season!="Classic"&&(Season!="Wizard"||!Custom))d.PushClip(new RectangleGeometry(new Rect(0,49,256,207)));if(Custom)WorkshopArt.Shell(d,CustomAppearance,Season);else d.DrawImage(LoadShell(Skin),new Rect(0,0,256,256));if(Season!="Classic"&&(Season!="Wizard"||!Custom))d.Pop();
  if(Mood=="Wave"&&Season!="Wizard"){var p=new Pen(BrushOf(131,161,190),9){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};Curve(d,p,210,163,242,160,238,125+Math.Sin(MotionTime*9)*8);d.DrawEllipse(Cyan,null,new Point(238,125+Math.Sin(MotionTime*9)*8),6,7);}
  if(WorkFocus||(Custom&&CustomAppearance.Accessory=="Headphones")){var headPen=new Pen(BrushOf(50,68,89),8);Curve(d,headPen,36,111,128,-4,220,111);d.DrawRoundedRectangle(BrushOf(50,68,89),null,new Rect(31,98,16,45),7,7);d.DrawRoundedRectangle(BrushOf(50,68,89),null,new Rect(209,98,16,45),7,7);}
  string accessory=Custom?CustomAppearance.Accessory:Accessory;
  if(Season=="Classic"){if(accessory=="Halo")d.DrawEllipse(null,new Pen(Amber,5),new Point(128,28),37,9);else if(accessory=="Bow"){d.DrawEllipse(Rose,null,new Point(72,49),14,9);d.DrawEllipse(Rose,null,new Point(96,49),14,9);d.DrawEllipse(Brushes.White,null,new Point(84,49),5,5);}else if(accessory=="Crown")d.DrawGeometry(Amber,null,Geometry.Parse("M 156,55 L 152,27 L 168,39 L 181,20 L 194,39 L 210,27 L 206,55 Z"));else if(accessory=="Star pin")d.DrawGeometry(Amber,null,Geometry.Parse("M 208,52 L 212,64 L 225,64 L 215,72 L 219,85 L 208,77 L 197,85 L 201,72 L 191,64 L 204,64 Z"));
  }
  DrawFeatures(d);d.Pop();d.Pop();
 }
 internal void DrawFeatures(DrawingContext d){
  if(Custom&&CustomAppearance.Visor=="LED matrix"){
   var gridBrush=new SolidColorBrush(Color.FromArgb(65,83,164,175));for(int yy=100;yy<=168;yy+=6)for(int xx=67;xx<=189;xx+=6)d.DrawEllipse(gridBrush,null,new Point(xx,yy),.8,.8);
  }else if(Custom&&CustomAppearance.Visor=="Holographic"){
   var gridPen=new Pen(new SolidColorBrush(Color.FromArgb(80,110,231,250)),1);foreach(int yy in new[]{100,112,124,136,148,160,170})d.DrawLine(gridPen,new Point(67,yy),new Point(189,yy));d.DrawLine(gridPen,new Point(71,100),new Point(71,170));d.DrawLine(gridPen,new Point(185,100),new Point(185,170));
  }else if(Custom&&CustomAppearance.Visor=="Tinted glass"){
   d.DrawLine(new Pen(new SolidColorBrush(Color.FromArgb(48,192,226,255)),2.5),new Point(69,103),new Point(187,103));
  }
  Brush color=Mood=="Overdue"||Mood=="Annoyed"?Rose:Mood=="Reminder"||Mood=="Startled"?Amber:Mood=="Sleepy"||Mood=="Yawn"?Lavender:Mood=="Happy"||Mood=="Celebrate"||Mood=="Relieved"?Mint:Cyan;
  if(Custom&&color==Cyan)color=WorkshopArt.BrushOf(CustomAppearance.EyeColor);
  var pen=new Pen(color,5){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};double dx=Mood=="LookLeft"?-10:Mood=="LookRight"?10:Math.Round(EyeX);double lx=99+dx,rx=157+dx;d.PushTransform(new TranslateTransform(0,Math.Round(EyeY)));
  if(Blink||Mood=="Sleepy"||Mood=="Yawn"){d.DrawLine(pen,new Point(lx-10,127),new Point(lx+10,127));d.DrawLine(pen,new Point(rx-10,127),new Point(rx+10,127));}
  else if(Mood=="Hearts"){foreach(double x in new[]{lx,rx}){var g=Geometry.Parse("M 0,0 C -24,-14 -10,-28 0,-14 C 10,-28 24,-14 0,0 Z");d.PushTransform(new TranslateTransform(x,140));d.DrawGeometry(Rose,null,g);d.Pop();}}
  else if(Mood=="Happy"||Mood=="Relieved"||Mood=="Celebrate"||Mood=="Excited"||Mood=="Wave"||Mood=="Bounce"||Mood=="Blush"||Mood=="Hearts"){Curve(d,pen,lx-12,130,lx,108,lx+12,130);Curve(d,pen,rx-12,130,rx,108,rx+12,130);}
  else if(Mood=="Wink"){Curve(d,pen,lx-10,126,lx,137,lx+10,126);Eye(d,color,rx,126,25);}
  else{double height=Mood=="Startled"?38:Mood=="Rush"||Mood=="Annoyed"?19:Mood=="Reminder"?34:28;Eye(d,color,lx,125,height);Eye(d,color,rx,125,(Mood=="Curious"||Mood=="Confused")?17:height);}
  if(Mood=="Annoyed"){d.DrawLine(pen,new Point(lx-11,103),new Point(lx+9,110));d.DrawLine(pen,new Point(rx-9,110),new Point(rx+11,103));}
  if(Mood=="Confused"){d.DrawLine(pen,new Point(rx-9,105),new Point(rx+9,101));}
  if(Mood=="Blush"||Mood=="Hearts"){d.DrawEllipse(Rose,null,new Point(76,143),6,3);d.DrawEllipse(Rose,null,new Point(180,143),6,3);}if(Mood=="Scan")d.DrawLine(new Pen(Mint,2),new Point(76+Phase%8*14,111),new Point(76+Phase%8*14,151));
  if(DocumentMouth>.01){double open=LivingRules.Clamp(DocumentMouth,0,1);var mouthPen=new Pen(color,3);double rxM=11+5*open,ryM=1+11*open;if(Custom&&CustomAppearance.Mouth=="Pixel")d.DrawRectangle(Brushes.Black,mouthPen,new Rect(128-rxM,153-ryM,rxM*2,ryM*2));else if(Custom&&CustomAppearance.Mouth=="Mechanical")d.DrawRoundedRectangle(Brushes.Black,mouthPen,new Rect(128-rxM,153-ryM,rxM*2,ryM*2),3,3);else d.DrawEllipse(Brushes.Black,mouthPen,new Point(128,153),rxM,ryM);if(open>.5)d.DrawEllipse(Rose,null,new Point(128,153+ryM*.48),rxM*.52,ryM*.24);}else if(Mood=="Startled")d.DrawEllipse(null,pen,new Point(128,153),6,7);else if(Mood=="Rush")d.DrawLine(pen,new Point(120,153),new Point(136,153));else if(Mood=="Annoyed")Curve(d,pen,116,155,128,145,140,155);else if(Talking&&Phase%4<2)d.DrawEllipse(color,null,new Point(128,153),8,4+Phase%3);else if(Mood=="Sleepy"||Mood=="Yawn")d.DrawEllipse(null,pen,new Point(128,153),5,5);else if(Custom&&CustomAppearance.Mouth=="Pixel"){d.DrawRectangle(color,null,new Rect(116,151,5,5));d.DrawRectangle(color,null,new Rect(121,156,14,5));d.DrawRectangle(color,null,new Rect(135,151,5,5));}else if(Custom&&CustomAppearance.Mouth=="Mechanical"){d.DrawRoundedRectangle(null,new Pen(color,2),new Rect(115,149,26,10),2,2);d.DrawLine(new Pen(color,1),new Point(128,150),new Point(128,158));}else Curve(d,pen,116,151,128,Mood=="Overdue"?145:165,140,151);
  d.Pop();
 }
 void Eye(DrawingContext d,Brush b,double x,double y,double h){if(Custom){string style=CustomAppearance.Eye;if(CustomAppearance.Glow>0){d.PushOpacity(CustomAppearance.Glow/400.0);d.DrawRoundedRectangle(b,null,new Rect(x-14,y-h/2-4,28,h+8),8,8);d.Pop();}if(style=="Round"){double r=Math.Min(14,h/2);d.DrawEllipse(b,null,new Point(x,y),r,r);d.DrawEllipse(Brushes.Black,null,new Point(x,y),r*.48,r*.48);d.DrawEllipse(Brushes.White,null,new Point(x+r*.32,y-r*.35),3,3);return;}
  if(style=="Anime"){double ry=Math.Min(19,h*.60);d.DrawEllipse(b,null,new Point(x,y),15,ry);d.DrawEllipse(Brushes.Black,null,new Point(x,y+2),8,ry*.65);d.DrawEllipse(Brushes.White,null,new Point(x-4,y-ry*.42),5,6);d.DrawEllipse(Brushes.White,null,new Point(x+5,y+ry*.32),2,2);return;}
  if(style=="Mechanical"){for(int i=0;i<3;i++){double xx=x-15+i*10,yy=y-h/2+i*2;var g=new StreamGeometry();using(var ctx=g.Open()){ctx.BeginFigure(new Point(xx,yy),true,true);ctx.LineTo(new Point(xx+8,yy+2),true,false);ctx.LineTo(new Point(xx+8,yy+h-4),true,false);ctx.LineTo(new Point(xx,yy+h-6),true,false);}d.DrawGeometry(b,null,g);}return;}
  if(style=="Pixel"){for(int row=0;row<3;row++)for(int col=0;col<3;col++){if(row==2&&col==1)continue;d.DrawRectangle(b,null,new Rect(x-13+col*9,y-h/2+row*h/3,7,Math.Max(2,h/3-2)));}return;}
  if(style=="Narrow"){var g=new StreamGeometry();using(var ctx=g.Open()){ctx.BeginFigure(new Point(x-19,y-2),true,true);ctx.LineTo(new Point(x+19,y-7),true,false);ctx.LineTo(new Point(x+19,y+2),true,false);ctx.LineTo(new Point(x-19,y+7),true,false);}d.DrawGeometry(b,null,g);return;}
  d.DrawRoundedRectangle(b,null,new Rect(x-10,y-h/2,20,h),10,10);return;}d.DrawRoundedRectangle(GlowBlue,null,new Rect(x-14,y-h/2-4,28,h+8),12,12);d.DrawRoundedRectangle(b,null,new Rect(x-10,y-h/2,20,h),10,10);d.DrawRoundedRectangle(Brushes.White,null,new Rect(x-5,y-h/2+3,5,7),2,2);}
 static void Curve(DrawingContext d,Pen p,double x,double y,double cx,double cy,double ex,double ey){var g=new StreamGeometry();using(var ctx=g.Open()){ctx.BeginFigure(new Point(x,y),false,false);ctx.QuadraticBezierTo(new Point(cx,cy),new Point(ex,ey),true,false);}d.DrawGeometry(null,p,g);}
}
}

