using System;

namespace Nova {
// Logical desktop coordinates, independent of WPF and wall-clock time.
public static class WanderRules {
 public static readonly string[] Areas={"Screen edges","Bottom edge","Entire screen"};
 public const string TestFrequency="Test (10 seconds)";
 public static readonly string[] Frequencies={"Rarely","Occasionally","Frequently",TestFrequency};
 public static void Normalize(State s){s.WanderIdleMinutes=Math.Max(1,Math.Min(30,s.WanderIdleMinutes));s.WanderSpeed=Math.Max(15,Math.Min(100,s.WanderSpeed));if(Array.IndexOf(Areas,s.WanderArea)<0)s.WanderArea=Areas[0];if(Array.IndexOf(Frequencies,s.WanderFrequency)<0)s.WanderFrequency=Frequencies[1];}
 public static int DelaySeconds(string frequency,Random rng){return frequency==TestFrequency?10:frequency=="Rarely"?rng.Next(900,1801):frequency=="Frequently"?rng.Next(60,301):rng.Next(300,901);}
 public static uint IdleThresholdMilliseconds(string frequency,int minutes){return frequency==TestFrequency?5000u:(uint)(Math.Max(1,Math.Min(30,minutes))*60000);}
 public static int RetrySeconds(string frequency){return frequency==TestFrequency?3:30;}
 public static uint IdleMilliseconds(uint now,uint last){return unchecked(now-last);}
 public static double RushSpeed(double speed){return Math.Max(240,Math.Min(500,speed*5));}
 public struct Point {public double X,Y;public Point(double x,double y){X=x;Y=y;}public double Distance(Point p){double x=X-p.X,y=Y-p.Y;return Math.Sqrt(x*x+y*y);}}
 public struct Box {public double L,T,R,B;public Box(double l,double t,double r,double b){L=l;T=t;R=r;B=b;}public bool Valid{get{return R>L&&B>T;}}}
 // Segment intersection with the foreground window expanded by the robot footprint.
 static bool Clip(double a,double d,double lo,double hi,ref double enter,ref double exit){if(Math.Abs(d)<1e-9)return a>=lo&&a<=hi;double p=(lo-a)/d,q=(hi-a)/d;if(p>q){double z=p;p=q;q=z;}enter=Math.Max(enter,p);exit=Math.Min(exit,q);return enter<=exit;}
 public static bool SafeSegment(Point from,Point to,Box obstacle,double hw,double hh){if(!obstacle.Valid)return true;double enter=0,exit=1;return !(Clip(from.X,to.X-from.X,obstacle.L-hw,obstacle.R,ref enter,ref exit)&&Clip(from.Y,to.Y-from.Y,obstacle.T-hh,obstacle.B,ref enter,ref exit));}
 public static Point[] Route(Point home,Box area,double hw,double hh,string mode,Box obstacle,Random rng){
  double l=area.L,t=area.T,r=area.R-hw,b=area.B-hh;if(r<l||b<t)return null;
  for(int attempt=0;attempt<24;attempt++){
   Point via=home,dest;
   if(mode=="Entire screen")dest=new Point(l+(r-l)*rng.NextDouble(),t+(b-t)*rng.NextDouble());
   else if(mode=="Bottom edge"){via=new Point(home.X,b);dest=new Point(l+(r-l)*rng.NextDouble(),b);}
   else {double[] distances={Math.Abs(home.X-l),Math.Abs(home.Y-t),Math.Abs(home.X-r),Math.Abs(home.Y-b)};int edge=Array.IndexOf(distances,Math.Min(Math.Min(distances[0],distances[1]),Math.Min(distances[2],distances[3])));if(edge==0||edge==2){double x=edge==0?l:r;via=new Point(x,home.Y);dest=new Point(x,t+(b-t)*rng.NextDouble());}else{double y=edge==1?t:b;via=new Point(home.X,y);dest=new Point(l+(r-l)*rng.NextDouble(),y);}}
   // Keep excursions short; travel to the selected edge may require an extra approach leg.
   double first=home.Distance(via),second=via.Distance(dest),budget=Math.Max(400-first,100);if(first==0)budget=400;if(second>budget&&second>0){double f=budget/second;dest=new Point(via.X+(dest.X-via.X)*f,via.Y+(dest.Y-via.Y)*f);}
   if(home.Distance(dest)<Math.Min(55,Math.Max(r-l,b-t)/2))continue;if(home.Distance(dest)<1)continue;
   if(!SafeSegment(home,via,obstacle,hw,hh)||!SafeSegment(via,dest,obstacle,hw,hh))continue;
   return via.Distance(home)<.01?new[]{home,dest}:new[]{home,via,dest};
  }return null;
 }
}
public sealed class WanderSchedule {
 public double Due {get;private set;}
 public bool Ready(double now){return now>=Due;}
 public void Reset(){Due=0;}
 public void Complete(double now,string frequency,Random rng){Due=now+WanderRules.DelaySeconds(frequency,rng);}
 public void Retry(double now,string frequency){Due=now+WanderRules.RetrySeconds(frequency);}
}
public sealed class WanderMotion {
 public enum Phase { Home, Outbound, Exploring, Returning, Rushing }
 public Phase Mode {get;private set;}
 public WanderRules.Point Position {get;private set;}
 public WanderRules.Point Home {get;private set;}
 WanderRules.Point[] route;int index;double dwell;bool returnNormally; public double RushAge {get;private set;}
 public bool Active {get{return Mode!=Phase.Home;}}
 public void Start(WanderRules.Point[] path,bool returnHome){if(path==null||path.Length<2)return;route=path;Home=Position=path[0];index=1;dwell=3;returnNormally=returnHome;Mode=Phase.Outbound;}
 public void Reset(){Mode=Phase.Home;route=null;}
 public bool Rush(){if(!Active||Mode==Phase.Rushing)return false;Mode=Phase.Rushing;RushAge=0;return true;}
 public bool Tick(double elapsed,double speed){if(!Active)return false;double dt=Math.Max(0,Math.Min(.25,elapsed));if(Mode==Phase.Exploring){if(!returnNormally)return false;dwell-=dt;if(dwell<=0){Mode=Phase.Returning;index=route.Length-2;}return false;}
  // A real input interruption takes the direct, shortest path home.
  bool rush=Mode==Phase.Rushing;var target=rush?Home:route[index];double dist=Position.Distance(target);if(rush)RushAge+=dt;double step=(rush?InteractionRules.RushVelocity(WanderRules.RushSpeed(speed),RushAge,dist):speed)*dt;
  if(dist<=step||dist<.001){Position=target;if(rush){Reset();return true;}if(Mode==Phase.Outbound){if(++index>=route.Length)Mode=Phase.Exploring;}else if(--index<0)Reset();return true;}
  if(step>0){Position=new WanderRules.Point(Position.X+(target.X-Position.X)*step/dist,Position.Y+(target.Y-Position.Y)*step/dist);return true;}return false;
 }
}
}
