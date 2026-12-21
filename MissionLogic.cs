using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;

namespace Nova {
[DataContract] public class Subtask {
 [DataMember] public string Title="";
 [DataMember] public bool Done;
 public Subtask Copy(bool reset=false){return new Subtask{Title=Title,Done=!reset&&Done};}
}
[DataContract] public class Mission {
 [DataMember(EmitDefaultValue=false)] public string KnowledgeKind,WebLink,SolutionKnowledge;
 [DataMember] public bool Pinned,Archived;
 [DataMember] public string BoardId=Workspace.DefaultId,ColumnId;
 [DataMember] public List<string> Tags=new List<string>(),Attachments=new List<string>();
 [DataMember] public DateTime? PersonalReminder,PersonalAlerted;
 [DataMember] public string PersonalRepeat=WeekdaySchedule.Once;
 [DataMember] public string Id=Guid.NewGuid().ToString();
 [DataMember] public string Title="";
 [DataMember] public string Notes="";
 [DataMember] public DateTime? Due;
 [DataMember] public string Priority="Normal";
 [DataMember] public bool Done;
 [DataMember] public bool PetCredited;
 [DataMember] public bool InProgress;
 [DataMember] public List<string> DependsOn=new List<string>();
 [DataMember] public double TrackedSeconds;
 [DataMember] public int WorkSessions;
 [DataMember] public DateTime? CreatedAt;
 [DataMember] public DateTime? CompletedAt;
 [DataMember] public DateTime? DueAtCompletion;
 [DataMember] public string Category="General";
 [DataMember] public string Repeat="None";
 [DataMember] public int RepeatEvery=1;
 [DataMember] public int AnchorDay;
 [DataMember] public string NextOccurrenceId;
 [DataMember] public DateTime? LastAlert;
 [DataMember] public List<Subtask> Subtasks=new List<Subtask>();
 public void Normalize(){DependsOn=DependsOn??new List<string>();Tags=Modular.Clean(Tags);Attachments=Modular.Clean(Attachments);if(!Done)Archived=false;if(!Done){CompletedAt=null;DueAtCompletion=null;}if(!CompletedAt.HasValue)DueAtCompletion=null;if(string.IsNullOrWhiteSpace(Id))Id=Guid.NewGuid().ToString();Title=Title??"Untitled";Notes=Notes??"";if(string.IsNullOrWhiteSpace(Category))Category="General";if(!Rules.Priorities.Contains(Priority))Priority="Normal";if(!Rules.Repeats.Contains(Repeat)||!Due.HasValue)Repeat="None";RepeatEvery=WeekdaySchedule.Pattern(Repeat)?1:Math.Max(1,Math.Min(365,RepeatEvery));if(!WeekdaySchedule.Pattern(PersonalRepeat)||!PersonalReminder.HasValue)PersonalRepeat=WeekdaySchedule.Once;if(AnchorDay<1||AnchorDay>31)AnchorDay=Due.HasValue?Due.Value.Day:1;if(Subtasks==null)Subtasks=new List<Subtask>();Subtasks.RemoveAll(x=>x==null||string.IsNullOrWhiteSpace(x.Title));}
}
[DataContract] public class State {
 [DataMember] public int KnowledgeSchema;
 [DataMember] public Dictionary<string,string> KnowledgeCategoryKinds=new Dictionary<string,string>();
 [DataMember] public List<string> KnowledgeCategories=new List<string>();
 [DataMember] public List<string> ArchivedKnowledgeCategories=new List<string>();
 [DataMember] public string DialogueFrequency="Normal";
 [DataMember] public int ModularVersion=22;
 [DataMember] public List<TaskBoard> Boards=new List<TaskBoard>{Workspace.DefaultBoard()};
 [DataMember] public string SelectedBoardId=Workspace.DefaultId;
 [DataMember] public bool SmartModule=true,AdvancedModule=true,CalendarModule=true,InsightsModule=true,FocusModule=true,PetModule=true,CompanionModule=true;
 [DataMember] public string UiAccent="Ocean";
 [DataMember] public bool DarkTheme,MiniWidget,QuietHours,DailyBackup=true;
 [DataMember] public int QuietStart=22*60,QuietEnd=7*60;
 [DataMember] public string RobotName="NOVA";
 [DataMember] public DateTime? LastDailyBackup;
 [DataMember] public List<Mission> Templates=new List<Mission>();
 [DataMember] public List<ActivityEntry> Activity=new List<ActivityEntry>();
 [DataMember] public string Language="en";
 [DataMember] public List<Mission> Tasks=new List<Mission>();
 [DataMember] public int Interval=30;
 [DataMember] public int Duration=15;
 [DataMember] public bool Enabled=true;
 [DataMember] public bool Hidden=false;
 [DataMember] public bool Top=true;
 [DataMember] public double X=-1,Y=-1;
 [DataMember] public DateTime Next=DateTime.Now.AddMinutes(30);
 [DataMember] public bool Smart=true;
 [DataMember] public int Soon24=30,Soon3=15,Soon1=10,Soon15=5,Late=15;
 [DataMember] public DateTime? FocusUntil,SnoozeUntil;
 [DataMember] public string Skin="Pearl",PersonalityMode="Calm";
 [DataMember] public string RobotRenderer="Auto";
 [DataMember] public bool RobotTracking=true;
 [DataMember] public int RobotSize=100;
 [DataMember] public bool AnimateRobot=true,HoverReaction=true,RobotSound=false;
 [DataMember] public bool InteractiveTouch=true;
 [DataMember] public bool GreetingEnabled=true,GreetingSummary=true,RadialMenu=true;
 [DataMember] public string GreetingName="";
 [DataMember] public DateTime? LastGreeting;
 [DataMember] public string SeasonMode="Auto",SeasonIntensity="Festive";
 [DataMember] public bool SeasonParticles=true;
 [DataMember] public int BirthdayMonth,BirthdayDay;
 [DataMember] public string MonitorId="";
 [DataMember] public double MonitorX=1,MonitorY=1;
 [DataMember] public bool SnapEdges=true,HideFullscreen=true,GlobalHotkeys=true,ClickThrough=false;
 [DataMember] public int SnapDistance=18;
 [DataMember] public int RobotOpacity=100,IdleOpacity=55,IdleDimSeconds=45,MiniLimit=6;
 [DataMember] public bool IdleDimming=true,DesktopTransitions=true,MiniExpanded=false;
 [DataMember] public int MiniDismissMinutes=30;
 [DataMember(EmitDefaultValue=false)] public DateTime? MiniDismissedUntilUtc;
 [DataMember] public string PanelSide="Auto";
 [DataMember] public bool WanderEnabled=false,WanderReturnHome=true;
 [DataMember] public int WanderIdleMinutes=5,WanderSpeed=40;
 [DataMember] public string WanderArea="Screen edges",WanderFrequency="Occasionally";
 [DataMember] public bool PetInitialized,PetAnimations=true;
 [DataMember] public int PetCompletions,PetHappiness=50;
 [DataMember] public string PetAccessory="None";
 [DataMember] public DateTime? PetLastGreet;
 [DataMember] public int WorkMinutes=25,ShortBreakMinutes=5,LongBreakMinutes=15,LongBreakEvery=4,WorkSessions;
 [DataMember] public double WorkSeconds;
 [DataMember] public string WorkTargetId;
 [DataMember] public DateTime? WorkDay;
 [DataMember] public double DailyWorkSeconds;
 [DataMember] public int DailyWorkSessions;
 [DataMember] public bool WorkQuiet=true,WorkCountdown=true;
 [DataMember] public bool BriefingEnabled,SpeechEnabled,SpeechReadDetails;
 [DataMember] public int BriefingMinute=AssistantRules.DefaultBriefingMinute;
 [DataMember] public DateTime? LastBriefing;
 [DataMember] public string NormalPhrase="",SoonPhrase="",OverduePhrase="",SpeechVoice="";
 [IgnoreDataMember] public bool WorkFocus;
 [OnDeserializing] void Defaults(StreamingContext context){ModularVersion=0;SmartModule=AdvancedModule=CalendarModule=InsightsModule=FocusModule=PetModule=CompanionModule=DailyBackup=true;QuietStart=1320;QuietEnd=420;RobotName="NOVA";Smart=true;Soon24=30;Soon3=15;Soon1=10;Soon15=5;Late=15;Interval=30;Duration=15;Enabled=true;Top=true;X=Y=-1;Skin="Pearl";PersonalityMode="Calm";RobotRenderer="Auto";RobotTracking=true;RobotSize=100;AnimateRobot=true;HoverReaction=true;InteractiveTouch=true;GreetingEnabled=GreetingSummary=RadialMenu=true;GreetingName="";SeasonMode="Auto";SeasonIntensity="Festive";SeasonParticles=true;BirthdayMonth=BirthdayDay=0;RobotSound=false;MonitorId="";MonitorX=MonitorY=1;SnapEdges=HideFullscreen=GlobalHotkeys=true;ClickThrough=false;SnapDistance=18;RobotOpacity=100;IdleOpacity=55;IdleDimSeconds=45;MiniLimit=6;MiniDismissMinutes=30;IdleDimming=DesktopTransitions=true;MiniExpanded=false;PanelSide="Auto";WanderEnabled=false;WanderReturnHome=true;WanderIdleMinutes=5;WanderSpeed=40;WanderArea="Screen edges";WanderFrequency="Occasionally";PetAnimations=true;PetHappiness=50;PetAccessory="None";WorkMinutes=25;ShortBreakMinutes=5;LongBreakMinutes=15;LongBreakEvery=4;WorkQuiet=WorkCountdown=true;BriefingMinute=AssistantRules.DefaultBriefingMinute;}
 public void Normalize(DateTime now){Modular.Normalize(this);UiAccent=ThemeRules.Normalize(UiAccent);Language=Language=="vi"?"vi":"en";Personality.Normalize(this);RobotRenderer=LivingRules.Normalize(RobotRenderer);DesktopRules.Normalize(this);WanderRules.Normalize(this);SeasonalRules.Normalize(this);GreetingName=GreetingRules.CleanName(GreetingName);if(Tasks==null)Tasks=new List<Mission>();Tasks.RemoveAll(x=>x==null);foreach(var t in Tasks)t.Normalize();Workspace.Normalize(this);Pet.Normalize(this);WorkRules.Normalize(this);AssistantRules.Normalize(this);Interval=Rules.Clamp(Interval);Duration=Math.Max(0,Math.Min(300,Duration));Soon24=Rules.Clamp(Soon24);Soon3=Rules.Clamp(Soon3);Soon1=Rules.Clamp(Soon1);Soon15=Rules.Clamp(Soon15);Late=Rules.Clamp(Late);if(Next==default(DateTime))Next=now.AddMinutes(Interval);if(FocusUntil<=now)FocusUntil=null;if(SnoozeUntil<=now)SnoozeUntil=null;}
}
public static class Rules {
 public static readonly string[] Priorities={"Low","Normal","High","Urgent"};
 public static readonly string[] Repeats={"None","Daily","Weekly","Monthly",WeekdaySchedule.MWF,WeekdaySchedule.TT};
 public static int Clamp(int value){return Math.Max(1,Math.Min(1440,value));}
 public static bool Focused(State s,DateTime now){return s.FocusUntil.HasValue&&s.FocusUntil.Value>now;}
 public static bool Snoozed(State s,DateTime now){return s.SnoozeUntil.HasValue&&s.SnoozeUntil.Value>now;}
 public static bool Suppressed(State s,DateTime now){return !s.Enabled||Focused(s,now)||Snoozed(s,now)||s.WorkFocus||Modular.Quiet(s,now);}
 public static int Priority(Mission t){return Array.IndexOf(Priorities,t.Priority);}
 public static DateTime SmartAt(State s,Mission t,DateTime now){
  if(!s.SmartModule||!s.Smart||!KnowledgeRules.ActivePending(s,t)||!t.Due.HasValue)return DateTime.MaxValue;
  var due=t.Due.Value;var left=(due-now).TotalMinutes;
  // Outside the 24-hour window, schedule the first boundary, not a periodic alert.
  if(left>1440)return SafeAdd(due,-1440);
  int lead,interval,nextLead;
  if(left>180){lead=1440;interval=s.Soon24;nextLead=180;}
  else if(left>60){lead=180;interval=s.Soon3;nextLead=60;}
  else if(left>15){lead=60;interval=s.Soon1;nextLead=15;}
  else if(left>0){lead=15;interval=s.Soon15;nextLead=0;}
  else{lead=0;interval=s.Late;nextLead=-1;}
  var start=SafeAdd(due,-lead);var candidate=t.LastAlert.HasValue&&t.LastAlert.Value>=start?SafeAdd(t.LastAlert.Value,Math.Min(s.Interval,interval)):start;
  if(candidate<start)candidate=start;
  // Crossing a new urgency band can trigger an alert even when the previous cadence was longer.
  if(nextLead>=0){var boundary=SafeAdd(due,-nextLead);if(boundary<candidate)candidate=boundary;}
  return candidate;
 }
 static DateTime SafeAdd(DateTime time,int minutes){try{return time.AddMinutes(minutes);}catch(ArgumentOutOfRangeException){return minutes<0?DateTime.MinValue:DateTime.MaxValue;}}
 public static DateTime NextAlert(State s,DateTime now){
  if(!s.Enabled)return DateTime.MaxValue;
  var next=s.Next;bool pending=false;foreach(var t in s.Tasks){if(!KnowledgeRules.ActivePending(s,t))continue;pending=true;var personal=Modular.PersonalAt(t,now);if(personal<next)next=personal;var smart=SmartAt(s,t,now);if(smart<next)next=smart;}if(!pending)return DateTime.MaxValue;
  if(Focused(s,now)&&s.FocusUntil.Value>next)next=s.FocusUntil.Value;
  if(Snoozed(s,now)&&s.SnoozeUntil.Value>next)next=s.SnoozeUntil.Value;return next;
 }
 public static void Acknowledge(State s,DateTime now){s.Next=now.AddMinutes(s.Interval);foreach(var t in s.Tasks.Where(x=>KnowledgeRules.ActivePending(s,x))){t.LastAlert=now;if(Modular.PersonalAt(t,now)<=now)t.PersonalAlerted=now;}}
 public static void ResetSchedule(State s,DateTime now){s.Next=now.AddMinutes(s.Interval);foreach(var t in s.Tasks.Where(x=>KnowledgeRules.ActivePending(s,x)))t.LastAlert=now;}
 public static DateTime? NextDue(Mission t,DateTime now){
  if(t.Repeat=="None"||!t.Due.HasValue)return null;
  var due=t.Due.Value;int every=Math.Max(1,Math.Min(365,t.RepeatEvery));var threshold=now>due?now:due;
  if(WeekdaySchedule.Pattern(t.Repeat))return WeekdaySchedule.Next(t.Repeat,due,threshold);
  try{
   if(t.Repeat=="Daily"||t.Repeat=="Weekly") {int days=every*(t.Repeat=="Weekly"?7:1);long count=(long)Math.Floor((threshold-due).TotalDays/days)+1;return due.AddDays(count*days);}
   if(t.Repeat=="Monthly") {int months=(threshold.Year-due.Year)*12+threshold.Month-due.Month;int count=Math.Max(1,months/every);int anchor=t.AnchorDay>=1&&t.AnchorDay<=31?t.AnchorDay:due.Day;while(true){var m=new DateTime(due.Year,due.Month,1).AddMonths(checked(count*every));var next=new DateTime(m.Year,m.Month,Math.Min(anchor,DateTime.DaysInMonth(m.Year,m.Month))).Add(due.TimeOfDay);if(next>threshold)return next;count++;}}
  }catch(ArgumentOutOfRangeException){}catch(OverflowException){}return null;
 }
 public static void Reopen(Mission t){t.Done=false;t.CompletedAt=null;t.DueAtCompletion=null;t.LastAlert=null;}
 public static Mission Complete(State s,Mission t,DateTime now){
  if(!KnowledgeRules.ActivePending(s,t)||WorkRules.Blocked(s,t))return null;if(s.PetModule)Pet.Normalize(s);t.Done=true;t.InProgress=false;t.ColumnId=null;t.CompletedAt=now;t.DueAtCompletion=t.Due;if(s.AdvancedModule)foreach(var sub in t.Subtasks)sub.Done=true;if(s.PetModule)Pet.Reward(s,t);
  if(!s.AdvancedModule||t.Repeat=="None"||!string.IsNullOrEmpty(t.NextOccurrenceId))return null;
  var due=NextDue(t,now);if(!due.HasValue)return null;
  var next=new Mission{BoardId=t.BoardId,KnowledgeKind=t.KnowledgeKind,WebLink=t.WebLink,CreatedAt=now,Title=t.Title,Notes=t.Notes,Due=due,Priority=t.Priority,Category=t.Category,Repeat=t.Repeat,RepeatEvery=t.RepeatEvery,AnchorDay=t.AnchorDay,Subtasks=t.Subtasks.Select(x=>x.Copy(true)).ToList()};next.Tags=new List<string>(t.Tags);next.Attachments=new List<string>(t.Attachments);next.Pinned=t.Pinned;next.PersonalRepeat=t.PersonalRepeat;if(WeekdaySchedule.Pattern(t.PersonalRepeat)&&t.PersonalReminder.HasValue){next.PersonalReminder=t.PersonalReminder;next.PersonalAlerted=now;}else if(t.PersonalReminder.HasValue&&t.Due.HasValue){try{next.PersonalReminder=due.Value+(t.PersonalReminder.Value-t.Due.Value);}catch(ArgumentOutOfRangeException){}}t.NextOccurrenceId=next.Id;s.Tasks.Add(next);return next;
 }
}
}
