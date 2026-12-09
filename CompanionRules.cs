using System;
using System.Linq;
namespace Nova {
 public static class WeekdaySchedule {
  public const string Once="Once", MWF="Mon / Wed / Fri", TT="Tue / Thu";
  public static readonly string[] ReminderModes={Once,MWF,TT};
  public static bool Pattern(string mode){return mode==MWF||mode==TT;}
  public static bool Matches(string mode,DayOfWeek day){return mode==MWF?(day==DayOfWeek.Monday||day==DayOfWeek.Wednesday||day==DayOfWeek.Friday):mode==TT&&(day==DayOfWeek.Tuesday||day==DayOfWeek.Thursday);}
  public static DateTime? Next(string mode,DateTime anchor,DateTime? after){if(!Pattern(mode))return null;try{var start=after.HasValue&&after.Value>anchor?after.Value.Date:anchor.Date;for(int i=0;i<8;i++){var day=start.AddDays(i);var value=day.Add(anchor.TimeOfDay);if(value>=anchor&&(!after.HasValue||value>after.Value)&&Matches(mode,day.DayOfWeek))return value;}}catch(ArgumentOutOfRangeException){}return null;}
  public static DateTime PersonalAt(Mission t,DateTime now){if(t.Done||t.Archived||!t.PersonalReminder.HasValue)return DateTime.MaxValue;if(!Pattern(t.PersonalRepeat))return t.PersonalAlerted.HasValue?DateTime.MaxValue:t.PersonalReminder.Value;var anchor=t.PersonalReminder.Value;var today=now.Date.Add(anchor.TimeOfDay);if(today>anchor)anchor=today;return Next(t.PersonalRepeat,anchor,t.PersonalAlerted)??DateTime.MaxValue;}
 }
 public static class GreetingRules {
  public static string CleanName(string name){name=(name??"").Replace('\r',' ').Replace('\n',' ').Trim();return name.Length>40?name.Substring(0,40):name;}
  public static bool Due(State s,DateTime now){return s.GreetingEnabled&&(!s.LastGreeting.HasValue||s.LastGreeting.Value.Date<now.Date);}
  public static bool CanGreet(State s,DateTime now,bool blocked){return Due(s,now)&&!blocked&&!Rules.Suppressed(s,now);}
  public static string Text(State s,DateTime now,int roll,bool summary){bool vi=s.Language=="vi";string name=CleanName(s.GreetingName);string period=now.Hour>=5&&now.Hour<12?(vi?"Chào buổi sáng":"Good morning"):now.Hour>=12&&now.Hour<18?(vi?"Chào buổi chiều":"Good afternoon"):(vi?"Chào buổi tối":"Good evening");string text=period+(name.Length>0?", "+name:"")+"!";
   string holiday=SeasonalRules.Resolve("Auto",s.BirthdayMonth,s.BirthdayDay,now);switch(holiday){case "Christmas":text+="\n"+(vi?"Giáng sinh vui vẻ!":"Merry Christmas!");break;case "Tet":text+="\n"+(vi?"Chúc mừng năm mới!":"Happy Tết!");break;case "Halloween":text+="\nHappy Halloween!";break;case "Birthday":text+="\n"+(vi?"Chúc mừng sinh nhật!":"Happy birthday!");break;default:var phrases=vi?new[]{"Chúc bạn một ngày hiệu quả!","Mình sẵn sàng hỗ trợ bạn!","Cùng bắt đầu nhé!"}:new[]{"Ready for a productive day?","I'm here if you need me!","Let's make today count!"};text+="\n"+phrases[(roll&int.MaxValue)%phrases.Length];break;}
   if(summary){var pending=s.Tasks.Where(t=>!t.Done).ToList();int due=pending.Count(t=>t.Due.HasValue&&t.Due.Value.Date==now.Date),late=pending.Count(t=>t.Due.HasValue&&t.Due.Value<now);var next=pending.Where(t=>t.Due.HasValue&&t.Due.Value>=now).OrderBy(t=>t.Due).FirstOrDefault();text+="\n"+due+(vi?" đến hạn hôm nay · ":" due today · ")+late+(vi?" quá hạn":" overdue");text+="\n"+(pending.Count==0?(vi?"Đã xong mọi việc!":"All caught up!"):next==null?pending.Count+(vi?" việc đang chờ":" pending tasks"):(vi?"Tiếp theo: ":"Next: ")+AssistantRules.ShortTitle(next.Title)+" · "+next.Due.Value.ToString("dd MMM HH:mm"));}return text;
  }
 }
 // Coordinates are logical pixels. Menu is entirely inside current monitor's work area.
 public static class QuickMenuLayout {
  public const double Size=360, ButtonWidth=78, ButtonHeight=54;
  public struct Point {public double X,Y;public Point(double x,double y){X=x;Y=y;}}
  public sealed class Plan {public double Left,Top;public Point Hub;public Point[] Buttons;public bool Fan;}
  public static Plan Create(double left,double top,double width,double height,double x,double y){if(width<Size||height<Size)return null;bool edgeX=x-left<155||left+width-x<155,edgeY=y-top<155||top+height-y<155;bool right=x>left+width/2,bottom=y>top+height/2;var p=new Plan{Left=Math.Max(left,Math.Min(left+width-Size,x-Size/2)),Top=Math.Max(top,Math.Min(top+height-Size,y-Size/2)),Hub=new Point(180,180),Buttons=new Point[8],Fan=edgeX&&edgeY};
   if(p.Fan){p.Left=right?left+width-Size:left;p.Top=bottom?top+height-Size:top;p.Hub=new Point(right?310:50,bottom?310:50); // two arcs; 3 inner and 5 outer would be cramped, use 2x4 staggered fan rows
    Point[] a={new Point(140,48),new Point(234,48),new Point(314,82),new Point(48,130),new Point(145,125),new Point(236,130),new Point(52,220),new Point(132,218)};
    for(int i=0;i<8;i++)p.Buttons[i]=new Point(right?Size-a[i].X:a[i].X,bottom?Size-a[i].Y:a[i].Y);
   }else for(int i=0;i<8;i++){double angle=-Math.PI/2+i*Math.PI/4;p.Buttons[i]=new Point(180+130*Math.Cos(angle),180+130*Math.Sin(angle));}return p;
  }
 }
}
