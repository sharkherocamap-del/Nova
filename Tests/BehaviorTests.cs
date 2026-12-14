using System;
using Nova;
static class BehaviorTests {
 public static int Run(){int count=0;Action<bool,string> check=(ok,label)=>{if(!ok)throw new Exception("FAIL: "+label);count++;Console.WriteLine("PASS: "+label);};
  // Exhaust the complete boolean input space; exclusive owner and priority.
  bool priority=true,exclusive=true;
  for(int i=0;i<1024;i++){
   bool available=(i&1)!=0,reminder=(i&2)!=0,launch=(i&4)!=0,choice=(i&8)!=0,feed=(i&16)!=0,feedback=(i&32)!=0,direct=(i&64)!=0,ret=(i&128)!=0,charge=(i&256)!=0,wander=(i&512)!=0;
   var phase=BehaviorRules.Resolve(available,reminder,launch,choice,feed,feedback,direct,ret,charge,wander);
   CompanionPhase expected=!available?CompanionPhase.Hidden:reminder?CompanionPhase.Reminder:launch?CompanionPhase.Launching:choice?CompanionPhase.Choice:feed?CompanionPhase.Feeding:feedback?CompanionPhase.Feedback:direct?CompanionPhase.DirectInteraction:ret?CompanionPhase.ReturningHome:charge?CompanionPhase.Charging:wander?CompanionPhase.Wandering:CompanionPhase.Idle;
   priority &= phase==expected;
   exclusive &= (BehaviorRules.MayWander(phase)?1:0)+(BehaviorRules.MayReturn(phase)?1:0)+(BehaviorRules.MayCharge(phase)?1:0)<=1;
  }
  check(priority,"1024 behavior priority combinations");check(exclusive,"exclusive movement/charge ownership");
  check(BehaviorRules.Resolve(true,false,false,false,true,false,false,true,true,true)==CompanionPhase.Feeding,"drop interrupts charge, return and wander");
  check(BehaviorRules.Resolve(true,false,false,true,false,false,false,true,true,true)==CompanionPhase.Choice,"choice freezes other systems");
  check(BehaviorRules.Resolve(true,false,false,false,false,true,false,true,true,true)==CompanionPhase.Feedback,"feedback before return");
  check(BehaviorRules.Resolve(true,true,false,true,true,false,false,true,true,true)==CompanionPhase.Reminder,"reminder preempts unfinished feed");
  check(BehaviorRules.Resolve(false,true,true,true,true,true,true,true,true,true)==CompanionPhase.Hidden,"hidden preempts everything");
  check(BehaviorRules.Resolve(true,false,false,false,false,false,false,true,true,true)==CompanionPhase.ReturningHome,"return after interaction");
  check(BehaviorRules.Resolve(true,false,false,false,false,false,false,false,true,false)==CompanionPhase.Charging,"resume charging at home");
  var notices=new ChargingNoticeSchedule();
  check(!notices.Tick(0,true)&&!notices.Tick(9.99,true)&&notices.Tick(10,true),"charging message after initial delay");
  check(notices.Tick(13.99,true)&&!notices.Tick(14,true),"charging message expires in four seconds");
  check(!notices.Tick(129.99,true)&&notices.Tick(130,true),"charging message repeats at two minute interval");
  check(!notices.Tick(131,false)&&!notices.Tick(132,true)&&!notices.Tick(142,true),"feeding/reminder interrupts charging message without rapid replay");
  check(notices.Tick(250,true),"charging message resumes at next eligible interval");
  var random=new Random(3202);bool geometry=true;
  for(int i=0;i<5000;i++){
   double l=random.Next(-3000,3000),t=random.Next(-1500,1500),w=random.Next(640,4000),h=random.Next(480,2200),r=random.Next(80,240),size=random.Next(70,151);bool visible=i%5!=0;string style=HousingRules.Styles[i%HousingRules.Styles.Length];var g=new HomeLayout(l,t,w,h,r,r,visible,size,style);
   double fx=i%3==0?0:i%3==1?1:random.NextDouble(),fy=i%4==0?0:i%4==1?1:random.NextDouble();double x=g.X(fx),y=g.Y(fy);
   geometry &= Math.Abs(x+r/2-g.DockX(x)-g.DockWidth/2)<1e-7&&x>=l-1e-7&&x+r<=l+w+1e-7&&y>=t-1e-7&&y+r<=t+h+1e-7&&Math.Abs(g.FractionX(x)-fx)<1e-7&&Math.Abs(g.FractionY(y)-fy)<1e-7;
   if(visible)geometry &= Math.Abs(g.DockY(y)+g.DockHeight*HousingRules.LandingFraction(style)-(y+r*.84+Math.Max(3,r*.025)))<1e-7&&g.DockX(x)>=l-1e-7&&g.DockX(x)+g.DockWidth<=l+w+1e-7&&g.DockY(y)>=t-1e-7&&g.DockY(y)+g.DockHeight<=t+h+1e-7;
   geometry &= Math.Abs(g.ClampX(x)-x)<1e-7&&Math.Abs(g.ClampY(y)-y)<1e-7;
  }
  check(geometry,"5000 home geometry cases across four styles: center, landing, screen edges and persisted fractions");var standard=new HomeLayout(0,0,1920,1080,128,128,true,100,"Standard");var capsule=new HomeLayout(0,0,1920,1080,128,128,true,100,"Capsule");check(capsule.DockHeight>standard.DockHeight*2&&capsule.TopInset>0,"tall chamber extends upward inside combined footprint");return count;
 }
}
