using System;
namespace Nova {
// Local calendar dates only. The Vietnamese Tet table uses UTC+7 civil dates.
// Source: https://amlichvn.net/en/festivals/tet-nguyen-dan/ (2025–2045).
public static class SeasonalRules {
 public static readonly string[] Modes={"Auto","Classic","Christmas","Tet","Halloween","Birthday"};
 public static readonly string[] Intensities={"Subtle","Festive"};
 static readonly int[] TetDays={129,217,206,126,213,202,123,211,131,219,208,128,215,204,124,212,201,122,210,130,217};
 public static DateTime? TetDate(int year){if(year<2025||year>2045)return null;int md=TetDays[year-2025];return new DateTime(year,md/100,md%100);}
 public static string Mode(string mode){return Array.IndexOf(Modes,mode)>=0?mode:"Auto";}
 public static string Intensity(string level){return Array.IndexOf(Intensities,level)>=0?level:"Festive";}
 public static bool ValidBirthday(int month,int day){return month>=1&&month<=12&&day>=1&&day<=DateTime.DaysInMonth(2000,month);}
 public static void Normalize(State s){s.SeasonMode=Mode(s.SeasonMode);s.SeasonIntensity=Intensity(s.SeasonIntensity);if(!ValidBirthday(s.BirthdayMonth,s.BirthdayDay)){s.BirthdayMonth=s.BirthdayDay=0;}}
 public static string Resolve(string mode,int month,int day,DateTime localDate){mode=Mode(mode);if(mode!="Auto")return mode;var date=localDate.Date;
  if(ValidBirthday(month,day)&&date.Month==month&&date.Day==Math.Min(day,DateTime.DaysInMonth(date.Year,month)))return "Birthday";
  var tet=TetDate(date.Year);if(tet.HasValue&&Math.Abs((date-tet.Value).TotalDays)<=7)return "Tet";
  if(date.Month==12&&date.Day>=15&&date.Day<=26)return "Christmas";
  if(date.Month==10&&date.Day>=25)return "Halloween";
  return "Classic";
 }
 public static string Resolve(State s,DateTime localDate){return Resolve(s.SeasonMode,s.BirthdayMonth,s.BirthdayDay,localDate);}
 public static string Label(string key,bool vi){switch(key){case "Auto":return vi?"Tự động":"Automatic";case "Classic":return vi?"Nguyên bản":"Classic (off)";case "Tet":return "Tết";case "Christmas":return vi?"Giáng sinh":"Christmas";case "Halloween":return "Halloween";case "Birthday":return vi?"Sinh nhật":"Birthday";case "Subtle":return vi?"Đơn giản":"Subtle";case "Festive":return vi?"Rực rỡ":"Festive";default:return key;}}
 public static bool ParticlesActive(bool enabled,bool motion,string mood){return enabled&&motion&&(mood=="Celebrate"||mood=="Happy"||mood=="Hearts"||mood=="Excited"||mood=="Relieved"||mood=="Bounce");}
}
}
