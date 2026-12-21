using System;
using System.Collections.Generic;
using System.Linq;

namespace Nova {
public static class WorkRules {
 public static readonly string[] Lanes={"To do","In progress","Blocked","Done"};
 public static void Normalize(State s){s.WorkMinutes=Clamp(s.WorkMinutes,1,180,25);s.ShortBreakMinutes=Clamp(s.ShortBreakMinutes,1,60,5);s.LongBreakMinutes=Clamp(s.LongBreakMinutes,1,120,15);s.LongBreakEvery=Clamp(s.LongBreakEvery,1,12,4);s.WorkSessions=Math.Max(0,s.WorkSessions);s.WorkSeconds=Nonnegative(s.WorkSeconds);s.DailyWorkSeconds=Nonnegative(s.DailyWorkSeconds);s.DailyWorkSessions=Math.Max(0,s.DailyWorkSessions);foreach(var t in s.Tasks){t.TrackedSeconds=Nonnegative(t.TrackedSeconds);t.WorkSessions=Math.Max(0,t.WorkSessions);t.DependsOn=(t.DependsOn??new List<string>()).Where(x=>!string.IsNullOrWhiteSpace(x)&&x!=t.Id).Distinct(StringComparer.Ordinal).ToList();if(t.Done)t.InProgress=false;}}
 static int Clamp(int n,int min,int max,int fallback){return n<=0?fallback:Math.Max(min,Math.Min(max,n));}
 public static double Nonnegative(double n){return double.IsNaN(n)||double.IsInfinity(n)||n<0?0:Math.Min(n,3155760000d);}
 public static DateTime LocalDay(DateTime now){return (now.Kind==DateTimeKind.Utc?now.ToLocalTime():now).Date;}
 public static void EnsureDay(State s,DateTime now){var day=LocalDay(now);if(!s.WorkDay.HasValue||s.WorkDay.Value.Date!=day){s.WorkDay=day;s.DailyWorkSeconds=0;s.DailyWorkSessions=0;}}
 public static double TodaySeconds(State s,DateTime now){return s.WorkDay.HasValue&&s.WorkDay.Value.Date==LocalDay(now)?Nonnegative(s.DailyWorkSeconds):0;}
 public static int TodaySessions(State s,DateTime now){return s.WorkDay.HasValue&&s.WorkDay.Value.Date==LocalDay(now)?Math.Max(0,s.DailyWorkSessions):0;}
 public static string TimerText(double seconds){long n=(long)Math.Ceiling(Nonnegative(seconds));return n>=3600?(n/3600).ToString("00")+":"+((n/60)%60).ToString("00")+":"+(n%60).ToString("00"):(n/60).ToString("00")+":"+(n%60).ToString("00");}
 public static string[] Blockers(State s,Mission t){return (t.DependsOn??new List<string>()).Where(id=>!s.Tasks.Any(x=>x.Id==id&&x.Done)).Select(id=>s.Tasks.FirstOrDefault(x=>x.Id==id)?.Title??"Missing prerequisite").ToArray();}
 public static bool Blocked(State s,Mission t){return false; /* Dependencies retained as legacy metadata only. */}
 public static string Lane(State s,Mission t){return t.Done?"Done":Blocked(s,t)?"Blocked":t.InProgress?"In progress":"To do";}
 public static bool ValidDependencies(State s,string id,IEnumerable<string> proposed){var ids=proposed.Distinct().ToArray();if(ids.Any(x=>x==id||!s.Tasks.Any(t=>t.Id==x)))return false;var visited=new HashSet<string>(StringComparer.Ordinal);var pending=new Stack<string>(ids);while(pending.Count>0){var current=pending.Pop();if(current==id)return false;if(!visited.Add(current))continue;var task=s.Tasks.FirstOrDefault(x=>x.Id==current);if(task!=null)foreach(var dep in task.DependsOn??new List<string>())pending.Push(dep);}return true;}
 public static string Format(double seconds){var n=(long)Math.Floor(Nonnegative(seconds));return (n/3600).ToString("00")+":"+((n/60)%60).ToString("00")+":"+(n%60).ToString("00");}
 public static bool LongBreakDue(State s){return s.WorkSessions>0&&s.WorkSessions%s.LongBreakEvery==0;}
}
// One runtime session, driven by the existing Core timer. No background thread or timer.
public class WorkClock {
 public string Kind {get;private set;}="Idle";
 public string TaskId {get;private set;}
 public bool Paused {get;private set;}
 public string LastFinished {get;private set;}
 public double Remaining {get;private set;}
 public double Elapsed {get;private set;}
 DateTime last; double unsaved;
 public bool Active {get{return Kind!="Idle";}}
 public bool Focus {get{return Kind=="Focus"&&!Paused;}}
 public bool NeedsCheckpoint {get{return unsaved>=60;}}
 public void Saved(){unsaved=0;}
 public bool Start(State s,string kind,Mission task,DateTime now){if(Active||!(kind=="Focus"||kind=="Manual"||kind=="Short break"||kind=="Long break"))return false;if(kind=="Manual"&&task==null)return false;if((kind=="Short break"||kind=="Long break")&&task!=null)return false;if(task!=null&&(!s.Tasks.Contains(task)||!KnowledgeRules.ActivePending(s,task)||WorkRules.Blocked(s,task)))return false;LastFinished=null;Kind=kind;TaskId=task?.Id;Paused=false;Elapsed=0;Remaining=kind=="Manual"?0:60d*(kind=="Focus"?s.WorkMinutes:kind=="Short break"?s.ShortBreakMinutes:s.LongBreakMinutes);last=now;if(task!=null)task.InProgress=true;return true;}
 // Returns completed interval kind; manual sessions never auto-complete.
 public string Tick(State s,DateTime now){if(!Active)return null;var task=TaskId==null?null:s.Tasks.FirstOrDefault(t=>t.Id==TaskId);if(TaskId!=null&&(task==null||!KnowledgeRules.ActivePending(s,task)||WorkRules.Blocked(s,task))){Cancel();return null;}if(Paused)return null;var previous=last;double dt=Math.Max(0,(now-last).TotalSeconds);last=now;if(Kind!="Manual")dt=Math.Min(dt,Remaining);var earnedEnd=previous.AddSeconds(dt);Elapsed+=dt;if(Kind=="Focus"||Kind=="Manual"){if(task!=null)task.TrackedSeconds=WorkRules.Nonnegative(task.TrackedSeconds+dt);if(Kind=="Focus"){s.WorkSeconds=WorkRules.Nonnegative(s.WorkSeconds+dt);WorkRules.EnsureDay(s,earnedEnd);var local=earnedEnd.Kind==DateTimeKind.Utc?earnedEnd.ToLocalTime():earnedEnd;s.DailyWorkSeconds=WorkRules.Nonnegative(s.DailyWorkSeconds+Math.Min(dt,local.TimeOfDay.TotalSeconds));}unsaved+=dt;}
 if(Kind=="Manual")return null;Remaining=Math.Max(0,Remaining-dt);if(Remaining>0)return null;string finished=Kind;if(finished=="Focus"){if(s.WorkSessions<int.MaxValue)s.WorkSessions++;WorkRules.EnsureDay(s,earnedEnd);if(s.DailyWorkSessions<int.MaxValue)s.DailyWorkSessions++;if(task!=null&&task.WorkSessions<int.MaxValue)task.WorkSessions++;}Cancel();LastFinished=finished;return finished;}
 public void Pause(State s,DateTime now){Tick(s,now);if(Active)Paused=true;}
 // A long dispatcher/sleep gap is ambiguous; pause rather than invent work time.
 public bool PauseAfterGap(DateTime now,double maxSeconds=15){if(!Active||Paused||(now-last).TotalSeconds<=maxSeconds)return false;last=now;Paused=true;return true;}
 public void PauseForStandby(State s,DateTime now){if(!PauseAfterGap(now))Pause(s,now);}
 public void DiscardGap(DateTime now){if(Active)last=now;}
 public void Resume(DateTime now){if(Active&&Paused){last=now;Paused=false;}}
 public void Cancel(){LastFinished=null;Kind="Idle";TaskId=null;Paused=false;Remaining=0;Elapsed=0;}
 public string Display {get{return !Active?"No active session":Kind+(Paused?" (paused)":"")+"  "+WorkRules.Format(Kind=="Manual"?Elapsed:Math.Ceiling(Remaining));}}
}
}
