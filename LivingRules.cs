using System;
namespace Nova {
// Pure pose and renderer policy; shared with the console regression tests.
public static class LivingRules {
 public static readonly string[] Modes={"Auto","Real-time 3D","Cached 3D"};
 public static string Normalize(string mode){return Array.IndexOf(Modes,mode)>=0?mode:"Auto";}
 public static bool Use3D(string mode,int tier){return mode=="Real-time 3D"||(Normalize(mode)=="Auto"&&tier>=1);}
 public static int Interval(bool animate,string personality,bool live){return !animate||personality=="Minimal"?500:live?(personality=="Playful"?50:83):(personality=="Playful"?125:250);}
 public static int AdaptiveInterval(bool animate,string personality,bool live,bool suppressed,bool idle){int normal=Interval(animate,personality,live);if(suppressed)return 500;if(idle&&live&&animate&&personality!="Minimal")return personality=="Playful"?125:250;return normal;}
 public static double Clamp(double n,double lo,double hi){return double.IsNaN(n)||double.IsInfinity(n)?0:Math.Max(lo,Math.Min(hi,n));}
 public static double Approach(double current,double target,double dt){return current+(target-current)*(1-Math.Exp(-8*Clamp(dt,0,.5)));}
 public static double Influence(double x,double y){return Math.Max(0,1-Math.Sqrt(x*x+y*y)/3.0);}
 public static void Target(string mood,bool tracking,double x,double y,out double yaw,out double pitch,out double eyeX,out double eyeY){
  yaw=pitch=eyeX=eyeY=0;
  if(mood=="Sleepy"||mood=="Yawn"){pitch=-5;return;}
  if(mood=="LookLeft"||mood=="LookRight"){yaw=mood=="LookLeft"?-15:15;eyeX=yaw*.45;return;}
  if(mood=="Celebrate"){pitch=5;return;}
  if(!tracking||mood=="Reminder"||mood=="Overdue")return;
  double w=Influence(x,y);yaw=Clamp(x,-1,1)*22*w;pitch=Clamp(y,-1,1)*13*w;eyeX=Clamp(x,-1,1)*9*w;eyeY=Clamp(y,-1,1)*5*w;
 }
}
}
