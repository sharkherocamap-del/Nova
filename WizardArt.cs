using System;
using System.Windows;
using System.Windows.Media;

namespace Nova {
 // Shared shaded 2.5D artwork. The native renderer uses its own fitted 3D hat;
 // the wand and particles deliberately stay in screen space to protect the visor.
 static class WizardArt {
  static Brush ColorOf(string value){var b=new SolidColorBrush((Color)ColorConverter.ConvertFromString(value));b.Freeze();return b;}
  static Brush Gradient(string a,string b,string c,double angle){var g=new LinearGradientBrush((Color)ColorConverter.ConvertFromString(a),(Color)ColorConverter.ConvertFromString(c),angle);g.GradientStops.Insert(1,new GradientStop((Color)ColorConverter.ConvertFromString(b),.42));g.Freeze();return g;}
  static Pen PenOf(Brush b,double width){var p=new Pen(b,width){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round,LineJoin=PenLineJoin.Round};p.Freeze();return p;}
  static Geometry Geo(string value){var g=Geometry.Parse(value);g.Freeze();return g;}
  static readonly Brush Cloth=Gradient("#6E5D53","#3D302B","#1C171A",28),Brim=Gradient("#756052","#3E302B","#20191A",90),Band=Gradient("#8B4443","#59282D","#311D25",80),Wood=Gradient("#D1A16A","#815034","#3A221B",0),Gold=Gradient("#FFF3B6","#C99A4C","#805121",90);
  static readonly Brush Dark=ColorOf("#271B1A"),Spark=ColorOf("#FFD78B"),Light=ColorOf("#FFF2CF"),Smoke=ColorOf("#A29DAA"),Custard=ColorOf("#FFC34F");
  static readonly Pen Outline=PenOf(ColorOf("#181419"),1.8),Seam=PenOf(ColorOf("#AA8D70"),1),Fold=PenOf(ColorOf("#9C7E65"),1.4),GoldLine=PenOf(Gold,2),Grain=PenOf(ColorOf("#D9AA72"),1.2),SparkLine=PenOf(Spark,1.6);
  static readonly Geometry Crown=Geo("M 70,64 C 80,52 87,32 98,18 C 107,6 118,2 130,6 C 142,10 152,25 168,28 Q 178,30 185,24 C 181,38 174,43 164,42 C 153,41 147,33 143,31 Q 148,48 185,64 Z");
  static readonly Geometry CrownShadow=Geo("M 130,6 C 143,12 153,26 168,28 Q 178,30 185,24 C 181,38 174,43 164,42 C 155,41 149,35 143,31 C 147,45 166,55 185,64 L 151,64 C 133,50 126,23 130,6 Z");
  static readonly Geometry FoldPath=Geo("M 84,52 Q 105,42 111,25 M 111,56 Q 126,48 130,38 M 147,17 Q 158,33 170,34");
  static readonly Geometry BandPath=Geo("M 76,49 Q 125,63 174,48 L 185,63 Q 128,77 70,63 Z");
  static readonly Geometry HatBrim=Geo("M 50,62 C 78,55 91,57 128,59 C 165,60 193,55 206,62 C 206,76 166,83 128,81 C 86,80 53,74 50,62 Z");
  static readonly Geometry BrimStitch=Geo("M 56,68 Q 128,87 200,68");
  static readonly Geometry Wand=Geo("M -4,9 Q -5,0 -3,-10 L -1.5,-55 Q -.6,-69 0,-76 Q 1.6,-70 2.2,-56 L 4,-10 Q 5,1 4,9 Q 0,13 -4,9 Z");
  static readonly Geometry WandGrain=Geo("M -1,7 Q 3,-10 0,-28 L 1,-48 M -2,-9 Q 0,-17 -1,-27");
  static readonly Geometry Broom=Geo("M 24,211 Q 38,207 65,217 L 83,217 L 83,226 L 64,226 Q 40,236 17,231 L 27,225 L 16,224 Z");
  static readonly Pen BroomStick=PenOf(Wood,6),BroomGrain=PenOf(ColorOf("#91603B"),1.2);
  static void Star(DrawingContext d,double x,double y,double r){
   d.DrawLine(SparkLine,new Point(x-r,y),new Point(x+r,y));d.DrawLine(SparkLine,new Point(x,y-r),new Point(x,y+r));
   d.DrawEllipse(Light,null,new Point(x,y),r*.35,r*.35);
  }
  public static void Hat(DrawingContext d,WizardHatFit fit,double offset,bool festive){
   // Art is centered at y=65; adapt contact point, width and crown height to the shell.
   d.PushTransform(new TranslateTransform(0,fit.BrimY-65+offset));
   d.PushTransform(new ScaleTransform(fit.BrimHalfWidth/78,Math.Min(1.08,(fit.BrimY-5)/60),128,65));
   d.DrawGeometry(Brim,Outline,HatBrim);
   d.DrawGeometry(Cloth,Outline,Crown);d.DrawGeometry(Dark,null,CrownShadow);
   d.DrawGeometry(null,Fold,FoldPath);d.DrawGeometry(Band,Outline,BandPath);
   d.DrawGeometry(null,Seam,BrimStitch);
   d.DrawRoundedRectangle(Gold,Outline,new Rect(118,53,20,16),2.5,2.5);
   d.DrawRoundedRectangle(Band,null,new Rect(123,57,10,8),1.5,1.5);
   d.DrawLine(GoldLine,new Point(128,58),new Point(135,60));
   if(festive){d.DrawEllipse(Gold,null,new Point(102,37),2,2);d.DrawEllipse(Gold,null,new Point(110,30),1.5,1.5);d.DrawEllipse(Gold,null,new Point(99,45),1.3,1.3);}
   d.Pop();d.Pop();
  }
  public static void WandAndEffects(DrawingContext d,WizardPose pose,double offset,bool particles,bool festive){
   double angle=WizardRules.WandAngle(pose),lift=WizardRules.WandLift(pose),p=pose.Progress;
   double x=240,y=179+offset+lift;
   d.PushTransform(new TranslateTransform(x,y));d.PushTransform(new RotateTransform(angle));
   d.DrawGeometry(Wood,Outline,Wand);
   d.DrawGeometry(null,Grain,WandGrain);
   d.DrawRoundedRectangle(Gold,Outline,new Rect(-4.8,-12,9.6,5),1.5,1.5);
   d.DrawRoundedRectangle(Gold,Outline,new Rect(-4.8,4,9.6,4),1.5,1.5);
   d.DrawEllipse(Gold,null,new Point(0,-76),1.8,2);
   if(particles&&WizardRules.IsWave(pose.Effect)){double strength=Math.Sin(Math.PI*p);d.PushOpacity(strength);d.DrawEllipse(Spark,null,new Point(0,-76),4,4);Star(d,0,-76,6);d.Pop();}
   d.Pop();d.Pop();
   if(!particles||pose.Effect==WizardEffect.None)return;
   // Every particle is bounded; no screen/window expansion, hit targets, or new timers.
   double radians=angle*Math.PI/180,tipX=x+76*Math.Sin(radians),tipY=y-76*Math.Cos(radians);
   if(WizardRules.IsWave(pose.Effect)){
    double strength=Math.Sin(Math.PI*p);d.PushOpacity(strength);
    for(int i=0;i<(festive?7:4);i++){double t=p*5+i*.83;double px=Math.Max(196,Math.Min(248,tipX+Math.Sin(t)*12));double py=Math.Max(12,tipY-9-i*4+Math.Cos(t)*7);Star(d,px,py,2+(i%2));}
    if(pose.Effect==WizardEffect.Summon&&p>.35){double alpha=Math.Sin(Math.PI*(p-.35)/.65);d.PushOpacity(Math.Max(0,alpha));d.DrawEllipse(Wood,Outline,new Point(224,66),13,7);d.DrawEllipse(Custard,GoldLine,new Point(224,63),11,5);d.DrawEllipse(Light,null,new Point(221,61),3,1);d.Pop();}
    if(pose.Effect==WizardEffect.Miscast&&p>.42){d.PushOpacity(.55);for(int i=0;i<4;i++)d.DrawEllipse(Smoke,null,new Point(222+Math.Sin(i*2)*12,67-i*8),5+i,4+i);d.Pop();}
    d.Pop();
   }else if(pose.Effect==WizardEffect.Feeding){
    // Tiny golden motes around the mouth while the existing chew/swallow owns it.
    // Keep the eyes and mouth completely visible.
    d.PushOpacity(.55);for(int i=0;i<3;i++){double q=(p+i/3.0)%1;Star(d,188-q*29,171+Math.Sin(q*Math.PI)*9,2);}d.Pop();
   }else if(pose.Effect==WizardEffect.Charging){
    d.PushOpacity(.45);for(int i=0;i<(festive?5:3);i++){double q=(p+i/5.0)%1;Star(d,i%2==0?20+i*4:231-i*3,192-110*q,2);}d.Pop();
   }else if(pose.Effect==WizardEffect.Wander){
    // A brief broom appearance is decorative only; the real wandering trajectory is untouched.
    double opacity=Math.Pow(Math.Max(0,Math.Sin(Math.PI*p)),3);d.PushOpacity(opacity);
    d.DrawLine(BroomStick,new Point(53,223),new Point(234,211));d.DrawGeometry(Wood,Outline,Broom);
    d.DrawLine(BroomGrain,new Point(25,218),new Point(78,222));d.DrawLine(BroomGrain,new Point(23,229),new Point(77,225));d.DrawLine(GoldLine,new Point(78,217),new Point(78,228));d.Pop();
   }
  }
 }
}
