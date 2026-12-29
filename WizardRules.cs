using System;

namespace Nova {
 // Pure geometry and timing policy shared by both renderers and the console tests.
 public struct WizardHatFit {
  public readonly double BrimY, BrimHalfWidth, NativeY, NativeWidth, NativeHeight;
  public WizardHatFit(double y,double w,double ny,double nw,double nh){BrimY=y;BrimHalfWidth=w;NativeY=ny;NativeWidth=nw;NativeHeight=nh;}
 }
 public enum WizardEffect { None, Wave, Summon, Miscast, Celebrate, Feeding, Charging, Wander }
 public struct WizardPose {
  public readonly WizardEffect Effect;
  public readonly double Progress;
  public WizardPose(WizardEffect effect,double progress){Effect=effect;Progress=Math.Max(0,Math.Min(1,progress));}
  public bool Animated {get{return Effect!=WizardEffect.None;}}
 }
 public static class WizardRules {
  public const double CastInterval=180, CastDuration=2.8;
  public static WizardHatFit Fit(string shape){
   switch(shape){
    case "Oval":return new WizardHatFit(55,65,.83,.84,.82);
    case "Rounded square":return new WizardHatFit(65,85,.76,1.13,.96);
    case "Angular":return new WizardHatFit(64,78,.75,1.02,.99);
    case "Capsule":return new WizardHatFit(86,88,.53,1.13,1.18);
    default:return new WizardHatFit(65,78,.75,1,1);
   }
  }
  public static bool IsWave(WizardEffect effect){return effect==WizardEffect.Wave||effect==WizardEffect.Summon||effect==WizardEffect.Miscast||effect==WizardEffect.Celebrate;}
  // Rest angle is slightly inward; the deliberate flick, sweep and recovery return
  // to the same pose. Everything fits inside the 256-unit face, even at minimum size.
  public static double WandAngle(WizardPose pose){
   if(!IsWave(pose.Effect))return -9;
   double p=pose.Progress;return -9+Math.Sin(Math.PI*p)*(-11+17*Math.Sin(p*4*Math.PI));
  }
  public static double WandLift(WizardPose pose){return IsWave(pose.Effect)?-7*Math.Sin(Math.PI*pose.Progress):0;}
  public static string Incantation(WizardEffect effect){
   switch(effect){
    case WizardEffect.Summon:return "Tartus Summonus!";
    case WizardEffect.Miscast:return "Oops... wrong spell!";
    case WizardEffect.Wave:return "Lumen Parva!";
    default:return null;
   }
  }
  // Match the existing summoning and comic miscast effects to specific incantations.
  public static WizardEffect SpellEffect(string spell){
   if(spell=="Accio!")return WizardEffect.Summon;
   if(spell=="Riddikulus!")return WizardEffect.Miscast;
   return WizardEffect.Wave;
  }
  public static string SeasonalLine(DialogueEvent kind,int index,string original){
   switch(kind){
    case DialogueEvent.Idle:return index==0?"A little quiet... time to practise magic.":index==1?"Perhaps I should study another spell.":original;
    case DialogueEvent.WanderStart:return index==0?"Ventus Liber! A little adventure.":original;
    case DialogueEvent.LowBattery:return index==0?"My mana reserves are fading...":original;
    case DialogueEvent.ReturningDock:return index==0?"Domus Arcana! Even wizards need a nap.":original;
    case DialogueEvent.Charged:return index==0?"Restorare! Fully charged.":original;
    case DialogueEvent.TaskDone:return index==0?"Perfectum! Another quest conquered.":original;
    case DialogueEvent.AllDone:return index==0?"We make a magical team!":original;
    case DialogueEvent.RepeatedTap:return index==0?"Careful! I might turn you into a frog.":original;
    case DialogueEvent.DoubleTap:return index==0?"Hehe! That tickles my magic circuits.":original;
    default:return original; // Feeding and the EBT 2.0 line stay intact.
   }
  }
 }
 // One monotonic, interruptible schedule; never starts a timer or owns robot movement.
 public sealed class WizardSchedule {
  double due=-1,start,previous=-1; WizardEffect cast; bool wasCelebrating;
  public void Reset(){due=-1;previous=-1;cast=WizardEffect.None;wasCelebrating=false;}
  public WizardPose Tick(double now,bool enabled,CompanionPhase phase,bool idleAllowed,bool celebrating,Func<WizardEffect> tryCast,out WizardEffect started){
   started=WizardEffect.None;
   if(!enabled){Reset();return new WizardPose(WizardEffect.None,0);}
   if(now<previous){Reset();}
   previous=now;
   if(due<0)due=now+WizardRules.CastInterval;
   bool celebrateEdge=celebrating&&!wasCelebrating;wasCelebrating=celebrating;
   bool idle=phase==CompanionPhase.Idle&&idleAllowed;
   bool celebration=phase==CompanionPhase.DirectInteraction&&celebrating;
   if(celebrateEdge&&celebration){cast=WizardEffect.Celebrate;start=now;}
   if(cast!=WizardEffect.None){
    if((cast==WizardEffect.Celebrate?!celebration:!idle)||now-start>=WizardRules.CastDuration)cast=WizardEffect.None;
    else return new WizardPose(cast,(now-start)/WizardRules.CastDuration);
   }
   if(idle&&now>=due){
    // Only consume the interval when a speech bubble is actually accepted.
    // If another action or dialogue blocks it, keep the single pending cast.
    WizardEffect accepted=tryCast==null?WizardEffect.None:tryCast();
    if(accepted!=WizardEffect.None){cast=accepted;start=now;due=now+WizardRules.CastInterval;started=cast;return new WizardPose(cast,0);}
   }
   // These are passive decorations only, tied to the action already owning the robot.
   WizardEffect effect=phase==CompanionPhase.Feeding?WizardEffect.Feeding:phase==CompanionPhase.Charging?WizardEffect.Charging:phase==CompanionPhase.Wandering?WizardEffect.Wander:WizardEffect.None;
   return new WizardPose(effect,(now%3)/3);
  }
 }
}
