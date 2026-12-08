using System;
using System.Globalization;
using System.Text.RegularExpressions;
using System.Collections.Generic;

namespace Nova {
// Pure, deterministic parser: no storage, network, timers or UI dependencies.
public sealed class QuickResult {
 public Mission Draft;
 public readonly List<string> Warnings=new List<string>();
 public string Error;
 public bool Valid {get{return Draft!=null&&string.IsNullOrEmpty(Error);}}
}
public static class QuickEntry {
 static readonly CultureInfo Inv=CultureInfo.InvariantCulture;
 const RegexOptions Opt=RegexOptions.IgnoreCase|RegexOptions.CultureInvariant;
 static Match Tail(string s,string pattern){return Regex.Match(s,@"(?:^|[\s,;]+)(?:"+pattern+@")\s*$",Opt);}
 static string Cut(string s,Match m){return s.Substring(0,m.Index).TrimEnd(' ', '\t', ',', ';');}
 static string Canon(string s){return char.ToUpperInvariant(s[0])+s.Substring(1).ToLowerInvariant();}
 static QuickResult Fail(QuickResult r,string message){r.Error=message;return r;}
 static bool Number(string s,out int value){return int.TryParse(s,NumberStyles.None,Inv,out value);}
 static DateTime Weekday(DateTime now,DayOfWeek day,bool nextWeek){int n=((int)day-(int)now.DayOfWeek+7)%7;if(nextWeek){int mondayOffset=((int)now.DayOfWeek+6)%7;return now.Date.AddDays(7-mondayOffset+((int)day+6)%7);}return now.Date.AddDays(n==0?7:n);}
 static bool Clock(string value,out TimeSpan time){time=TimeSpan.Zero;var m=Regex.Match(value,@"^(?<h>\d{1,2})(?::(?<m>\d{2}))?\s*(?<ap>am|pm)?$",Opt);int h,min=0;if(!m.Success||!Number(m.Groups["h"].Value,out h))return false;if(m.Groups["m"].Success&&!Number(m.Groups["m"].Value,out min))return false;if(min>59)return false;string ap=m.Groups["ap"].Value.ToLowerInvariant();if(ap.Length>0){if(h<1||h>12)return false;h=h%12+(ap=="pm"?12:0);}else if(h>23)return false;time=new TimeSpan(h,min,0);return true;}
 public static QuickResult Parse(string input,DateTime now){
  var r=new QuickResult();if(string.IsNullOrWhiteSpace(input))return Fail(r,"Enter a task first.");if(input.Length>1000)return Fail(r,"Use at most 1000 characters.");
  string s=input.Trim();if(s.IndexOfAny(new[]{'\r','\n'})>=0)return Fail(r,"Enter one task at a time.");
  string priority="Normal",category="General",repeat="None";int every=1;bool hasPriority=false,hasCategory=false,hasRepeat=false,hasDate=false,hasTime=false;DateTime? date=null,relative=null;TimeSpan time=TimeSpan.FromHours(17);DayOfWeek? repeatDay=null;bool weekdayDate=false;
  try {
   for(int i=0;i<12;i++){
    s=VietnameseEntry.TranslateTail(s,now);
    Match m;
    if((m=Tail(s,@"(?:(?<p>low|normal|high|urgent)\s+priority|priority\s*:\s*(?<p>low|normal|high|urgent))")).Success){if(hasPriority)return Fail(r,"More than one priority.");priority=Canon(m.Groups["p"].Value);hasPriority=true;}
    else if((m=Tail(s,@"(?:#(?<cat>[\p{L}\p{N}_-]+)|category\s*:\s*(?:""(?<cat>[^""]+)""|(?<cat>[\p{L}\p{N}_-]+)))")).Success){if(hasCategory)return Fail(r,"More than one category.");category=m.Groups["cat"].Value.Trim();if(category.Length==0||string.Equals(category,"All categories",StringComparison.OrdinalIgnoreCase))return Fail(r,"Invalid category.");hasCategory=true;}
    else if((m=Tail(s,@"(?<freq>daily|weekly|monthly)|every\s+(?:(?<n>\d+)\s+)?(?<unit>days?|weeks?|months?|monday|tuesday|wednesday|thursday|friday|saturday|sunday)")).Success){
     if(hasRepeat)return Fail(r,"More than one recurrence.");hasRepeat=true;string f=m.Groups["freq"].Value.ToLowerInvariant(),u=m.Groups["unit"].Value.ToLowerInvariant();if(m.Groups["n"].Success&&(!Number(m.Groups["n"].Value,out every)||every<1||every>365))return Fail(r,"Repeat interval must be 1–365.");
     DayOfWeek day;if(Enum.TryParse<DayOfWeek>(u,true,out day)){if(m.Groups["n"].Success)return Fail(r,"Use 'every Monday' or 'every N weeks'.");repeatDay=day;repeat="Weekly";}else repeat=f.Length>0?Canon(f):u.StartsWith("day")?"Daily":u.StartsWith("week")?"Weekly":"Monthly";
    }
    else if((m=Tail(s,@"in\s+(?<n>\d+)\s+(?<unit>minutes?|mins?|hours?|hrs?|days?|weeks?)")).Success){if(relative.HasValue||hasDate||hasTime)return Fail(r,"Use only one deadline: relative OR date/time.");int n;if(!Number(m.Groups["n"].Value,out n)||n<1||n>525600)return Fail(r,"Relative interval is out of range.");string u=m.Groups["unit"].Value.ToLowerInvariant();double minutes=(double)n*(u.StartsWith("w")?10080:u.StartsWith("d")?1440:u.StartsWith("h")?60:1);relative=now.AddMinutes(minutes);long rem=relative.Value.Ticks%TimeSpan.TicksPerMinute;if(rem!=0)relative=relative.Value.AddTicks(TimeSpan.TicksPerMinute-rem);}
    else if((m=Tail(s,@"(?:at|by)\s+(?<clock>\d{1,2}(?::\d{2})?\s*(?:am|pm)?)(?!\w)|(?<clock>\d{1,2}:\d{2}\s*(?:am|pm)?|\d{1,2}\s*(?:am|pm))")).Success){if(hasTime||relative.HasValue)return Fail(r,"More than one time, or mixed relative and clock time.");if(!Clock(m.Groups["clock"].Value.Trim(),out time))return Fail(r,"Invalid time. Use 15:30 or 3:30 PM.");hasTime=true;if(Regex.IsMatch(m.Groups["clock"].Value.Trim(),@"^\d{1,2}$"))r.Warnings.Add("A bare hour uses 24-hour time; confirm AM/PM in the editor.");}
    else if((m=Tail(s,@"(?:(?:due|by|on)\s+)?(?<date>today|tomorrow|(?:next\s+)?(?:monday|tuesday|wednesday|thursday|friday|saturday|sunday)|\d{4}-\d{1,2}-\d{1,2}|\d{1,2}/\d{1,2}/\d{4})")).Success){
     if(hasDate||relative.HasValue)return Fail(r,"More than one date, or mixed relative and calendar date.");hasDate=true;string d=m.Groups["date"].Value.ToLowerInvariant();DateTime dt;DayOfWeek day;
     if(d=="today")date=now.Date;else if(d=="tomorrow")date=now.Date.AddDays(1);else if(Enum.TryParse<DayOfWeek>(d.StartsWith("next ")?d.Substring(5):d,true,out day)){weekdayDate=true;date=Weekday(now,day,d.StartsWith("next "));}else if(DateTime.TryParseExact(d,new[]{"yyyy-MM-dd","yyyy-M-d","dd/MM/yyyy","d/M/yyyy"},Inv,DateTimeStyles.None,out dt))date=dt.Date;else return Fail(r,"Invalid date. Use YYYY-MM-DD or DD/MM/YYYY.");
    }
    else break;
    s=Cut(s,m);
   }
   // Do not silently consume unsupported/invalid scheduling directives. Literal text is always available via the normal editor.
   if(Tail(s,@"(?:at\s+\S+|(?:due|by|on)\s+\d[\d/.-]*|\d{1,2}:\d{1,2}|\d{4}-\d{1,2}-\d{1,2}|\d{1,2}/\d{1,2}(?:/\d{2,4})?|every\s+(?:\d+\s+)?\w+|in\s+\d+\s+\w+|priority\s*:\s*\w+|\w+\s+priority|category\s*:.*)").Success)r.Warnings.Add("Some trailing text was not recognized as a scheduling instruction. It remains in the task name; review it before saving.");
   if(VietnameseEntry.Unrecognized(s))r.Warnings.Add("Some Vietnamese scheduling text was not recognized; review the title and deadline.");
   s=VietnameseEntry.StripPrefix(Regex.Replace(s,@"^(?:remind me to|remind me about)\s+","",Opt).Trim());
   if(string.IsNullOrWhiteSpace(s))return Fail(r,"No task name remains. Use the normal editor for literal text.");
   DateTime? due=relative;
   if(repeatDay.HasValue){if(relative.HasValue)return Fail(r,"A weekday recurrence needs a calendar date or clock time, not a relative deadline.");if(date.HasValue&&date.Value.DayOfWeek!=repeatDay.Value)return Fail(r,"The date does not match the recurrence weekday.");if(!date.HasValue){int delta=((int)repeatDay.Value-(int)now.DayOfWeek+7)%7;date=now.Date.AddDays(delta);if(date.Value+time<=now)date=date.Value.AddDays(7);}}
   if(!due.HasValue&&(date.HasValue||hasTime||hasRepeat)){var d=date??now.Date;due=d+time;if(!date.HasValue&&due.Value<=now)due=due.Value.AddDays(1);if(!hasTime)r.Warnings.Add("No time given: using 17:00 local time.");if(!hasDate&&!repeatDay.HasValue)r.Warnings.Add("No date given: using the next occurrence of the selected time.");}
   if(due.HasValue&&due.Value<=now)r.Warnings.Add("The deadline is already past; confirm or change it in the editor.");
   if(weekdayDate)r.Warnings.Add("A bare weekday means the next occurrence after today; 'next weekday' means the following Monday–Sunday week.");
   r.Draft=new Mission{Title=s,Due=due,Priority=priority,Category=category,Repeat=repeat,RepeatEvery=every,AnchorDay=due.HasValue?due.Value.Day:1};return r;
  }catch(ArgumentOutOfRangeException){return Fail(r,"The requested deadline is outside the supported date range.");}catch(OverflowException){return Fail(r,"The requested interval is too large.");}
 }
}
}
