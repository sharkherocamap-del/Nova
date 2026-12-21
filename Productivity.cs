using System;
using System.Collections.Generic;
using System.Linq;
using System.Globalization;
using System.IO;
using System.Text;
using System.Xml;
using System.Runtime.Serialization.Json;

namespace Nova {
public sealed class DaySummary {
 public int Created, Completed, Due, PendingDue, Overdue, OnTime, Late, NoDeadline, UnknownCompletion;
}
public static class Productivity {
 public static bool OnDay(DateTime? value,DateTime day){return value.HasValue&&value.Value.Date==day.Date;}
 public static bool InRange(DateTime? value,DateTime? start,DateTime end){return value.HasValue&&(!start.HasValue||value.Value.Date>=start.Value.Date)&&value.Value.Date<=end.Date;}
 public static string Outcome(Mission t){if(!t.Done)return "Pending";if(!t.CompletedAt.HasValue)return "Unknown";if(!t.DueAtCompletion.HasValue)return "No deadline";return t.CompletedAt.Value<=t.DueAtCompletion.Value?"On time":"Late";}
 public static DaySummary Summary(IEnumerable<Mission> tasks,DateTime day,DateTime now){var a=tasks.ToList();var result=new DaySummary();result.Created=a.Count(t=>OnDay(t.CreatedAt,day));result.Completed=a.Count(t=>t.Done&&OnDay(t.CompletedAt,day));result.Due=a.Count(t=>OnDay(t.Due,day));result.PendingDue=a.Count(t=>!t.Done&&OnDay(t.Due,day));result.Overdue=a.Count(t=>!t.Done&&t.Due.HasValue&&t.Due.Value<=now);return result;}
 public static DaySummary Period(IEnumerable<Mission> tasks,DateTime? start,DateTime end){var a=tasks.ToList();var done=a.Where(t=>t.Done&&InRange(t.CompletedAt,start,end)).ToList();return new DaySummary{Created=a.Count(t=>InRange(t.CreatedAt,start,end)),Completed=done.Count,OnTime=done.Count(t=>Outcome(t)=="On time"),Late=done.Count(t=>Outcome(t)=="Late"),NoDeadline=done.Count(t=>Outcome(t)=="No deadline"),UnknownCompletion=a.Count(t=>t.Done&&!t.CompletedAt.HasValue)};}
 public static IEnumerable<Mission> History(IEnumerable<Mission> tasks,DateTime? start,DateTime end,bool includeUnknown){return tasks.Where(t=>t.Done&&(InRange(t.CompletedAt,start,end)||(includeUnknown&&!t.CompletedAt.HasValue))).OrderByDescending(t=>t.CompletedAt).ThenBy(t=>t.Title);}
 public static string Stamp(DateTime? value){return value.HasValue?value.Value.ToString("yyyy-MM-dd HH:mm:ss",CultureInfo.InvariantCulture):"";}
 public static string CsvCell(string value){value=value??"";string trimmed=value.TrimStart();if((trimmed.Length>0&&"=+-@".IndexOf(trimmed[0])>=0)||value.StartsWith("\t")||value.StartsWith("\r")||value.StartsWith("\n"))value="'"+value;return "\""+value.Replace("\"","\"\"")+"\"";}
 public static void WriteCsv(TextWriter writer,IEnumerable<Mission> tasks,State state=null){writer.WriteLine("Id,Task,Category,Priority,Status,Created local,Due local,Completed local,Deadline at completion local,Outcome,Repeat,Repeat every,Subtasks done,Subtasks total,Notes,Tracked seconds,Focus sessions,Kanban in progress,Prerequisite IDs,Pinned,Archived,Tags,Attachments,Individual reminder local,Board,Workflow column,Item type,Website URL,Solution knowledge");foreach(var t in tasks){writer.WriteLine(string.Join(",",new[]{t.Id,t.Title,t.Category,t.Priority,t.Done?"Completed":"Pending",Stamp(t.CreatedAt),Stamp(t.Due),Stamp(t.CompletedAt),Stamp(t.DueAtCompletion),Outcome(t),t.Repeat,t.RepeatEvery.ToString(CultureInfo.InvariantCulture),t.Subtasks.Count(x=>x.Done).ToString(CultureInfo.InvariantCulture),t.Subtasks.Count.ToString(CultureInfo.InvariantCulture),t.Notes,t.TrackedSeconds.ToString("0.###",CultureInfo.InvariantCulture),t.WorkSessions.ToString(CultureInfo.InvariantCulture),t.InProgress?"Yes":"No",string.Join(";",t.DependsOn??new List<string>()),t.Pinned?"Yes":"No",t.Archived?"Yes":"No",string.Join(";",t.Tags??new List<string>()),string.Join(";",t.Attachments??new List<string>()),Stamp(t.PersonalReminder),state==null?(t.BoardId??Workspace.DefaultId):Workspace.BoardName(state,t),state==null?(t.ColumnId??SimpleRules.Lane(t)):Workspace.ColumnName(state,t),t.KnowledgeKind,t.WebLink,t.SolutionKnowledge}.Select(CsvCell)));}}
}
public static class BackupData {
 public const int MaxBytes=32*1024*1024;
 // Check the JSON shape before deserializing, so an unrelated object cannot silently replace all tasks.
 public static State Read(string path,DateTime now){
  byte[] bytes;using(var f=File.OpenRead(path)){if(f.Length==0||f.Length>MaxBytes)throw new InvalidDataException("Backup must be between 1 byte and 32 MB.");bytes=new byte[(int)f.Length];int offset=0;while(offset<bytes.Length){int n=f.Read(bytes,offset,bytes.Length-offset);if(n==0)throw new EndOfStreamException();offset+=n;}}
  // Validate and deserialize the same snapshot, not two separate file reads.
  using(var r=JsonReaderWriterFactory.CreateJsonReader(bytes,new XmlDictionaryReaderQuotas{MaxDepth=64,MaxArrayLength=MaxBytes,MaxStringContentLength=MaxBytes,MaxBytesPerRead=4096,MaxNameTableCharCount=16384})){var doc=new XmlDocument{XmlResolver=null};doc.Load(r);var root=doc.DocumentElement;if(root==null||root.GetAttribute("type")!="object")throw new InvalidDataException("Expected a NOVA JSON object.");var nodes=root.SelectNodes("Tasks");if(nodes==null||nodes.Count!=1||((XmlElement)nodes[0]).GetAttribute("type")!="array")throw new InvalidDataException("Backup does not contain a task array.");foreach(XmlNode item in nodes[0].ChildNodes){var e=item as XmlElement;if(e==null||e.GetAttribute("type")!="object"||e.SelectSingleNode("Title")==null)throw new InvalidDataException("Invalid task entry.");}}
  using(var f=new MemoryStream(bytes,false)){var s=(State)new DataContractJsonSerializer(typeof(State)).ReadObject(f);if(s==null||s.Tasks==null)throw new InvalidDataException("Invalid NOVA backup.");s.Normalize(now);if(s.Tasks.GroupBy(t=>t.Id,StringComparer.Ordinal).Any(g=>g.Count()>1))throw new InvalidDataException("Backup contains duplicate task IDs.");if(double.IsNaN(s.X)||double.IsInfinity(s.X)||double.IsNaN(s.Y)||double.IsInfinity(s.Y))throw new InvalidDataException("Invalid robot position.");return s;}
 }
 public static void AtomicWrite(string path,Action<Stream> write){string full=Path.GetFullPath(path);string tmp=full+"."+Guid.NewGuid().ToString("N")+".tmp";try{using(var f=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){write(f);f.Flush(true);}if(File.Exists(full))File.Replace(tmp,full,null);else File.Move(tmp,full);}finally{try{if(File.Exists(tmp))File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}}
 public static void Write(string path,State state){AtomicWrite(path,f=>{new DataContractJsonSerializer(typeof(State)).WriteObject(f,state);if(f.Length>MaxBytes)throw new InvalidDataException("Backup exceeds the 32 MB recovery limit.");});}
 public static void ExportCsv(string path,IEnumerable<Mission> tasks,State state=null){AtomicWrite(path,f=>{using(var w=new StreamWriter(f,new UTF8Encoding(true),4096,true)){Productivity.WriteCsv(w,tasks,state);w.Flush();}});}
}
}
