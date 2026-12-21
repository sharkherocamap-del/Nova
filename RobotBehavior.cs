using System;
namespace Nova {
 partial class Robot {
  bool BehaviorAvailable {get{return !documentClosed&&IsVisible&&!fadingOut&&!c.SessionSuspended&&!FullscreenHidden&&!c.S.Hidden&&c.S.CompanionModule;}}
  bool DockMenuOpen {get{return dock!=null&&dock.ContextMenu!=null&&dock.ContextMenu.IsOpen;}}
  bool DirectBehavior {get{return dragging||dockDragging||DockMenuOpen||MenuOpen||panelHover||touchMood!=""||taps.Pending||Celebrating;}}
  CompanionPhase CurrentBehavior {get{return BehaviorRules.Resolve(BehaviorAvailable,HasReminder,documentLaunching,FeedingPending,documentDragSession||documentHover||documentEat.Active,documentResultMood!=""||Head.DocumentMouth>.01,DirectBehavior, housing.Enabled&&returnRequested,CanCharge,wander.Active);}}
  void PrepareFeeding(){
   // Stop the wander at its current position, rather than teleporting the drop target away.
   bool wasAway=wander.Active||!AtHousing;StopWandering(false);
   if(housing.Enabled&&wasAway)returnRequested=true;
   ClearAmbient();HideChargingNotice();if(mini)ClearBubble(false,false);taps.Reset();petHover.Reset();ClearTouch();dockPose=0;Head.DockPose=0;
  }
  public string BehaviorStatus(){var h=HousingHome();var g=HomeGeometry();return "State: "+CurrentBehavior+"\nBattery: "+energy.Percent.ToString("0.0")+"%\nReturn requested: "+returnRequested+"\nRobot center X: "+(ax+hw/2).ToString("0.0")+"\nHome center X: "+(h.X+hw/2).ToString("0.0")+"\nDock center X: "+(g.DockX(h.X)+g.DockWidth/2).ToString("0.0")+"\nRobot anchor: "+ax.ToString("0.0")+", "+ay.ToString("0.0")+"\nHome anchor: "+h.X.ToString("0.0")+", "+h.Y.ToString("0.0")+"\nRenderer: "+Head.RendererStatus+"\nDrag active: "+documentDragSession+"\nFeeds accepted: "+acceptedFeeds+" | Eating completed: "+completedFeeds+" | Cancelled: "+cancelledFeeds+"\nLast feeding event: "+lastFeedEvent;}
 }
}
