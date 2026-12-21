using System;
using System.Collections.Generic;
using System.Linq;
namespace Nova {
 public static class KnowledgeRules {
  public const string Learning="Learning",Reading="Reading",Issues="Issues",Notes="Notes",Task="Task",Uncategorized="Uncategorized";
  public static readonly string[] Defaults={Learning,Reading,Issues,Notes};
  public static string Kind(string category){
   switch((category??"").Trim().ToLowerInvariant()){
    case "learning":case "bài cần học":return Learning;
    case "reading":case "bài cần đọc":return Reading;
    case "issues":case "vấn đề cần giải quyết":return Issues;
    case "notes":case "ghi chú":return Notes;
    default:return Task;
   }
  }
  public static string CategoryKind(State s,string category){string k;return s.KnowledgeCategoryKinds!=null&&s.KnowledgeCategoryKinds.TryGetValue(category??"",out k)?k:Kind(category);}
  public static bool IsArchivedCategory(State s,string category){return s.ArchivedKnowledgeCategories!=null&&s.ArchivedKnowledgeCategories.Contains(category??"",StringComparer.OrdinalIgnoreCase);}
  public static bool ActivePending(State s,Mission task){return !task.Done&&!task.Archived&&!IsArchivedCategory(s,task.Category);}
  public static IEnumerable<string> AllCategories(State s){return (s.KnowledgeCategories??new List<string>()).Concat(s.ArchivedKnowledgeCategories??new List<string>()).Distinct(StringComparer.OrdinalIgnoreCase);}
  public static string CategoryLabel(State s,string category){return category+(IsArchivedCategory(s,category)?" (archived)":"");}
  public static bool Dated(string kind){return kind==Learning||kind==Reading;}
  public static bool ValidLink(string s){Uri u;return Uri.TryCreate(s,UriKind.Absolute,out u)&&(u.Scheme==Uri.UriSchemeHttp||u.Scheme==Uri.UriSchemeHttps)&&!string.IsNullOrWhiteSpace(u.Host);}
  public static void Ensure(State s){
   bool migrate=s.KnowledgeSchema<1;
   if(s.KnowledgeCategoryKinds==null)s.KnowledgeCategoryKinds=new Dictionary<string,string>();
   s.KnowledgeCategories=(s.KnowledgeCategories??new List<string>()).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
   s.ArchivedKnowledgeCategories=Modular.Clean(s.ArchivedKnowledgeCategories);
   s.KnowledgeCategories.RemoveAll(x=>IsArchivedCategory(s,x));
   if(migrate){s.KnowledgeCategories.InsertRange(0,Defaults.Where(x=>!AllCategories(s).Contains(x,StringComparer.OrdinalIgnoreCase)));s.KnowledgeSchema=1;}
   foreach(var t in s.Tasks.Concat(s.Templates)){
    if(migrate){var k=Kind(t.Category);if(k!=Task)t.Category=k;}
    if(string.IsNullOrWhiteSpace(t.Category))t.Category=Uncategorized;
    if(!Defaults.Contains(t.KnowledgeKind)&&t.KnowledgeKind!=Task){var k=Kind(t.Category);t.KnowledgeKind=k==Notes&&!t.Done?Task:k;}
    if(migrate){t.InProgress=false;t.ColumnId=null;}
    var existing=AllCategories(s).FirstOrDefault(x=>string.Equals(x,t.Category,StringComparison.OrdinalIgnoreCase));
    if(existing==null)s.KnowledgeCategories.Add(t.Category);else t.Category=existing;
   }
   foreach(var cat in AllCategories(s))if(!s.KnowledgeCategoryKinds.ContainsKey(cat))s.KnowledgeCategoryKinds[cat]=Kind(cat);
   s.Language="en";
   if(!new[]{"Off","Rare","Normal","Frequent"}.Contains(s.DialogueFrequency))s.DialogueFrequency="Normal";
  }
  public static DateTime WeekStart(DateTime day){return day.Date.AddDays(-((int)day.DayOfWeek+6)%7);}
  public static bool CompletedBetween(Mission t,DateTime start,DateTime end){return t.Done&&t.CompletedAt.HasValue&&t.CompletedAt.Value.Date>=start.Date&&t.CompletedAt.Value.Date<end.Date;}
  // A read-only view model for the two global columns. Each row is one active category.
  public sealed class TodoCategoryRow {
   public readonly string Category;public readonly int ColorIndex;public readonly Mission[] Pending,Completed;
   internal TodoCategoryRow(string category,int colorIndex,Mission[] pending,Mission[] completed){Category=category;ColorIndex=colorIndex;Pending=pending;Completed=completed;}
  }
  public sealed class TodoBoardView {
   public readonly int PendingCount,CompletedCount;public readonly TodoCategoryRow[] Rows;
   internal TodoBoardView(int pending,int completed,TodoCategoryRow[] rows){PendingCount=pending;CompletedCount=completed;Rows=rows;}
  }
  public static TodoBoardView TodoBoard(State s,DateTime day,string search){
   var pending=s.Tasks.Where(t=>ActivePending(s,t)).ToArray();
   var completed=s.Tasks.Where(t=>!IsArchivedCategory(s,t.Category)&&CompletedBetween(t,day,day.AddDays(1))).ToArray();
   var left=pending.Where(t=>Match(t,search)).ToLookup(t=>t.Category,StringComparer.OrdinalIgnoreCase);
   var right=completed.Where(t=>Match(t,search)).ToLookup(t=>t.Category,StringComparer.OrdinalIgnoreCase);
   var rows=s.KnowledgeCategories.Select((category,index)=>new TodoCategoryRow(category,index,
    left[category].OrderByDescending(t=>t.Pinned).ThenBy(t=>t.Due??DateTime.MaxValue).ThenByDescending(t=>t.CreatedAt).ToArray(),
    right[category].OrderByDescending(t=>t.CompletedAt??DateTime.MinValue).ThenByDescending(t=>t.CreatedAt).ToArray()))
    .Where(row=>string.IsNullOrWhiteSpace(search)||row.Pending.Length+row.Completed.Length>0).ToArray();
   return new TodoBoardView(pending.Length,completed.Length,rows);
  }
  // Analytics are grouped by the actual category, not the item's behavioral kind.
  public sealed class CategoryProgress {
   public readonly string Category;
   public readonly int[] Daily=new int[7];
   public int PendingNow {get;internal set;}
   public int Completed {get{return Daily.Sum();}}
   internal CategoryProgress(string category){Category=category;}
  }
  public static CategoryProgress[] WeeklyProgress(State s,DateTime week){
   week=WeekStart(week);var end=week.AddDays(7);
   var result=new List<CategoryProgress>();var byCategory=new Dictionary<string,CategoryProgress>(StringComparer.OrdinalIgnoreCase);
   Func<string,CategoryProgress> get=category=>{
    string key=string.IsNullOrWhiteSpace(category)?Uncategorized:category.Trim();CategoryProgress row;
    if(!byCategory.TryGetValue(key,out row)){row=new CategoryProgress(key);byCategory.Add(key,row);result.Add(row);}
    return row;
   };
   foreach(var category in s.KnowledgeCategories??new List<string>())if(!string.IsNullOrWhiteSpace(category))get(category);
   foreach(var task in s.Tasks){
    if(ActivePending(s,task))get(task.Category).PendingNow++;
    else if(CompletedBetween(task,week,end))get(task.Category).Daily[(task.CompletedAt.Value.Date-week).Days]++;
   }
   return result.ToArray();
  }
  public static string MoveProblem(State s,Mission t,string lane){
   if(t==null||!s.Tasks.Contains(t)||t.Done==(lane==SimpleRules.Done))return "This item is no longer available for that action.";
   if(IsArchivedCategory(s,t.Category))return "Restore this archived category first.";
   if(t.KnowledgeKind==Notes)return "Saved notes are not actionable tasks. Edit the note instead.";
   if(t.Done&&!string.IsNullOrEmpty(t.NextOccurrenceId))return "A recurring successor exists. Use Ctrl+Z to undo the original completion.";
   if(!t.Done&&WorkRules.Blocked(s,t))return "Complete the linked prerequisites first.";
   return null;
  }
  public static bool MoveItem(State s,Mission t,string lane,DateTime now,string solution){
   if(MoveProblem(s,t,lane)!=null)return false;
   if(lane==SimpleRules.Done&&t.KnowledgeKind==Issues&&string.IsNullOrWhiteSpace(solution))return false;
   if(!Modular.Move(s,t,lane,now))return false;
   if(lane==SimpleRules.Done&&t.KnowledgeKind==Issues)t.SolutionKnowledge=solution.Trim();
   return true;
  }
  public static bool Match(Mission t,string search){if(string.IsNullOrWhiteSpace(search))return true;return new[]{t.Title,t.Notes,t.Category,t.WebLink,t.SolutionKnowledge,string.Join(" ",t.Tags??new List<string>())}.Any(x=>x!=null&&x.IndexOf(search.Trim(),StringComparison.OrdinalIgnoreCase)>=0);}
  public static bool ValidCategory(State s,string name,string except=null){return !string.IsNullOrWhiteSpace(name)&&name.Trim().Length<=60&&!AllCategories(s).Any(x=>!string.Equals(x,except,StringComparison.OrdinalIgnoreCase)&&string.Equals(x,name.Trim(),StringComparison.OrdinalIgnoreCase));}
  public static void Rename(State s,string old,string name){if(!ValidCategory(s,name,old))throw new ArgumentException("Choose a unique category name.");int i=s.KnowledgeCategories.IndexOf(old);if(i<0)return;name=name.Trim();var kind=CategoryKind(s,old);s.KnowledgeCategoryKinds.Remove(old);s.KnowledgeCategoryKinds[name]=kind;s.KnowledgeCategories[i]=name;foreach(var t in s.Tasks.Concat(s.Templates).Where(x=>x.Category==old))t.Category=name;}
  public static void Remove(State s,string name){
   if(!s.KnowledgeCategories.Remove(name))return;
   if(s.ArchivedKnowledgeCategories==null)s.ArchivedKnowledgeCategories=new List<string>();
   if(!IsArchivedCategory(s,name))s.ArchivedKnowledgeCategories.Add(name);
  }
  public static bool RestoreCategory(State s,string name){
   if(!IsArchivedCategory(s,name))return false;
   string original=s.ArchivedKnowledgeCategories.First(x=>string.Equals(x,name,StringComparison.OrdinalIgnoreCase));
   s.ArchivedKnowledgeCategories.Remove(original);
   if(!s.KnowledgeCategories.Contains(original,StringComparer.OrdinalIgnoreCase))s.KnowledgeCategories.Add(original);
   return true;
  }
 }
}
