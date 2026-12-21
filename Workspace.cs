using System;
using System.Linq;
using System.Collections.Generic;
using System.Runtime.Serialization;
namespace Nova {
[DataContract] public sealed class WorkflowColumn {
 [DataMember] public string Id,Name;
 public WorkflowColumn Copy(){return new WorkflowColumn{Id=Id,Name=Name};}
}
[DataContract] public sealed class TaskBoard {
 [DataMember] public string Id,Name;
 [DataMember] public List<WorkflowColumn> Columns=new List<WorkflowColumn>();
 public TaskBoard Copy(){return new TaskBoard{Id=Id,Name=Name,Columns=Columns.Select(x=>x.Copy()).ToList()};}
 public override string ToString(){return Name;}
}
public static class Workspace {
 public const string DefaultId="general";
 public const int MaxBoards=30,MaxCustomColumns=8;
 public static string Name(string value){return (value??"").Trim();}
 static bool ValidName(string value){return value.Length>0&&value.Length<=60&&!value.Any(char.IsControl);}
 static bool Reserved(string value){return new[]{SimpleRules.Todo,SimpleRules.Doing,SimpleRules.Done,"Cần làm","Đang làm","Hoàn thành"}.Contains(value,StringComparer.OrdinalIgnoreCase);}
 public static TaskBoard DefaultBoard(){return new TaskBoard{Id=DefaultId,Name="General"};}
 public static TaskBoard Find(State s,string id){return (s.Boards??new List<TaskBoard>()).FirstOrDefault(x=>x.Id==id);}
 public static TaskBoard Current(State s){return Find(s,s.SelectedBoardId)??Find(s,DefaultId);}
 public static void Normalize(State s){
  s.Boards=(s.Boards??new List<TaskBoard>()).Where(x=>x!=null&&!string.IsNullOrWhiteSpace(x.Id)).GroupBy(x=>x.Id,StringComparer.Ordinal).Select(g=>g.First()).ToList();
  if(Find(s,DefaultId)==null)s.Boards.Insert(0,DefaultBoard());
  foreach(var b in s.Boards){b.Name=Name(b.Name);if(!ValidName(b.Name))b.Name=b.Id==DefaultId?"General":"Untitled board";
   b.Columns=(b.Columns??new List<WorkflowColumn>()).Where(x=>x!=null&&!string.IsNullOrWhiteSpace(x.Id)&&x.Id.StartsWith("col-",StringComparison.Ordinal)&&ValidName(Name(x.Name))&&!Reserved(Name(x.Name))).GroupBy(x=>x.Id,StringComparer.Ordinal).Select(g=>g.First()).ToList();foreach(var col in b.Columns)col.Name=Name(col.Name);
  }
  s.SelectedBoardId=Current(s).Id;
  foreach(var t in s.Tasks.Concat(s.Templates))NormalizeTask(s,t);
 }
 public static void NormalizeTask(State s,Mission t){var b=Find(s,t.BoardId);if(b==null){b=Find(s,DefaultId);t.BoardId=DefaultId;t.ColumnId=null;}if(t.Done||!t.InProgress||!b.Columns.Any(x=>x.Id==t.ColumnId))t.ColumnId=null;}
 public static string Lane(State s,Mission t){var b=Find(s,t.BoardId);return !t.Done&&t.InProgress&&b!=null&&b.Columns.Any(x=>x.Id==t.ColumnId)?t.ColumnId:SimpleRules.Lane(t);}
 public static IEnumerable<WorkflowColumn> Lanes(TaskBoard b){yield return new WorkflowColumn{Id=SimpleRules.Todo,Name=SimpleRules.Todo};yield return new WorkflowColumn{Id=SimpleRules.Doing,Name=SimpleRules.Doing};foreach(var col in b.Columns)yield return col;yield return new WorkflowColumn{Id=SimpleRules.Done,Name=SimpleRules.Done};}
 public static bool IsActiveLane(TaskBoard b,string lane){return lane==SimpleRules.Doing||(b!=null&&b.Columns.Any(x=>x.Id==lane));}
 public static bool CanBoardName(State s,string name,string except=null){name=Name(name);return ValidName(name)&&!s.Boards.Any(x=>x.Id!=except&&string.Equals(x.Name,name,StringComparison.OrdinalIgnoreCase));}
 public static TaskBoard AddBoard(State s,string name){if(s.Boards.Count>=MaxBoards||!CanBoardName(s,name))return null;var b=new TaskBoard{Id="board-"+Guid.NewGuid().ToString("N"),Name=Name(name)};s.Boards.Add(b);return b;}
 public static bool RenameBoard(State s,TaskBoard b,string name){if(!s.Boards.Contains(b)||!CanBoardName(s,name,b.Id))return false;b.Name=Name(name);return true;}
 public static bool DeleteBoard(State s,TaskBoard b){if(b==null||b.Id==DefaultId||!s.Boards.Contains(b))return false;foreach(var t in s.Tasks.Concat(s.Templates).Where(t=>t.BoardId==b.Id)){t.BoardId=DefaultId;t.ColumnId=null;}s.Boards.Remove(b);if(s.SelectedBoardId==b.Id)s.SelectedBoardId=DefaultId;return true;}
 public static bool CanColumnName(TaskBoard b,string name,string except=null){name=Name(name);return ValidName(name)&&!Reserved(name)&&!b.Columns.Any(x=>x.Id!=except&&string.Equals(x.Name,name,StringComparison.OrdinalIgnoreCase));}
 public static WorkflowColumn AddColumn(TaskBoard b,string name){if(b.Columns.Count>=MaxCustomColumns||!CanColumnName(b,name))return null;var col=new WorkflowColumn{Id="col-"+Guid.NewGuid().ToString("N"),Name=Name(name)};b.Columns.Add(col);return col;}
 public static bool RenameColumn(TaskBoard b,WorkflowColumn col,string name){if(!b.Columns.Contains(col)||!CanColumnName(b,name,col.Id))return false;col.Name=Name(name);return true;}
 public static bool RemoveColumn(State s,TaskBoard b,WorkflowColumn col){if(!s.Boards.Contains(b)||!b.Columns.Remove(col))return false;foreach(var t in s.Tasks.Concat(s.Templates).Where(t=>t.BoardId==b.Id&&t.ColumnId==col.Id))t.ColumnId=null;return true;}
 public static bool ReorderColumn(TaskBoard b,WorkflowColumn col,int delta){int i=b.Columns.IndexOf(col),j=i+delta;if(i<0||j<0||j>=b.Columns.Count||Math.Abs(delta)!=1)return false;b.Columns.RemoveAt(i);b.Columns.Insert(j,col);return true;}
 public static bool Transfer(State s,Mission t,string boardId){if(t==null||!s.Tasks.Contains(t)||Find(s,boardId)==null||t.BoardId==boardId)return false;t.BoardId=boardId;t.ColumnId=null;return true;}
 public static bool Move(State s,Mission t,string lane,DateTime now){if(t!=null&&KnowledgeRules.IsArchivedCategory(s,t.Category))return false;if(t==null||!s.Tasks.Contains(t)||Lane(s,t)==lane)return false;var b=Find(s,t.BoardId)??Current(s);var target=Lanes(b).FirstOrDefault(x=>x.Id==lane);if(target==null)return false;if(t.Done&&!string.IsNullOrEmpty(t.NextOccurrenceId))return false;
  if(lane==SimpleRules.Done){var next=Rules.Complete(s,t,now);if(!t.Done)return false;t.ColumnId=null;Modular.Log(s,t,"Completed");if(next!=null)Modular.Log(s,next,"Recurring occurrence created");}
  else {if(t.Done)Rules.Reopen(t);t.InProgress=IsActiveLane(b,lane);t.ColumnId=t.InProgress&&lane!=SimpleRules.Doing?lane:null;t.Archived=false;Modular.Log(s,t,"Moved to "+target.Name);}return true;
 }
 public static string BoardName(State s,Mission t){return Find(s,t.BoardId)?.Name??"General";}
 public static string ColumnName(State s,Mission t){return (Find(s,t.BoardId)?.Columns.FirstOrDefault(x=>x.Id==Lane(s,t)))?.Name??SimpleRules.Lane(t);}
}
}
