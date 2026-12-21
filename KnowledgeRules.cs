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
  public static bool Dated(string kind){return kind==Learning||kind==Reading;}
  public static bool ValidLink(string s){Uri u;return Uri.TryCreate(s,UriKind.Absolute,out u)&&(u.Scheme==Uri.UriSchemeHttp||u.Scheme==Uri.UriSchemeHttps)&&!string.IsNullOrWhiteSpace(u.Host);}
  public static void Ensure(State s){
   bool migrate=s.KnowledgeSchema<1;
   if(s.KnowledgeCategoryKinds==null)s.KnowledgeCategoryKinds=new Dictionary<string,string>();
   s.KnowledgeCategories=(s.KnowledgeCategories??new List<string>()).Where(x=>!string.IsNullOrWhiteSpace(x)).Select(x=>x.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList();
   if(migrate){s.KnowledgeCategories.InsertRange(0,Defaults.Where(x=>!s.KnowledgeCategories.Contains(x,StringComparer.OrdinalIgnoreCase)));s.KnowledgeSchema=1;}
   foreach(var t in s.Tasks.Concat(s.Templates)){
    if(migrate){var k=Kind(t.Category);if(k!=Task)t.Category=k;}
    if(string.IsNullOrWhiteSpace(t.Category))t.Category=Uncategorized;
    if(!Defaults.Contains(t.KnowledgeKind)&&t.KnowledgeKind!=Task){var k=Kind(t.Category);t.KnowledgeKind=k==Notes&&!t.Done?Task:k;}
    if(migrate){t.InProgress=false;t.ColumnId=null;}
    var existing=s.KnowledgeCategories.FirstOrDefault(x=>string.Equals(x,t.Category,StringComparison.OrdinalIgnoreCase));
    if(existing==null)s.KnowledgeCategories.Add(t.Category);else t.Category=existing;
   }
   if(s.KnowledgeCategories.Count==0)s.KnowledgeCategories.Add(Uncategorized);
   foreach(var cat in s.KnowledgeCategories)if(!s.KnowledgeCategoryKinds.ContainsKey(cat))s.KnowledgeCategoryKinds[cat]=Kind(cat);
   s.Language="en";
   if(!new[]{"Off","Rare","Normal","Frequent"}.Contains(s.DialogueFrequency))s.DialogueFrequency="Normal";
  }
  public static DateTime WeekStart(DateTime day){return day.Date.AddDays(-((int)day.DayOfWeek+6)%7);}
  public static bool CompletedBetween(Mission t,DateTime start,DateTime end){return t.Done&&t.CompletedAt.HasValue&&t.CompletedAt.Value.Date>=start.Date&&t.CompletedAt.Value.Date<end.Date;}
  public static bool Match(Mission t,string search){if(string.IsNullOrWhiteSpace(search))return true;return new[]{t.Title,t.Notes,t.Category,t.WebLink,t.SolutionKnowledge,string.Join(" ",t.Tags??new List<string>())}.Any(x=>x!=null&&x.IndexOf(search.Trim(),StringComparison.OrdinalIgnoreCase)>=0);}
  public static bool ValidCategory(State s,string name,string except=null){return !string.IsNullOrWhiteSpace(name)&&name.Trim().Length<=60&&!s.KnowledgeCategories.Any(x=>!string.Equals(x,except,StringComparison.OrdinalIgnoreCase)&&string.Equals(x,name.Trim(),StringComparison.OrdinalIgnoreCase));}
  public static void Rename(State s,string old,string name){if(!ValidCategory(s,name,old))throw new ArgumentException("Choose a unique category name.");int i=s.KnowledgeCategories.IndexOf(old);if(i<0)return;name=name.Trim();var kind=CategoryKind(s,old);s.KnowledgeCategoryKinds.Remove(old);s.KnowledgeCategoryKinds[name]=kind;s.KnowledgeCategories[i]=name;foreach(var t in s.Tasks.Concat(s.Templates).Where(x=>x.Category==old))t.Category=name;}
  public static void Remove(State s,string name){if(!s.KnowledgeCategories.Remove(name))return;s.KnowledgeCategoryKinds.Remove(name);var affected=s.Tasks.Concat(s.Templates).Where(x=>x.Category==name).ToArray();if(affected.Length==0&&s.KnowledgeCategories.Count>0)return;var target=s.KnowledgeCategories.FirstOrDefault(x=>string.Equals(x,Uncategorized,StringComparison.OrdinalIgnoreCase));if(target==null){target=Uncategorized;s.KnowledgeCategories.Add(target);}foreach(var t in affected)t.Category=target;}
 }
}
