using System;
using System.Linq;
using System.IO;
using Nova;
static class KnowledgeTests {
 public static int Run(){
  int count=0;Action<bool,string> check=(ok,label)=>{if(!ok)throw new Exception("FAIL: "+label);count++;Console.WriteLine("PASS: "+label);};
  var mon=new DateTime(2026,12,21);var sun=mon.AddDays(-1);var state=new State{Language="vi"};
  var learn=new Mission{Title="Learn Ethernet",Category="Bài cần học",InProgress=true,Due=mon.AddHours(17)};
  var read=new Mission{Title="Read docs",Category="Bài cần đọc",Done=true,CompletedAt=sun.AddHours(23),WebLink="https://example.com/docs"};
  var old=new Mission{Title="Legacy",Category="General",Done=true};var note=new Mission{Title="Legacy pending note",Category="Notes",Done=false};
  state.Tasks.AddRange(new[]{learn,read,old,note});KnowledgeRules.Ensure(state);
  check(state.Language=="en"&&state.KnowledgeSchema==1,"English migration and schema");
  check(KnowledgeRules.Defaults.All(x=>state.KnowledgeCategories.Contains(x))&&state.KnowledgeCategories.Contains("General"),"default and legacy categories retained");
  check(!learn.InProgress&&learn.KnowledgeKind==KnowledgeRules.Learning&&learn.Category=="Learning"&&!note.Done&&note.KnowledgeKind==KnowledgeRules.Task,"legacy pending tasks retained without silently completing notes");
  check(read.Done&&read.CompletedAt==sun.AddHours(23)&&old.Done&&!old.CompletedAt.HasValue,"legacy completion timestamps preserved");
  check(KnowledgeRules.WeekStart(sun)==mon.AddDays(-7)&&KnowledgeRules.WeekStart(mon)==mon,"Monday week boundary");
  check(KnowledgeRules.CompletedBetween(read,sun,mon)&&!KnowledgeRules.CompletedBetween(read,mon,mon.AddDays(1)),"daily reset filters records");
  check(!KnowledgeRules.CompletedBetween(read,mon,mon.AddDays(7))&&state.Tasks.Contains(read),"weekly reset never deletes old record");
  check(!KnowledgeRules.CompletedBetween(old,mon.AddYears(-1),mon.AddYears(1)),"unknown completion time never fabricated");
  check(KnowledgeRules.ValidLink("https://example.com")&&KnowledgeRules.ValidLink("http://example.com")&&!KnowledgeRules.ValidLink("file:///c:/test")&&!KnowledgeRules.ValidLink("javascript:alert(1)")&&!KnowledgeRules.ValidLink("missing-url"),"website scheme validation");
  check(KnowledgeRules.Match(read,"EXAMPLE.COM")&&KnowledgeRules.Match(learn,"ethernet")&&!KnowledgeRules.Match(learn,"xyz"),"history search title and link");
  check(KnowledgeRules.Dated(KnowledgeRules.Learning)&&KnowledgeRules.Dated(KnowledgeRules.Reading)&&!KnowledgeRules.Dated(KnowledgeRules.Notes),"required dates by item kind");
  var undo=new TaskUndo();undo.Record(state);KnowledgeRules.Rename(state,"Learning","Study");check(learn.Category=="Study"&&KnowledgeRules.CategoryKind(state,"Study")==KnowledgeRules.Learning,"renaming keeps learning type");
  check(undo.Apply(state,false)&&state.KnowledgeCategories.Contains("Learning")&&state.Tasks.Any(t=>t.Category=="Learning"),"undo restores category metadata");
  KnowledgeRules.Remove(state,"Reading");KnowledgeRules.Ensure(state);check(!state.KnowledgeCategories.Contains("Reading")&&state.Tasks.Any(t=>t.Category=="Uncategorized"&&t.KnowledgeKind==KnowledgeRules.Reading&&t.Done),"category removal preserves historical type");
  KnowledgeRules.Ensure(state);check(!state.KnowledgeCategories.Contains("Reading"),"migration idempotent; removed default not recreated");
  var issue=new Mission{Title="Fix problem",Category="Issues",KnowledgeKind=KnowledgeRules.Issues,SolutionKnowledge="Use a verified configuration",Due=mon.AddHours(17),Repeat="Daily"};
  state.Tasks.Add(issue);var successor=Rules.Complete(state,issue,mon.AddHours(12));check(successor!=null&&successor.KnowledgeKind==KnowledgeRules.Issues&&string.IsNullOrEmpty(successor.SolutionKnowledge),"recurring successor retains type but not old solution");
  check(KnowledgeRules.Match(issue,"verified configuration"),"solution is searchable");
  string file=Path.Combine(Path.GetTempPath(),"nova-knowledge-"+Guid.NewGuid().ToString("N")+".json");
  try{BackupData.Write(file,state);var restored=BackupData.Read(file,mon);KnowledgeRules.Ensure(restored);check(restored.KnowledgeCategories.Contains("Uncategorized")&&restored.Tasks.Any(t=>t.SolutionKnowledge==issue.SolutionKnowledge),"backup restores knowledge and categories");}
  finally{if(File.Exists(file))File.Delete(file);}
  // Dashboard metrics and stacked chart use the same dynamic category totals.
  var modular=new State();KnowledgeRules.Ensure(modular);
  modular.KnowledgeCategories.AddRange(new[]{"Work","Projects","Research"});
  var work=new Mission{Title="Work done",Category="Work",KnowledgeKind=KnowledgeRules.Task,Done=true,CompletedAt=mon.AddHours(8)};
  var pending=new Mission{Title="Work pending",Category="Work",KnowledgeKind=KnowledgeRules.Task};
  var archived=new Mission{Title="Archived completion",Category="Projects",Done=true,Archived=true,CompletedAt=mon.AddDays(6).AddHours(23)};
  var oldWork=new Mission{Title="Last week",Category="Work",Done=true,CompletedAt=sun.AddHours(23)};
  var nextWork=new Mission{Title="Next week",Category="Work",Done=true,CompletedAt=mon.AddDays(7)};
  var unknown=new Mission{Title="Unknown completion date",Category="Work",Done=true};
  var learning=new Mission{Title="Moved learning",Category="Learning",KnowledgeKind=KnowledgeRules.Learning,Done=true,CompletedAt=mon.AddDays(1)};
  modular.Tasks.AddRange(new[]{work,pending,archived,oldWork,nextWork,unknown,learning});
  var stats=KnowledgeRules.WeeklyProgress(modular,mon);
  check(stats.Single(x=>x.Category=="Work").Completed==1&&stats.Single(x=>x.Category=="Work").PendingNow==1,"custom categories count completed and pending");
  check(stats.Single(x=>x.Category=="Projects").Daily[6]==1,"archived completed records count on Sunday");
  check(stats.Single(x=>x.Category=="Research").Completed==0&&stats.Single(x=>x.Category=="Research").PendingNow==0,"empty custom category represented");
  check(stats.Sum(x=>x.Completed)==3&&stats.Sum(x=>x.Daily.Sum())==3&&stats.Sum(x=>x.PendingNow)==1,"chart and totals reconcile; exclude unknown and other weeks");
  check(KnowledgeRules.WeeklyProgress(modular,sun).Single(x=>x.Category=="Work").Completed==1,"previous week counts historical category records");
  KnowledgeRules.Rename(modular,"Work","Engineering");
  stats=KnowledgeRules.WeeklyProgress(modular,mon);check(!stats.Any(x=>x.Category=="Work")&&stats.Single(x=>x.Category=="Engineering").Completed==1&&stats.Single(x=>x.Category=="Engineering").PendingNow==1,"rename dynamically updates counts and legend");
  KnowledgeRules.Remove(modular,"Learning");KnowledgeRules.Remove(modular,"Reading");KnowledgeRules.Ensure(modular);
  stats=KnowledgeRules.WeeklyProgress(modular,mon);check(!stats.Any(x=>x.Category=="Learning"||x.Category=="Reading")&&stats.Single(x=>x.Category=="Uncategorized").Daily[1]==1&&learning.KnowledgeKind==KnowledgeRules.Learning,"deleted categories disappear while history counts under Uncategorized");
  check(stats.Sum(x=>x.Completed)==3,"category deletion preserves the completed total");
  KnowledgeRules.Remove(modular,"Projects");
  stats=KnowledgeRules.WeeklyProgress(modular,mon);check(!stats.Any(x=>x.Category=="Projects")&&stats.Single(x=>x.Category=="Uncategorized").Completed==2,"multiple deleted categories consolidate dynamically");
  // The companion checkbox uses this exact same move operation as the dashboard.
  var actions=new State();KnowledgeRules.Ensure(actions);var job=new Mission{Title="Complete from widget",Category="Work",KnowledgeKind=KnowledgeRules.Task};var fix=new Mission{Title="Resolve from widget",Category="Issues",KnowledgeKind=KnowledgeRules.Issues};var memo=new Mission{Title="Note",Category="Notes",KnowledgeKind=KnowledgeRules.Notes};
  actions.Tasks.AddRange(new[]{job,fix,memo});var actionUndo=new TaskUndo();actionUndo.Record(actions);
  check(KnowledgeRules.MoveItem(actions,job,SimpleRules.Done,mon.AddHours(9),null)&&job.Done&&job.CompletedAt==mon.AddHours(9),"shared checkbox action timestamps completion");
  check(!KnowledgeRules.MoveItem(actions,job,SimpleRules.Done,mon.AddHours(10),null),"duplicate completion ignored");
  int upcoming;check(!PerformanceRules.MiniTasks(actions.Tasks,3,out upcoming).Contains(job)&&upcoming==2,"completed item disappears from mini list");
  check(actionUndo.Apply(actions,false)&&!actions.Tasks.Single(t=>t.Title=="Complete from widget").Done,"shared completion remains undoable");
  fix=actions.Tasks.Single(t=>t.Title=="Resolve from widget");memo=actions.Tasks.Single(t=>t.Title=="Note");
  check(!KnowledgeRules.MoveItem(actions,fix,SimpleRules.Done,mon,null)&&!fix.Done,"issue must have solution before shared completion");
  check(KnowledgeRules.MoveItem(actions,fix,SimpleRules.Done,mon," verified fix ")&&fix.Done&&fix.SolutionKnowledge=="verified fix","shared issue completion persists trimmed solution");
  check(!KnowledgeRules.MoveItem(actions,memo,SimpleRules.Done,mon,null)&&!memo.Done,"saved notes are non-actionable");
  var random=new Random(1);var dialogue=new DialogueSchedule();check(dialogue.Take(DialogueEvent.Hover,0,random,false,false,2)!=null&&dialogue.Take(DialogueEvent.Hover,60,random,false,false,2)==null&&dialogue.Take(DialogueEvent.Hover,120,random,false,false,2)!=null,"rare dialogue doubles cooldown");
  return count;
 }
}
