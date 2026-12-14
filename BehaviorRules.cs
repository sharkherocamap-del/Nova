using System;
namespace Nova {
 // The animation dispatcher has one owner for movement and one foreground action.
 public enum CompanionPhase { Hidden, Reminder, Launching, Choice, Feeding, Feedback, DirectInteraction, ReturningHome, Charging, Wandering, Idle }
 public static class BehaviorRules {
  public static CompanionPhase Resolve(bool available,bool reminder,bool launching,bool choice,bool feeding,bool feedback,bool direct,bool returning,bool charging,bool wandering){
   if(!available)return CompanionPhase.Hidden;
   if(reminder)return CompanionPhase.Reminder;
   if(launching)return CompanionPhase.Launching;
   if(choice)return CompanionPhase.Choice;
   if(feeding)return CompanionPhase.Feeding;
   if(feedback)return CompanionPhase.Feedback;
   if(direct)return CompanionPhase.DirectInteraction;
   if(returning)return CompanionPhase.ReturningHome;
   if(charging)return CompanionPhase.Charging;
   return wandering?CompanionPhase.Wandering:CompanionPhase.Idle;
  }
  public static bool MayWander(CompanionPhase phase){return phase==CompanionPhase.Idle||phase==CompanionPhase.Wandering;}
  public static bool MayReturn(CompanionPhase phase){return phase==CompanionPhase.ReturningHome;}
  public static bool MayCharge(CompanionPhase phase){return phase==CompanionPhase.Charging;}
  public static bool FeedingOwns(CompanionPhase phase){return phase==CompanionPhase.Feeding||phase==CompanionPhase.Choice||phase==CompanionPhase.Launching||phase==CompanionPhase.Feedback;}
 }
 // Logical-pixel geometry shared by saved home, robot placement and dock window.
 public struct HomeLayout {
  public double Left,Top,Width,Height,RobotWidth,RobotHeight,DockWidth,DockHeight,DockOffsetY,Inset,TopInset,FootWidth,FootHeight;
  public HomeLayout(double left,double top,double width,double height,double rw,double rh,bool visibleDock,double size,string style="Standard"){
   Left=left;Top=top;Width=width;Height=height;RobotWidth=rw;RobotHeight=rh;
   bool tall=style=="Capsule"||style=="Home";
   double scale=size/100.0;
   DockWidth=visibleDock?Math.Min(width,rw*(tall?Math.Max(1.40,1.48*scale):style=="Cyberpunk"?Math.Max(1.25,1.42*scale):1.24*scale)):0;
   DockHeight=visibleDock?Math.Min(height,tall?rh*Math.Max(1.19,1.28*scale):rw*(style=="Cyberpunk"?.63:.38)*scale):0;
   // Each artwork exposes the same normalized landing point used by the live and preview layouts.
   DockOffsetY=visibleDock?rh*.84+Math.Max(3,rh*.025)-DockHeight*HousingRules.LandingFraction(style):rh;
   TopInset=Math.Max(0,-DockOffsetY);
   FootWidth=Math.Max(rw,DockWidth);Inset=(FootWidth-rw)/2;FootHeight=TopInset+Math.Max(rh,DockOffsetY+DockHeight);
  }
  public double X(double fraction){return DesktopRules.Position(Left,Width,FootWidth,fraction)+Inset;}
  public double Y(double fraction){return DesktopRules.Position(Top,Height,FootHeight,fraction)+TopInset;}
  public double ClampX(double x){return DesktopRules.Clamp(x,Left+Inset,Left+Inset+Math.Max(0,Width-FootWidth));}
  public double ClampY(double y){return DesktopRules.Clamp(y,Top+TopInset,Top+TopInset+Math.Max(0,Height-FootHeight));}
  public double FractionX(double x){return DesktopRules.Fraction(x-Inset,Left,Width,FootWidth);}
  public double FractionY(double y){return DesktopRules.Fraction(y-TopInset,Top,Height,FootHeight);}
  public double SnapX(double x,double threshold){return DesktopRules.Snap(x-Inset,Left,Width,FootWidth,threshold)+Inset;}
  public double SnapY(double y,double threshold){return DesktopRules.Snap(y-TopInset,Top,Height,FootHeight,threshold)+TopInset;}
  public double DockX(double robotX){return robotX+(RobotWidth-DockWidth)/2;}
  public double DockY(double robotY){return robotY+DockOffsetY;}
 }
}
