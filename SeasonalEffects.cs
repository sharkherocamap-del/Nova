using System;
using System.Windows;
using System.Windows.Media;
namespace Nova {
// Cached headwear and shared short-lived particle layer. Noninteractive; stays inside Face.
sealed class SeasonalEffects:FrameworkElement {
 static Brush B(byte r,byte g,byte b){var bsh=new SolidColorBrush(Color.FromRgb(r,g,b));bsh.Freeze();return bsh;}
 static readonly Brush Red=B(210,43,62),DarkRed=B(149,27,42),White=B(242,248,255),Gold=B(255,206,95),Purple=B(73,42,108),Violet=B(155,91,221),Orange=B(248,143,48),Green=B(81,161,99),Pink=B(255,120,202),Cyan=B(65,218,249),Dark=B(48,32,51);
 static readonly Geometry PumpkinFace=G("M 209,191 L 214,185 L 218,191 Z M 222,191 L 227,185 L 231,191 Z M 210,198 Q 220,209 230,198 Z"),Santa=G("M 71,70 C 75,42 91,20 120,14 C 150,7 184,14 199,38 C 208,51 211,67 214,83 L 199,87 C 190,63 178,48 166,48 Q 157,56 176,70 Z"),Witch=G("M 82,69 L 121,8 L 147,31 L 159,20 L 178,69 Z"),Party=G("M 85,71 L 128,9 L 171,71 Z"),PartyStripe=G("M 108,39 L 145,34 L 151,43 L 101,51 Z M 93,59 L 161,54 L 168,65 L 87,69 Z"),Bat=G("M -9,-3 L -4,-1 L 0,-6 L 4,-1 L 9,-3 L 6,4 L 3,2 L 0,6 L -3,2 L -6,4 Z");
 static Geometry G(string s){var g=Geometry.Parse(s);g.Freeze();return g;}
 static readonly Geometry SantaFold=G("M 162,48 C 182,46 195,64 200,84 L 207,84 Q 199,54 182,43 Z");
 static Brush Fabric(Color a,Color b,double angle){var brush=new LinearGradientBrush(a,b,angle);brush.Freeze();return brush;}
 static readonly Brush Velvet=Fabric(Color.FromRgb(244,81,91),Color.FromRgb(147,24,42),55),Fur=Fabric(Colors.White,Color.FromRgb(200,218,232),90);
 static Pen P(Brush b,double w){var p=new Pen(b,w){StartLineCap=PenLineCap.Round,EndLineCap=PenLineCap.Round};p.Freeze();return p;}
 static readonly Pen GoldPen=P(Gold,3),SnowPen=P(White,2),StringPen=P(White,1.5),GreenPen=P(Green,4),RedPen=P(Red,12),DarkPen=P(Dark,3);
 string season="Classic",hatShape="Round";bool live,festive,sparkles;int particleFrame=-1;double offset;WizardPose wizard;bool wizardParticles;
 public void Set(Face f,bool native){string key=f.Season??"Classic";bool extra=f.SeasonIntensity=="Festive",fx=key!="Classic"&&SeasonalRules.ParticlesActive(f.SeasonParticles,f.Motion,f.Mood);string shape=(key=="Christmas"||key=="Wizard")&&f.CustomAppearance!=null&&f.CustomAppearance.Enabled?f.CustomAppearance.Shape:"Round";int frame=fx?(int)(f.MotionTime*8)%240:-1;double bob=!native&&key!="Classic"&&f.Motion?Math.Sin(f.MotionTime*2.24)*2.7:0;
  var nextWizard=key=="Wizard"?f.WizardPose:new WizardPose(WizardEffect.None,0);
  bool showMagic=key=="Wizard"&&f.SeasonParticles;
  if(key=="Wizard"){bob=native?-(f.Motion?Math.Sin(f.MotionTime*1.12)*2.7:0)+f.DockPose*3.5:bob+f.DockPose*5;fx=false;frame=-1;}
  bool wizardChanged=nextWizard.Effect!=wizard.Effect||Math.Abs(nextWizard.Progress-wizard.Progress)>.004||showMagic!=wizardParticles;
  wizard=nextWizard;wizardParticles=showMagic;
  if(!wizardChanged&&season==key&&hatShape==shape&&live==native&&festive==extra&&sparkles==fx&&particleFrame==frame&&Math.Abs(offset-bob)<.5)return;season=key;hatShape=shape;live=native;festive=extra;sparkles=fx;particleFrame=frame;offset=bob;InvalidateVisual();}
 protected override void OnRender(DrawingContext d){base.OnRender(d);if(season=="Classic"||ActualWidth<=0||ActualHeight<=0)return;d.PushClip(new RectangleGeometry(new Rect(0,0,ActualWidth,ActualHeight)));d.PushTransform(new ScaleTransform(ActualWidth/256,ActualHeight/256));
  if(season=="Wizard"){
   if(!live)WizardArt.Hat(d,WizardRules.Fit(hatShape),offset,festive);
   WizardArt.WandAndEffects(d,wizard,offset,wizardParticles,festive);d.Pop();d.Pop();return;
  }
  if(!live){d.PushTransform(new TranslateTransform(0,offset));switch(season){
   case "Christmas":double hatOffset=hatShape=="Oval"?-9:hatShape=="Capsule"?24:hatShape=="Rounded square"?2:0;double hatScale=hatShape=="Oval"?.84:hatShape=="Capsule"?1.06:1;d.PushTransform(new TranslateTransform(0,hatOffset));d.PushTransform(new ScaleTransform(hatScale,1,128,70));d.DrawGeometry(Velvet,null,Santa);d.DrawGeometry(DarkRed,null,SantaFold);d.DrawRoundedRectangle(Fur,null,new Rect(65,61,121,18),9,9);d.DrawEllipse(Fur,null,new Point(207,86),11,11);d.Pop();d.Pop();if(festive){d.DrawLine(RedPen,new Point(81,193),new Point(172,193));d.DrawRoundedRectangle(Red,null,new Rect(155,190,20,29),4,4);}break;
   case "Tet":d.DrawEllipse(DarkRed,null,new Point(128,49),55,30);d.DrawEllipse(Red,null,new Point(128,41),49,24);d.DrawEllipse(null,GoldPen,new Point(128,47),49,23);d.DrawRoundedRectangle(DarkRed,GoldPen,new Rect(68,55,120,16),6,6);d.DrawEllipse(Gold,null,new Point(128,59),7,7);if(festive){d.PushTransform(new RotateTransform(12,218,185));d.DrawRoundedRectangle(Red,GoldPen,new Rect(204,161,28,43),3,3);d.DrawEllipse(Gold,null,new Point(218,181),6,6);d.Pop();}break;
   case "Halloween":d.DrawGeometry(Purple,null,Witch);d.DrawEllipse(Purple,null,new Point(128,69),74,10);d.DrawRoundedRectangle(Violet,null,new Rect(86,53,85,11),3,3);d.DrawRoundedRectangle(Gold,null,new Rect(120,51,19,15),2,2);d.DrawRoundedRectangle(Purple,null,new Rect(124,55,11,7),1,1);if(festive){d.DrawEllipse(Orange,null,new Point(220,194),21,17);d.DrawEllipse(null,DarkPen,new Point(220,194),10,17);d.DrawLine(GreenPen,new Point(220,177),new Point(222,172));d.DrawGeometry(Dark,null,PumpkinFace);}break;
   case "Birthday":d.DrawGeometry(Violet,null,Party);d.DrawGeometry(Gold,null,PartyStripe);d.DrawEllipse(Pink,null,new Point(128,12),9,9);if(festive){d.DrawEllipse(Pink,null,new Point(226,95),13,20);d.DrawLine(StringPen,new Point(226,115),new Point(218,145));d.DrawEllipse(Cyan,null,new Point(30,85),12,18);d.DrawLine(StringPen,new Point(30,103),new Point(38,134));}break;
  }d.Pop();}
  if(sparkles){int count=festive?6:3;for(int i=0;i<count;i++){double x=i%2==0?10+(i*13)%30:218+(i*11)%26;double y=8+(particleFrame*3+i*43)%225;d.PushTransform(new TranslateTransform(x,y));if(season=="Christmas"){d.DrawLine(SnowPen,new Point(-4,0),new Point(4,0));d.DrawLine(SnowPen,new Point(0,-4),new Point(0,4));}else if(season=="Halloween")d.DrawGeometry(Violet,null,Bat);else{d.PushTransform(new RotateTransform(particleFrame*7+i*31));d.DrawRoundedRectangle(i%2==0?Gold:season=="Tet"?Red:Pink,null,new Rect(-3,-5,6,10),1,1);d.Pop();}d.Pop();}}
  d.Pop();d.Pop();
 }
}
}

