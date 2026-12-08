using System;
using System.Globalization;
using System.Text.RegularExpressions;

namespace Nova {
// Translate only a recognized scheduling suffix, never the body of the task or a hashtag.
public static class VietnameseEntry {
 const RegexOptions Opt=RegexOptions.IgnoreCase|RegexOptions.CultureInvariant;
 static Match Tail(string s,string p){return Regex.Match(s,@"(?:^|[\s,;]+)(?:"+p+@")\s*$",Opt);}
 static string Replace(string s,Match m,string value){return s.Substring(0,m.Index)+" "+value;}
 static string Day(string s){switch(s.ToLowerInvariant()){case "thứ hai":case "thứ 2":return "Monday";case "thứ ba":case "thứ 3":return "Tuesday";case "thứ tư":case "thứ 4":return "Wednesday";case "thứ năm":case "thứ 5":return "Thursday";case "thứ sáu":case "thứ 6":return "Friday";case "thứ bảy":case "thứ 7":return "Saturday";default:return "Sunday";}}
 const string Days=@"thứ\s+(?:hai|ba|tư|năm|sáu|bảy|[2-7])|chủ\s+nhật";
 static string CanonDay(string s){return Day(Regex.Replace(s,@"\s+"," "));}
 static string Unit(string s){switch(s.ToLowerInvariant()){case "phút":return "minutes";case "giờ":return "hours";case "ngày":return "days";case "tuần":return "weeks";default:return "months";}}
 public static string TranslateTail(string s,DateTime now){
  Match m;
  if((m=Tail(s,@"ưu\s+tiên\s*:?\s*(?<p>thấp|bình thường|cao|khẩn cấp)")).Success){string p=m.Groups["p"].Value.ToLowerInvariant();return Replace(s,m,"priority: "+(p=="thấp"?"low":p=="cao"?"high":p=="khẩn cấp"?"urgent":"normal"));}
  if((m=Tail(s,@"(?:mỗi|hàng|hằng)\s+(?<day>"+Days+@")")).Success)return Replace(s,m,"every "+CanonDay(m.Groups["day"].Value));
  if((m=Tail(s,@"(?:mỗi|hàng|hằng)\s+(?:(?<n>\d+)\s+)?(?<unit>ngày|tuần|tháng)")).Success)return Replace(s,m,"every "+(m.Groups["n"].Success?m.Groups["n"].Value+" ":"")+Unit(m.Groups["unit"].Value));
  if((m=Tail(s,@"sau\s+(?<n>\d+)\s*(?<unit>phút|giờ|ngày|tuần)")).Success)return Replace(s,m,"in "+m.Groups["n"].Value+" "+Unit(m.Groups["unit"].Value));
  if((m=Tail(s,@"(?:vào\s+)?lúc\s+(?<h>\d{1,2})(?:(?:\s*giờ|\s*h)\s*(?:(?<m>\d{1,2})(?:\s*phút)?)?|:(?<m>\d{1,2}))?\s*(?<ap>sáng|trưa|chiều|tối|đêm|am|pm)?")).Success){
   string ap=m.Groups["ap"].Value.ToLowerInvariant(),h=m.Groups["h"].Value,minute=m.Groups["m"].Success?m.Groups["m"].Value.PadLeft(2,'0'):"";
   int hour; int.TryParse(h,out hour); string suffix=ap=="sáng"||ap=="am"||(ap=="đêm"&&(hour==12||hour<=5))?" AM":ap.Length>0?" PM":"";
   return Replace(s,m,"at "+h+(minute.Length>0?":"+minute:"")+suffix);
  }
  if((m=Tail(s,@"(?:vào\s+)?(?<day>"+Days+@")(?:\s+(?<next>tuần\s+sau))?")).Success)return Replace(s,m,(m.Groups["next"].Success?"next ":"")+CanonDay(m.Groups["day"].Value));
  if((m=Tail(s,@"(?:vào\s+)?(?<d>hôm\s+nay|ngày\s+mai|ngày\s+kia)")).Success){string d=Regex.Replace(m.Groups["d"].Value.ToLowerInvariant(),@"\s+"," ");return Replace(s,m,d=="hôm nay"?"today":d=="ngày mai"?"tomorrow":now.Date.AddDays(2).ToString("yyyy-MM-dd",CultureInfo.InvariantCulture));}
  if((m=Tail(s,@"(?:vào\s+)?ngày\s+(?<d>\d{1,2}/\d{1,2}/\d{4}|\d{4}-\d{1,2}-\d{1,2})")).Success)return Replace(s,m,"on "+m.Groups["d"].Value);
  return s;
 }
 public static string StripPrefix(string s){return Regex.Replace(s,@"^nhắc\s+(?:tôi|mình)\s+", "",Opt).Trim();}
 public static bool Unrecognized(string s){return Tail(s,@"(?:lúc\s+\d.*|sau\s+\d.*|ưu\s+tiên\s+\S+|(?:mỗi|hàng|hằng)\s+\d.*|ngày\s+\d[\d/.-]*)").Success;}
}
}
