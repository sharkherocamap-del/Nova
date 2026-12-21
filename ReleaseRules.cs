using System;
using System.Globalization;
namespace Nova {
 public static class ReleaseRules {
  public static bool IsDailyBackupName(string name){DateTime day;return name!=null&&name.Length==18&&name.StartsWith("NOVA-",StringComparison.Ordinal)&&name.EndsWith(".json",StringComparison.Ordinal)&&DateTime.TryParseExact(name.Substring(5,8),"yyyyMMdd",CultureInfo.InvariantCulture,DateTimeStyles.None,out day);}
  // Preserve explicit due dates and already-delivered one-shot reminders; only
  // rebase the regular/smart cadence when the wall clock moves backwards.
  public static bool RebaseClock(State s,DateTime previous,DateTime now){if((previous-now).TotalSeconds<=2)return false;s.Next=now.AddMinutes(Rules.Clamp(s.Interval));foreach(var t in s.Tasks)if(!t.Done&&t.LastAlert.HasValue&&t.LastAlert.Value>now)t.LastAlert=now;return true;}
  // A combined alert covers regular/smart cadence, but only the named personal
  // alarm is consumed. Other one-shot alarms stay eligible for the next message.
  public static void AcknowledgeDisplayed(State s,DateTime now,string displayedId){s.Next=now.AddMinutes(Rules.Clamp(s.Interval));foreach(var t in s.Tasks){if(!KnowledgeRules.ActivePending(s,t))continue;t.LastAlert=now;if(displayedId!=null&&t.Id==displayedId&&Modular.PersonalAt(t,now)<=now)t.PersonalAlerted=now;}}
 }
}
