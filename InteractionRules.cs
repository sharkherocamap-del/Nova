using System;
namespace Nova {
// All input timing uses a monotonic clock; coordinates are physical screen pixels.
public enum TapAction { None, Single, Double, Repeated }
public sealed class TapSequence {
 double last; double x,y; int count; double interval;
 public bool Pending {get{return count==1;}}
 public void Reset(){count=0;}
 public TapAction Poll(double now){if(Pending&&now-last>=interval){Reset();return TapAction.Single;}if(count>1&&now-last>=interval)Reset();return TapAction.None;}
 public TapAction Tap(double now,double px,double py,double seconds,double width,double height){
  bool nearby=count>0&&now>=last&&now-last<interval&&Math.Abs(px-x)<=width/2&&Math.Abs(py-y)<=height/2;
  if(!nearby){var result=Pending?TapAction.Single:TapAction.None;count=1;last=now;x=px;y=py;interval=Math.Max(.05,seconds);return result;}
  last=now;x=px;y=py;count=Math.Min(3,count+1);return count==2?TapAction.Double:TapAction.Repeated;
 }
}
public sealed class HoverPet {
 double since=-1;bool fired;
 public void Enter(double now){since=now;fired=false;}
 public void Reset(){since=-1;fired=false;}
 public bool Tick(double now,bool eligible){if(!eligible){Reset();return false;}if(since<0)Enter(now);if(fired||now-since<2)return false;fired=true;return true;}
}
public struct RushPose {
 public string Mood; public double Lean,Scale,OffsetY,Trail,DX,DY,Surprise;
 public static RushPose Neutral {get{return new RushPose{Scale=1};}}
}
public static class InteractionRules {
 public static double Clamp(double x,double l,double h){return Math.Max(l,Math.Min(h,x));}
 public static double RushVelocity(double max,double age,double distance){
  // A nonzero floor prevents stalling on short trips or at the final pixel.
  double acceleration=Clamp(.45+age/.32,.45,1), braking=Clamp(distance/90,.28,1);
  return max*Math.Min(acceleration,braking);
 }
 public static RushPose DuringRush(double age,double distance,double dx,double dy){
  double brake=Clamp(1-distance/95,0,1), direction=Clamp(dx,-1,1);
  double start=Clamp(1-age/.20,0,1);
  return new RushPose{Mood=age<.20?"Startled":"Rush",Lean=direction*(20*(1-brake)-17*brake)*(1-start),Scale=.80+.07*start,OffsetY=-2*Math.Sin(age*18),Trail=(1-start)*(1-.60*brake),DX=dx,DY=dy,Surprise=start};
 }
 public static RushPose AfterRush(double age){if(age<0||age>=1.15)return RushPose.Neutral;double decay=1-age/1.15;return new RushPose{Mood="Relieved",Scale=1-.15*decay,Lean=0,OffsetY=-5*Math.Abs(Math.Sin(age*13))*decay};}
}
}
