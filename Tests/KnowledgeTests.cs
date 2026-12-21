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
  var random=new Random(1);var dialogue=new DialogueSchedule();check(dialogue.Take(DialogueEvent.Hover,0,random,false,false,2)!=null&&dialogue.Take(DialogueEvent.Hover,60,random,false,false,2)==null&&dialogue.Take(DialogueEvent.Hover,120,random,false,false,2)!=null,"rare dialogue doubles cooldown");
  return count;
 }
}
