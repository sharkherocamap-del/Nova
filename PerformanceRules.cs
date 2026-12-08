using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
namespace Nova {
 public static class PerformanceRules {
  // Length-prefix fields so user-entered separators cannot collide.
  public static string Key(params object[] fields){var b=new StringBuilder();foreach(var f in fields){string s=f==null?null:Convert.ToString(f,CultureInfo.InvariantCulture);if(s==null)b.Append("-1:");else b.Append(s.Length).Append(':').Append(s);}return b.ToString();}
  public static string CardKey(State s,Mission t,DateTime now){return Key(t.Title,t.Notes,t.Pinned,t.Done,t.InProgress,t.Due?.Ticks,SimpleRules.Overdue(t,now),s.AdvancedModule,s.FocusModule,s.AdvancedModule?t.Priority:null,s.AdvancedModule?t.Category:null,s.AdvancedModule?string.Join(", ",t.Tags):null,s.AdvancedModule?t.Repeat:null,s.AdvancedModule?t.Subtasks.Count:0,s.AdvancedModule?t.Subtasks.Count(x=>x.Done):0,t.Attachments.Count,s.FocusModule?WorkRules.Format(t.TrackedSeconds):null);}
  public static DateTime NextDeadline(IEnumerable<Mission> tasks,DateTime now){var next=DateTime.MaxValue;foreach(var t in tasks)if(!t.Done&&t.Due.HasValue&&t.Due.Value>now&&t.Due.Value<next)next=t.Due.Value;return next;}
  public static bool RefreshDue(DateTime last,DateTime next,DateTime now){return now<last||now.Date!=last.Date||now>=next;}
  static int Compare(Mission a,Mission b){int c=b.Pinned.CompareTo(a.Pinned);if(c!=0)return c;c=(a.Due??DateTime.MaxValue).CompareTo(b.Due??DateTime.MaxValue);return c!=0?c:Comparer<string>.Default.Compare(a.Id,b.Id);}
  // Bounded top-K, same ordering as the old stable LINQ sort; no full-list allocation.
  public static List<Mission> MiniTasks(IEnumerable<Mission> tasks,int limit,out int count){limit=Math.Max(0,Math.Min(12,limit));var result=new List<Mission>(limit);count=0;foreach(var t in tasks){if(t.Done||t.Archived)continue;count++;if(limit==0)continue;int i=result.Count;while(i>0&&Compare(t,result[i-1])<0)i--;if(i>=limit)continue;if(result.Count==limit)result.RemoveAt(limit-1);result.Insert(i,t);}return result;}
 }
}
