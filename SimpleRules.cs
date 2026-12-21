using System;
using System.Linq;
namespace Nova {
// V2.1 deliberately treats every task as an independent card. Legacy metadata is
// preserved for export/recovery, but cannot silently trigger recurrence or block work.
public static class SimpleRules {
 public const string Todo="To do", Doing="In progress", Done="Done";
 public static string Lane(Mission t){return t.Done?Done:t.InProgress?Doing:Todo;}
 public static bool Move(Mission t,string lane,DateTime now){
  if(t==null||(lane!=Todo&&lane!=Doing&&lane!=Done)||Lane(t)==lane)return false;
  t.ColumnId=null;if(lane==Done){t.Done=true;t.InProgress=false;t.CompletedAt=now;t.DueAtCompletion=t.Due;}
  else {t.Done=false;t.InProgress=lane==Doing;t.CompletedAt=null;t.DueAtCompletion=null;t.LastAlert=null;}
  return true;
 }
 public static bool Overdue(Mission t,DateTime now){return !t.Done&&t.Due.HasValue&&t.Due.Value<=now;}
 public static void Configure(State s,DateTime now){
  s.Smart=false;s.FocusUntil=null;s.SnoozeUntil=null;s.WorkFocus=false;s.BriefingEnabled=false;s.SpeechEnabled=false;s.ClickThrough=false;
  s.PetAnimations=false;s.PersonalityMode="Calm";s.AnimateRobot=true;s.HoverReaction=true;s.RobotSound=false;s.WorkCountdown=false;s.Duration=15;
  s.Top=true;s.GlobalHotkeys=true;s.SnapEdges=true;s.HideFullscreen=true;
  s.Next=now.AddMinutes(Rules.Clamp(s.Interval));
 }
 public static DateTime Next(State s){return s.Enabled&&s.Tasks.Any(t=>KnowledgeRules.ActivePending(s,t))?s.Next:DateTime.MaxValue;}
}
}
