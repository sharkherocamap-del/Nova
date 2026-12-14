using System;
using System.IO;
using System.Windows;
using System.Windows.Interop;
namespace Nova {
 partial class Robot {
  HousingSettings housing=new HousingSettings();CompanionEnergy energy=new CompanionEnergy();HousingWindow dock;
  bool chargeHold,returnRequested,dockClosed,energyDirty;double dockPose,lastDockPaint=-1;double lastEnergyTick=-1,lastEnergySave,leaveUntil,wakeUntil;string housingError,energyError;
  string HousingPath {get{return Path.Combine(Path.GetDirectoryName(c.PathName),"housing-settings.json");}}
  string EnergyPath {get{return Path.Combine(Path.GetDirectoryName(c.PathName),"companion-state.json");}}
  public HousingSettings CurrentHousing {get{return housing.Copy();}}
  public double BatteryPercent {get{return energy.Percent;}}
  public string HousingError {get{return housingError??energyError;}}
  void InitHousing(){housing=CompanionStorage.Load(HousingPath,()=>new HousingSettings(),s=>s.Validate(),out housingError);energy=CompanionStorage.Load(EnergyPath,()=>new CompanionEnergy(),s=>s.Validate(),out energyError);chargeHold=housing.Enabled&&housing.Battery&&energy.Percent<=10;}
  public bool SaveHousing(HousingSettings next,out string error){error=null;if(DocumentInteraction){error="Finish or cancel feeding first.";return false;}try{next.Validate();CompanionStorage.Write(HousingPath,next);}catch(Exception ex) when(CompanionStorage.IsError(ex)){error=ex.Message;return false;}housing=next.Copy();housingError=null;Place();if(!housing.Enabled||!housing.Battery){chargeHold=false;returnRequested=false;dockPose=0;Head.DockPose=0;}RefreshHousing();Animate();return true;}
  public void OpenHousingSettings(){c.OpenHousingSettings();}
  double HousingReserve(){return housing.Enabled&&housing.Visibility!="Hidden"?Math.Max(0,hw*.38*housing.Size/100.0-hh*.08):0;}
  double HomeHeight(){return hh+HousingReserve();}
  Point HousingHome(){var a=Area();return new Point(DesktopRules.Position(a.Left,a.Width,hw,c.S.MonitorX),DesktopRules.Position(a.Top,a.Height,HomeHeight(),c.S.MonitorY));}
  bool AtHousing {get{var h=HousingHome();return !wander.Active&&Math.Abs(ax-h.X)<2&&Math.Abs(ay-h.Y)<2;}}
  bool HousingBusy {get{return DocumentVisual||HasReminder||HasUpdate||Celebrating||c.Work.Active||dragging||hovering||MenuOpen||panelHover||touchMood!="";}}
  bool Charging {get{return housing.Enabled&&housing.Battery&&AtHousing&&energy.Percent<100&&!HousingBusy&&wanderClock.Elapsed.TotalSeconds>=Math.Max(leaveUntil,wakeUntil);}}
  bool HousingSleep {get{return Charging&&!ClickThroughActive;}}
  bool HousingBlocksWander {get{return housing.Enabled&&(returnRequested||(housing.Battery&&chargeHold));}}
  public void ChargeNow(){if(!housing.Enabled||DocumentInteraction)return;leaveUntil=0;wakeUntil=0;chargeHold=housing.Battery&&energy.Percent<100;returnRequested=true;StopWandering(false);Animate();}
  public void LeaveDock(){if(!housing.Enabled||DocumentInteraction)return;returnRequested=false;chargeHold=false;leaveUntil=wanderClock.Elapsed.TotalSeconds+60;wakeUntil=leaveUntil;wanderSchedule.Reset();nextProbe=0;Animate();}
  void WakeHousing(){wakeUntil=wanderClock.Elapsed.TotalSeconds+8;returnRequested=false;}
  void FeedEnergy(){if(housing.Enabled&&housing.Battery){energy.Percent=HousingRules.Spend(energy.Percent,.5,true);energyDirty=true;}WakeHousing();}
  void TouchEnergy(){if(housing.Enabled&&housing.Battery){energy.Percent=HousingRules.Spend(energy.Percent,.2,true);energyDirty=true;}WakeHousing();}
  void TickHousing(){double t=wanderClock.Elapsed.TotalSeconds,dt=lastEnergyTick<0?0:t-lastEnergyTick;lastEnergyTick=t;if(dockClosed||!IsVisible||fadingOut||c.SessionSuspended||FullscreenHidden||c.S.Hidden||!housing.Enabled)return;
   if(housing.Battery){double next=Charging||!AtHousing?HousingRules.Advance(energy.Percent,dt,true,Charging,wander.Active):energy.Percent;if(Math.Abs(next-energy.Percent)>1e-9){energy.Percent=next;energyDirty=true;}if(t>=leaveUntil)chargeHold=HousingRules.HoldCharge(chargeHold,energy.Percent);if(chargeHold&&!AtHousing&&!HousingBusy){returnRequested=true;if(wander.Active)StopWandering(false);}}
   if(returnRequested&&!HousingBusy){var h=HousingHome();var delta=h-new Point(ax,ay);double len=delta.Length;if(len<1){ax=h.X;ay=h.Y;returnRequested=false;LayoutRobot();}else{double step=HousingRules.Step(len,dt);if(step>0){ax+=delta.X/len*step;ay+=delta.Y/len*step;LayoutRobot();}}}
   double goal=HousingSleep?1:0;dockPose+=(goal-dockPose)*(1-Math.Exp(-8*Math.Min(.15,Math.Max(0,dt))));if(Math.Abs(dockPose-goal)<.005)dockPose=goal;Head.DockPose=dockPose;
   if(t-lastEnergySave>=30){lastEnergySave=t;SaveCompanionEnergy();}if(t-lastDockPaint>=.125){lastDockPaint=t;RefreshHousing();}
  }
  public void SaveCompanionEnergy(){if(!energyDirty)return;try{CompanionStorage.Write(EnergyPath,energy);energyDirty=false;energyError=null;}catch(Exception ex) when(CompanionStorage.IsError(ex)){energyError=ex.Message;}}
  void HideHousing(){lastEnergyTick=-1;lastDockPaint=-1;returnRequested=false;dockPose=0;Head.DockPose=0;SaveCompanionEnergy();if(dock!=null&&dock.IsVisible)dock.Hide();}
  void CloseHousing(){dockClosed=true;HideHousing();if(dock!=null){dock.Close();dock=null;}}
  void RefreshHousing(){if(dockClosed)return;lastDockPaint=wanderClock.Elapsed.TotalSeconds;bool visible=IsVisible&&!fadingOut&&!c.SessionSuspended&&!FullscreenHidden&&!c.S.Hidden&&c.S.CompanionModule&&HousingRules.Visible(housing,Charging);if(!visible){if(dock!=null&&dock.IsVisible)dock.Hide();return;}
   if(dock==null){dock=new HousingWindow(this);var window=dock;window.Closed+=(s,e)=>{if(dock==window)dock=null;};}var a=Area();var h=HousingHome();double w=Math.Min(a.Width,hw*1.24*housing.Size/100.0),height=Math.Min(a.Height,hw*.38*housing.Size/100.0);dock.Width=w;dock.Height=height;dock.Left=Clamp(h.X+(hw-w)/2,a.Left,a.Right-w);dock.Top=Clamp(h.Y+hh*.92,a.Top,a.Bottom-height);dock.Topmost=c.S.Top;dock.Opacity=housing.Opacity/100.0;dock.UpdateDock(housing,energy.Percent,Charging,AtHousing,wanderClock.Elapsed.TotalSeconds,HousingAccent());if(!dock.IsVisible)dock.Show();if(!dock.ClickThrough(ClickThroughActive)){dock.Hide();}
  }
  string HousingAccent(){return housing.SyncColors&&appearance.Enabled?appearance.Accent:housing.Color;}
  public void MoveHousing(System.Drawing.Point previous,System.Drawing.Point current){if(!housing.Enabled||housing.Locked||DocumentInteraction||HasReminder||ClickThroughActive)return;StopWandering(false);var h=HousingHome();var delta=ToDip(current.X,current.Y)-ToDip(previous.X,previous.Y);screen=System.Windows.Forms.Screen.FromPoint(current);ax=h.X+delta.X;ay=h.Y+delta.Y;LayoutRobot();Remember();RefreshHousing();}
  public void FinishHousingMove(){c.Save();}
 }
}
