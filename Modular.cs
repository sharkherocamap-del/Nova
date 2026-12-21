using System;
using System.Linq;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
namespace Nova {
[DataContract] public class ActivityEntry {
 [DataMember] public DateTime At;
 [DataMember] public string TaskId,Title,Action;
}
public static class Modular {
 public static List<string> Clean(List<string> a){return (a??new List<string>()).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();}
 public static void Normalize(State s){if(s.ModularVersion<22){s.ModularVersion=22;s.SmartModule=s.AdvancedModule=s.CalendarModule=s.InsightsModule=s.FocusModule=s.PetModule=s.CompanionModule=true;s.Smart=true;s.PetAnimations=true;s.WorkCountdown=true;s.DailyBackup=true;}s.SpeechEnabled=false;s.RobotName=string.IsNullOrWhiteSpace(s.RobotName)?"NOVA":s.RobotName.Trim();if(s.RobotName.Length>30)s.RobotName=s.RobotName.Substring(0,30);s.QuietStart=Math.Max(0,Math.Min(1439,s.QuietStart));s.QuietEnd=Math.Max(0,Math.Min(1439,s.QuietEnd));s.Templates=(s.Templates??new List<Mission>()).Where(x=>x!=null).ToList();foreach(var t in s.Templates){string repeat=t.Repeat;t.Normalize();if(Rules.Repeats.Contains(repeat))t.Repeat=repeat;}s.Activity=(s.Activity??new List<ActivityEntry>()).Where(x=>x!=null).ToList();}
 public static bool Quiet(State s,DateTime now){if(!s.QuietHours||s.QuietStart==s.QuietEnd)return false;int n=now.Hour*60+now.Minute;return s.QuietStart<s.QuietEnd?n>=s.QuietStart&&n<s.QuietEnd:n>=s.QuietStart||n<s.QuietEnd;}
 public static DateTime PersonalAt(Mission t){return PersonalAt(t,DateTime.Now);}
 public static DateTime PersonalAt(Mission t,DateTime now){return WeekdaySchedule.PersonalAt(t,now);}
 public static bool Today(Mission t,DateTime now){return t.Done?t.CompletedAt.HasValue&&t.CompletedAt.Value.Date==now.Date:t.Due.HasValue&&t.Due.Value.Date<=now.Date;}
 public static void Log(State s,Mission t,string action){s.Activity.Add(new ActivityEntry{At=DateTime.Now,TaskId=t?.Id,Title=t?.Title??"Workspace",Action=action});if(s.Activity.Count>5000)s.Activity.RemoveRange(0,s.Activity.Count-5000);}
 public static Mission Clone(Mission t){using(var m=new MemoryStream()){var z=new DataContractJsonSerializer(typeof(Mission));z.WriteObject(m,t);m.Position=0;var copy=(Mission)z.ReadObject(m);return copy;}}
 public static Mission Template(Mission t){var x=Clone(t);x.Id=Guid.NewGuid().ToString();x.Done=x.InProgress=x.Archived=x.PetCredited=false;x.CreatedAt=x.CompletedAt=x.DueAtCompletion=x.Due=x.LastAlert=x.PersonalReminder=x.PersonalAlerted=null;x.PersonalRepeat=WeekdaySchedule.Once;x.NextOccurrenceId=null;x.ColumnId=null;x.SolutionKnowledge=null;x.TrackedSeconds=0;x.WorkSessions=0;x.DependsOn.Clear();foreach(var sub in x.Subtasks)sub.Done=false;return x;}
 public static bool Move(State s,Mission t,string lane,DateTime now){return Workspace.Move(s,t,lane,now);}
 public static void Reschedule(Mission t,DateTime due){if(!WeekdaySchedule.Pattern(t.PersonalRepeat)&&t.PersonalReminder.HasValue&&t.Due.HasValue){try{t.PersonalReminder=due+(t.PersonalReminder.Value-t.Due.Value);}catch(ArgumentOutOfRangeException){t.PersonalReminder=null;}}t.Due=due;t.AnchorDay=due.Day;t.LastAlert=null;if(!WeekdaySchedule.Pattern(t.PersonalRepeat))t.PersonalAlerted=null;}
 public static string MiniText(State s){var list=s.Tasks.Where(t=>KnowledgeRules.ActivePending(s,t)).OrderByDescending(t=>t.Pinned).ThenBy(t=>t.Due??DateTime.MaxValue).Take(3).ToList();return list.Count==0?"All caught up!":"Upcoming tasks · "+s.RobotName+"\n"+string.Join("\n",list.Select(t=>"• "+AssistantRules.ShortTitle(t.Title)+(t.Due.HasValue?" · "+t.Due.Value.ToString("dd MMM HH:mm"):"")));}
}
public sealed class TaskUndo {
 class Snapshot {public List<Mission> Tasks;public List<Mission> Templates;public List<TaskBoard> Boards;public List<string> Categories,ArchivedCategories;public Dictionary<string,string> CategoryKinds;public int Count,Happiness;public Snapshot(State s){Tasks=s.Tasks.Select(Modular.Clone).ToList();Templates=s.Templates.Select(Modular.Clone).ToList();Boards=s.Boards.Select(x=>x.Copy()).ToList();Categories=new List<string>(s.KnowledgeCategories??new List<string>());ArchivedCategories=new List<string>(s.ArchivedKnowledgeCategories??new List<string>());CategoryKinds=new Dictionary<string,string>(s.KnowledgeCategoryKinds??new Dictionary<string,string>());Count=s.PetCompletions;Happiness=s.PetHappiness;}public void Apply(State s){var times=s.Tasks.ToDictionary(t=>t.Id,t=>t);foreach(var t in Tasks){Mission live;if(times.TryGetValue(t.Id,out live)){t.TrackedSeconds=Math.Max(t.TrackedSeconds,live.TrackedSeconds);t.WorkSessions=Math.Max(t.WorkSessions,live.WorkSessions);}}s.Tasks=Tasks;s.Templates=Templates;s.Boards=Boards;s.KnowledgeCategories=Categories;s.ArchivedKnowledgeCategories=ArchivedCategories;s.KnowledgeCategoryKinds=CategoryKinds;Workspace.Normalize(s);s.PetCompletions=Count;s.PetHappiness=Happiness;Pet.Normalize(s);}}
 readonly List<Snapshot> undo=new List<Snapshot>(),redo=new List<Snapshot>();
 public bool CanUndo{get{return undo.Count>0;}}public bool CanRedo{get{return redo.Count>0;}}
 public void Record(State s){undo.Add(new Snapshot(s));if(undo.Count>20)undo.RemoveAt(0);redo.Clear();}
 public bool Apply(State s,bool forward){var from=forward?redo:undo;var to=forward?undo:redo;if(from.Count==0)return false;to.Add(new Snapshot(s));var last=from[from.Count-1];from.RemoveAt(from.Count-1);last.Apply(s);Modular.Log(s,null,forward?"Redo":"Undo");return true;}
 public void Clear(){undo.Clear();redo.Clear();}
}
}
