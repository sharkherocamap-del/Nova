using System;
using System.IO;
using System.Windows;
using System.Windows.Interop;
namespace Nova {
 partial class Robot {
  HousingSettings housing=new HousingSettings();CompanionEnergy energy=new CompanionEnergy();HousingWindow dock;
  bool chargeHold,returnRequested,dockClosed,energyDirty,dockDragging,lowAnnounced,lowPending,returnAnnounced,chargedPending;double dockPose,lastDockPaint=-1;double lastEnergyTick=-1,lastEnergySave,leaveUntil,wakeUntil;string housingError,energyError;
  string HousingPath {get{return Path.Combine(Path.GetDirectoryName(c.PathName),"housing-settings.json");}}
  string EnergyPath {get{return Path.Combine(Path.GetDirectoryName(c.PathName),"companion-state.json");}}
  public HousingSettings CurrentHousing {get{return housing.Copy();}}
  public double BatteryPercent {get{return energy.Percent;}}
  public string HousingError {get{return housingError??energyError;}}
  void InitHousing(){housing=CompanionStorage.Load(HousingPath,()=>new HousingSettings(),s=>s.Validate(),out housingError);energy=CompanionStorage.Load(EnergyPath,()=>new CompanionEnergy(),s=>s.Validate(),out energyError);EnsureEnergyDay();chargeHold=housing.Enabled&&housing.Battery&&HousingRules.HoldCharge(energy.ChargeCycle,energy.Percent,false);}
  public bool SaveHousing(HousingSettings next,out string error){error=null;if(DocumentInteraction){error="Finish or cancel feeding first.";return false;}try{next.Validate();CompanionStorage.Write(HousingPath,next);}catch(Exception ex) when(CompanionStorage.IsError(ex)){error=ex.Message;return false;}housing=next.Copy();housingError=null;Place();if(!housing.Enabled||!housing.Battery){lowPending=chargedPending=false;SetChargeHold(false);SaveCompanionEnergy();returnRequested=false;dockPose=0;Head.DockPose=0;}RefreshHousing();Animate();return true;}
  public void OpenHousingSettings(){c.OpenHousingSettings();}
  HomeLayout HomeGeometry(){var a=Area();return new HomeLayout(a.Left,a.Top,a.Width,a.Height,hw,hh,housing.Enabled&&housing.Visibility!="Hidden",housing.Size,housing.Style);}
  double HomeHeight(){return HomeGeometry().FootHeight;}
  Point HousingHome(){var g=HomeGeometry();return new Point(g.X(c.S.MonitorX),g.Y(c.S.MonitorY));}
  bool AtHousing {get{var h=HousingHome();return !wander.Active&&Math.Abs(ax-h.X)<2&&Math.Abs(ay-h.Y)<2;}}
  bool CanCharge {get{return housing.Enabled&&housing.Battery&&chargeHold&&AtHousing&&energy.Percent<100&&wanderClock.Elapsed.TotalSeconds>=Math.Max(leaveUntil,wakeUntil);}}
  bool Charging {get{return BehaviorRules.MayCharge(CurrentBehavior);}}
  bool HousingSleep {get{return Charging&&!ClickThroughActive&&!hovering&&!c.Work.Active&&!HasUpdate;}}
  bool HousingBusy {get{return CurrentBehavior!=CompanionPhase.Idle&&CurrentBehavior!=CompanionPhase.Charging&&CurrentBehavior!=CompanionPhase.Wandering;}}
  bool HousingBlocksWander {get{return housing.Enabled&&(returnRequested||Charging||(housing.Battery&&chargeHold));}}
  public string DockActionLabel {get{return Charging||returnRequested||chargeHold?"Leave dock":"Charge now";}}
  public void ToggleDockCharge(){if(!housing.Enabled)return;if(Charging||returnRequested||chargeHold)LeaveDock();else ChargeNow();}
  public void ReturnHome(){if(DocumentInteraction||HasReminder)return;if(housing.Enabled){returnRequested=!AtHousing;StopWandering(false);Animate();}else StopWandering();}
  public void ChargeNow(){if(!housing.Enabled||!BehaviorAvailable)return;EnsureEnergyDay();leaveUntil=0;wakeUntil=0;SetChargeHold(housing.Battery&&energy.Percent<100);SaveCompanionEnergy();returnRequested=!AtHousing;StopWandering(false);Animate();}
  public void LeaveDock(){if(!housing.Enabled||DocumentInteraction||HasReminder)return;returnRequested=false;SetChargeHold(false);SaveCompanionEnergy();leaveUntil=wanderClock.Elapsed.TotalSeconds+Math.Max(60,WanderRules.IdleThresholdMilliseconds(c.S.WanderFrequency,c.S.WanderIdleMinutes)/1000.0+30);wakeUntil=leaveUntil;wanderSchedule.Reset();nextProbe=0;Animate();}
  readonly ChargingNoticeSchedule chargingMessages=new ChargingNoticeSchedule();
  void InitChargingNotice(){chargingNotice=new System.Windows.Controls.Border{Background=VisualTheme.B(0x142337),BorderBrush=PanelAccent(),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(13),Child=new System.Windows.Controls.TextBlock{Foreground=System.Windows.Media.Brushes.White,FontSize=12,TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center,VerticalAlignment=VerticalAlignment.Center},Visibility=Visibility.Collapsed,IsHitTestVisible=false};canvas.Children.Add(chargingNotice);}
  void TickChargingNotice(){
   bool eligible=Charging&&!AmbientVisible&&!DocumentVisual&&!HasReminder&&!HasUpdate&&!MenuOpen&&!ClickThroughActive&&!c.Work.Active&&!Rules.Suppressed(c.S,DateTime.Now);
   bool show=chargingMessages.Tick(wanderClock.Elapsed.TotalSeconds,eligible);
   if(!show){HideChargingNotice();return;}
   string message=L("Charging -- ","Đang sạc -- ")+Math.Floor(energy.Percent).ToString("0")+L("% completed","% hoàn tất");
   var text=(System.Windows.Controls.TextBlock)chargingNotice.Child;
   if(chargingNotice.Visibility!=Visibility.Visible||text.Text!=message){if(mini)ClearBubble(false,false);text.Text=message;chargingNotice.BorderBrush=PanelAccent();chargingNotice.Visibility=Visibility.Visible;LayoutRobot();}
  }
  void HideChargingNotice(){if(chargingNotice!=null&&chargingNotice.Visibility==Visibility.Visible){chargingNotice.Visibility=Visibility.Collapsed;if(IsVisible&&!documentClosed)LayoutRobot();}}
  void WakeHousing(){wakeUntil=wanderClock.Elapsed.TotalSeconds+8;}
  void SpendEnergy(double cost){if(housing.Enabled&&housing.Battery){EnsureEnergyDay();energy.Percent=HousingRules.Spend(energy.Percent,cost,true);energyDirty=true;}}
  void FeedEnergy(){SpendEnergy(.5);WakeHousing();}
  void TouchEnergy(){SpendEnergy(.2);WakeHousing();}
  void SpendTaskEnergy(){SpendEnergy(.3);WakeHousing();}
  void SetChargeHold(bool held){chargeHold=held;if(energy.ChargeCycle!=held){energy.ChargeCycle=held;energyDirty=true;}}
  bool EnsureEnergyDay(){
   if(!housing.Enabled||!housing.Battery||!energy.BeginDay(DateTime.Now,random))return false;
   // A running charge may continue across midnight; a fresh day after exit starts unlatched.
   SetChargeHold(chargeHold);energyDirty=true;lowAnnounced=lowPending=returnAnnounced=chargedPending=false;
   SaveCompanionEnergy();return true;
  }
  void TickHousing(){double t=wanderClock.Elapsed.TotalSeconds,dt=lastEnergyTick<0?0:t-lastEnergyTick;lastEnergyTick=t;if(dockClosed||!BehaviorAvailable||!housing.Enabled)return;
   if(housing.Battery){if(EnsureEnergyDay())dt=0;if(t>=leaveUntil)SetChargeHold(HousingRules.HoldCharge(chargeHold,energy.Percent,AtHousing));if(chargeHold&&!AtHousing&&t>=leaveUntil)returnRequested=true;}
   var phase=CurrentBehavior;
   if(BehaviorRules.MayReturn(phase)){
    if(!returnAnnounced&&ShowAmbient(DialogueEvent.ReturningDock))returnAnnounced=true;
    if(wander.Active)StopWandering(false);var h=HousingHome();var delta=h-new Point(ax,ay);double len=delta.Length;
    if(len<1){ax=h.X;ay=h.Y;returnRequested=false;LayoutRobot();}else{double step=HousingRules.Step(len,dt);if(step>0){ax+=delta.X/len*step;ay+=delta.Y/len*step;LayoutRobot();}}
   }
   if(!returnRequested)returnAnnounced=false;
   if(housing.Battery){
    bool charging=Charging;double before=energy.Percent;bool working=c.Work.Active&&!c.Work.Paused&&(c.Work.Kind=="Focus"||c.Work.Kind=="Manual");
    var activity=charging?EnergyActivity.Charging:wander.Active?EnergyActivity.Wandering:working?EnergyActivity.Working:!AtHousing?EnergyActivity.Away:EnergyActivity.Idle;
    double next=HousingRules.Advance(before,dt,true,activity);
    if(Math.Abs(next-before)>1e-9){energy.Percent=next;energyDirty=true;}
    if(charging&&before<100&&energy.Percent>=100){SetChargeHold(false);chargedPending=true;HideChargingNotice();SaveCompanionEnergy();}
    if(energy.Percent>HousingRules.Low+5){lowAnnounced=false;lowPending=false;}
    if(!lowAnnounced&&(before<=HousingRules.Low||energy.Percent<=HousingRules.Low))lowPending=true;
    if(lowPending&&ShowAmbient(DialogueEvent.LowBattery)){lowAnnounced=true;lowPending=false;}
    if(chargedPending){
     // No stale full-charge messages after another activity or a reminder. Give the milestone
     // one short window only while still essentially full.
     if(energy.Percent<99.95||HasReminder||DocumentVisual||!BehaviorAvailable)chargedPending=false;
     else if(ShowAmbient(DialogueEvent.Charged,true))chargedPending=false;
    }
   }
   double goal=HousingSleep?1:0;dockPose+=(goal-dockPose)*(1-Math.Exp(-8*Math.Min(.15,Math.Max(0,dt))));if(Math.Abs(dockPose-goal)<.005)dockPose=goal;Head.DockPose=dockPose;
   if(t-lastEnergySave>=30){lastEnergySave=t;SaveCompanionEnergy();}if(t-lastDockPaint>=.125){lastDockPaint=t;RefreshHousing();}
  }
  public void SaveCompanionEnergy(){if(!energyDirty)return;try{CompanionStorage.Write(EnergyPath,energy);energyDirty=false;energyError=null;}catch(Exception ex) when(CompanionStorage.IsError(ex)){energyError=ex.Message;}}
  void HideHousing(){HideChargingNotice();chargingMessages.Tick(wanderClock.Elapsed.TotalSeconds,false);dockDragging=false;chargedPending=false;returnAnnounced=false;lastEnergyTick=-1;lastDockPaint=-1;returnRequested=false;dockPose=0;Head.DockPose=0;SaveCompanionEnergy();if(dock!=null&&dock.IsVisible)dock.Hide();}
  void CloseHousing(){dockClosed=true;HideHousing();if(dock!=null){dock.Close();dock=null;}}
  void RefreshHousing(){if(dockClosed||documentDragSession)return;lastDockPaint=wanderClock.Elapsed.TotalSeconds;bool visible=IsVisible&&!fadingOut&&!c.SessionSuspended&&!FullscreenHidden&&!c.S.Hidden&&c.S.CompanionModule&&HousingRules.Visible(housing,Charging||dockDragging||DockMenuOpen);if(!visible){if(dock!=null&&dock.IsVisible)dock.Hide();return;}
   if(dock==null){dock=new HousingWindow(this);var window=dock;window.Closed+=(s,e)=>{if(dock==window)dock=null;};}var g=HomeGeometry();var h=HousingHome();dock.Width=g.DockWidth;dock.Height=g.DockHeight;dock.Left=g.DockX(h.X);dock.Top=g.DockY(h.Y);dock.Topmost=c.S.Top;dock.Opacity=housing.Opacity/100.0;dock.UpdateDock(housing,energy.Percent,Charging,AtHousing,wanderClock.Elapsed.TotalSeconds,HousingAccent());if(!dock.IsVisible){dock.Show();PlaceDockBehind();}if(!dock.ClickThrough(ClickThroughActive)){dock.Hide();}
  }
  void PlaceDockBehind(){if(dock!=null&&dock.IsVisible)DesktopNative.Behind(new WindowInteropHelper(dock).Handle,new WindowInteropHelper(this).Handle);}
  string HousingAccent(){return housing.SyncColors&&appearance.Enabled?appearance.Accent:housing.Color;}
  public void MoveHousing(System.Drawing.Point previous,System.Drawing.Point current){if(!housing.Enabled||housing.Locked||DocumentInteraction||HasReminder||ClickThroughActive)return;StopWandering(false);returnRequested=false;var h=HousingHome();var delta=ToDip(current.X,current.Y)-ToDip(previous.X,previous.Y);screen=System.Windows.Forms.Screen.FromPoint(current);ax=h.X+delta.X;ay=h.Y+delta.Y;Remember();LayoutRobot();RefreshHousing();}
  public bool BeginHousingMove(){if(!BehaviorAvailable||housing.Locked||DocumentInteraction||HasReminder||ClickThroughActive)return false;dockDragging=true;returnRequested=false;StopWandering(false);WakeHousing();return true;}
  public void FinishHousingMove(bool moved){dockDragging=false;if(moved)c.Save();PlaceDockBehind();Animate();}
 }
}
