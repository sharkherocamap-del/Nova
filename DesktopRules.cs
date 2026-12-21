using System;

namespace Nova {
// Pure geometry and state rules, also compiled by the console test project.
public static class DesktopRules {
 public static double Clamp(double value,double low,double high){return Math.Max(low,Math.Min(Math.Max(low,high),value));}
 public static double Unit(double value,double fallback=1){return double.IsNaN(value)||double.IsInfinity(value)?fallback:Clamp(value,0,1);}
 public static double Position(double origin,double extent,double size,double fraction){return origin+Math.Max(0,extent-size)*Unit(fraction);}
 public static double Fraction(double value,double origin,double extent,double size){double travel=extent-size;return travel<=0?0:Unit((value-origin)/travel);}
 public static double Snap(double value,double origin,double extent,double size,double threshold){double end=origin+Math.Max(0,extent-size);value=Clamp(value,origin,end);double a=value-origin,b=end-value;if(Math.Min(a,b)>threshold)return value;return a<=b?origin:end;}
 public static bool Covers(int left,int top,int right,int bottom,int sl,int st,int sr,int sb,int tolerance=2){return right>left&&bottom>top&&sr>sl&&sb>st&&left<=sl+tolerance&&top<=st+tolerance&&right>=sr-tolerance&&bottom>=sb-tolerance;}
 public static bool Defer(bool enabled,bool fullscreen){return enabled&&fullscreen;}
 public struct PanelBox {public double X,Y,W,H;public string Side;public PanelBox(double x,double y,double w,double h,string side){X=x;Y=y;W=w;H=h;Side=side;}}
 // Coordinates are logical pixels; panel never overlaps the head. Scroll when space is limited.
 public static PanelBox Panel(double l,double t,double w,double h,double x,double y,double hw,double hh,double desiredW,double desiredH,string preferred){
  const double gap=8;double r=l+w,b=t+h;
  var boxes=new[]{new PanelBox(0,0,Math.Min(w,desiredW),Math.Min(desiredH,Math.Max(0,y-t-gap)),"Above"),new PanelBox(0,0,Math.Min(w,desiredW),Math.Min(desiredH,Math.Max(0,b-y-hh-gap)),"Below"),new PanelBox(0,0,Math.Min(desiredW,Math.Max(0,x-l-gap)),Math.Min(h,desiredH),"Left"),new PanelBox(0,0,Math.Min(desiredW,Math.Max(0,r-x-hw-gap)),Math.Min(h,desiredH),"Right")};
  PanelBox best=new PanelBox();double score=-1;foreach(var a in boxes){if(a.W<Math.Min(130,desiredW)||a.H<Math.Min(55,desiredH))continue;double q=a.W*a.H; if(a.Side==preferred&&a.W>=desiredW&&a.H>=desiredH)q+=desiredW*desiredH*2;if(q>score){best=a;score=q;}}
  if(score<0)return best;best.X=best.Side=="Left"?x-gap-best.W:best.Side=="Right"?x+hw+gap:Clamp(x+hw/2-best.W/2,l,r-best.W);best.Y=best.Side=="Above"?y-gap-best.H:best.Side=="Below"?y+hh+gap:Clamp(y+hh/2-best.H/2,t,b-best.H);return best;
 }
 public static double Opacity(State s,bool active,double idleSeconds){if(active)return 1;double baseline=s.RobotOpacity/100.0;return s.IdleDimming&&idleSeconds>=s.IdleDimSeconds?Math.Min(baseline,s.IdleOpacity/100.0):baseline;}
 public static bool MiniAllowed(bool allowed,bool enabled,bool visible,bool fullscreen,bool reminder){return allowed&&enabled&&visible&&!fullscreen&&!reminder;}
 public static bool MiniDismissed(State s,DateTime utcNow){return s.MiniDismissedUntilUtc.HasValue&&utcNow<s.MiniDismissedUntilUtc.Value;}
 public static void DismissMini(State s,DateTime utcNow){s.MiniDismissedUntilUtc=utcNow.AddMinutes(Math.Max(1,Math.Min(1440,s.MiniDismissMinutes)));}
 public static void Normalize(State s){s.MiniDismissMinutes=s.MiniDismissMinutes<=0?30:Math.Min(1440,s.MiniDismissMinutes);s.MonitorId=s.MonitorId??"";s.MonitorX=Unit(s.MonitorX);s.MonitorY=Unit(s.MonitorY);s.SnapDistance=Math.Max(0,Math.Min(64,s.SnapDistance));s.RobotOpacity=Math.Max(30,Math.Min(100,s.RobotOpacity));s.IdleOpacity=Math.Max(20,Math.Min(100,s.IdleOpacity));s.IdleDimSeconds=Math.Max(5,Math.Min(600,s.IdleDimSeconds));s.MiniLimit=Math.Max(4,Math.Min(12,s.MiniLimit));if(s.PanelSide!="Above"&&s.PanelSide!="Below"&&s.PanelSide!="Left"&&s.PanelSide!="Right")s.PanelSide="Auto";}
}
}
