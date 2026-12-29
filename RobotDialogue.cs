using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Nova {
 partial class Robot {
  Border ambientNotice;
  readonly DialogueSchedule dialogue=new DialogueSchedule();
  readonly ActiveUseClock activeUse=new ActiveUseClock();
  DialogueEvent ambientKind;
  double ambientUntil,nextIdleTalk=-1,nextActivityProbe;
  uint latestIdle;
  bool activityKnown;
  bool AmbientVisible {get{return ambientNotice!=null&&ambientNotice.Visibility==Visibility.Visible;}}
  void InitDialogue(){
   ambientNotice=new Border{Background=VisualTheme.B(0x142337),BorderBrush=PanelAccent(),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(13),Child=new TextBlock{Foreground=Brushes.White,FontSize=12,TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center},Visibility=Visibility.Collapsed,IsHitTestVisible=false};
   canvas.Children.Add(ambientNotice);
  }
  double DialogueMultiplier {get{return c.S.DialogueFrequency=="Rare"?2.0:c.S.DialogueFrequency=="Frequent"?.6:1.0;}}
  string Say(DialogueEvent kind,bool bypassGlobal=false){if(c.S.DialogueFrequency=="Off"&&kind!=DialogueEvent.BackToWork&&kind!=DialogueEvent.Feeding)return null;return dialogue.Take(kind,wanderClock.Elapsed.TotalSeconds,random,false,bypassGlobal,DialogueMultiplier,SeasonalRules.Resolve(c.S,DateTime.Now)=="Wizard");}
  bool DialogueAvailable(DateTime now){return BehaviorAvailable&&!ClickThroughActive&&!HasReminder&&!HasUpdate&&!DocumentVisual&&!MenuOpen&&!DockMenuOpen&&!dragging&&!dockDragging&&touchMood==""&&!taps.Pending&&c.S.AnimateRobot&&c.S.PersonalityMode!="Minimal"&&!Rules.Suppressed(c.S,now)&&wanderNotice.Visibility!=Visibility.Visible&&touchNotice.Visibility!=Visibility.Visible;}
  bool BoardOpen {get{return c.Dash!=null&&c.Dash.IsVisible&&c.Dash.WindowState!=WindowState.Minimized;}}
  bool AmbientPhase(DialogueEvent kind){
   var phase=CurrentBehavior;
   if(kind==DialogueEvent.TaskDone||kind==DialogueEvent.AllDone)return Celebrating&&phase==CompanionPhase.DirectInteraction;
   if(kind==DialogueEvent.WanderStart)return phase==CompanionPhase.Wandering;
   if(kind==DialogueEvent.ReturningDock)return phase==CompanionPhase.ReturningHome||phase==CompanionPhase.Charging||phase==CompanionPhase.Idle;
   if(kind==DialogueEvent.LowBattery)return phase==CompanionPhase.Idle||phase==CompanionPhase.Wandering||phase==CompanionPhase.ReturningHome||phase==CompanionPhase.Charging;
   if(kind==DialogueEvent.LongWork)return phase==CompanionPhase.Idle||phase==CompanionPhase.Charging;
   if(kind==DialogueEvent.Charged)return phase==CompanionPhase.Idle||phase==CompanionPhase.Wandering;
   return phase==CompanionPhase.Idle;
  }
  bool AmbientAllowed(DialogueEvent kind,DateTime now){
   if(!DialogueAvailable(now)||!AmbientPhase(kind))return false;
   if(kind==DialogueEvent.WizardSpell&&(c.S.DialogueFrequency=="Off"||SeasonalRules.Resolve(c.S,now)!="Wizard"))return false;
   if(kind!=DialogueEvent.TaskDone&&kind!=DialogueEvent.AllDone&&BoardOpen)return false;
   if((kind==DialogueEvent.Idle||kind==DialogueEvent.LongWork||kind==DialogueEvent.WizardSpell)&&hovering)return false;
   if(c.Work.Active&&kind!=DialogueEvent.TaskDone&&kind!=DialogueEvent.AllDone&&kind!=DialogueEvent.LongWork)return false;
   return true;
  }
  bool ShowAmbient(DialogueEvent kind,bool important=false,string overrideText=null,Action<string> onShown=null){
   if(!AmbientAllowed(kind,DateTime.Now)||(!important&&(AmbientVisible||chargingNotice.Visibility==Visibility.Visible)))return false;
   string text=Say(kind,important);if(string.IsNullOrEmpty(text))return false;if(!string.IsNullOrEmpty(overrideText))text=overrideText;
   if(important)HideChargingNotice();
   if(mini)ClearBubble(false,false);
   ambientKind=kind;ambientUntil=wanderClock.Elapsed.TotalSeconds+4;
   ((TextBlock)ambientNotice.Child).Text=text;ambientNotice.BorderBrush=PanelAccent();ambientNotice.Visibility=Visibility.Visible;LayoutRobot();Touch();if(onShown!=null)onShown(text);return true;
  }
  WizardEffect TryWizardSpell(){
   string spell=null;
   if(!ShowAmbient(DialogueEvent.WizardSpell,onShown: text=>spell=text))return WizardEffect.None;
   return WizardRules.SpellEffect(spell);
  }
  void ClearAmbient(){if(!AmbientVisible)return;ambientNotice.Visibility=Visibility.Collapsed;if(IsVisible&&!documentClosed)LayoutRobot();}
  void ResetActivityDialogue(){ClearAmbient();activeUse.Reset();activityKnown=false;nextActivityProbe=0;nextIdleTalk=-1;}
  void TickDialogue(DateTime now){
   double clock=wanderClock.Elapsed.TotalSeconds;
   if(AmbientVisible&&(clock>=ambientUntil||!AmbientAllowed(ambientKind,now)))ClearAmbient();
   if(!BehaviorAvailable){ResetActivityDialogue();return;}
   if(clock>=nextActivityProbe){
    nextActivityProbe=clock+1;uint stamp;activityKnown=DesktopNative.InputStamp(out stamp,out latestIdle);
    bool scheduledBreak=c.Work.Active&&(c.Work.Paused||c.Work.Kind=="Short break"||c.Work.Kind=="Long break");
    activeUse.Tick(clock,latestIdle,activityKnown&&!scheduledBreak);
   }
   if(nextIdleTalk<0)nextIdleTalk=clock+random.Next(480,721)*DialogueMultiplier;
   if(activeUse.Due&&ShowAmbient(DialogueEvent.LongWork)){activeUse.Acknowledge();nextIdleTalk=clock+random.Next(480,721)*DialogueMultiplier;return;}
   if(clock>=nextIdleTalk&&activityKnown&&latestIdle>=120000&&ShowAmbient(DialogueEvent.Idle))nextIdleTalk=clock+random.Next(480,721)*DialogueMultiplier;
  }
 }
}

