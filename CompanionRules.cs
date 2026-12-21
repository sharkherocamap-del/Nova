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
   if(summary){var pending=s.Tasks.Where(t=>KnowledgeRules.ActivePending(s,t)).ToList();int due=pending.Count(t=>t.Due.HasValue&&t.Due.Value.Date==now.Date),late=pending.Count(t=>t.Due.HasValue&&t.Due.Value<now);var next=pending.Where(t=>t.Due.HasValue&&t.Due.Value>=now).OrderBy(t=>t.Due).FirstOrDefault();text+="\n"+due+(vi?" đến hạn hôm nay · ":" due today · ")+late+(vi?" quá hạn":" overdue");text+="\n"+(pending.Count==0?(vi?"Đã xong mọi việc!":"All caught up!"):next==null?pending.Count+(vi?" việc đang chờ":" pending tasks"):(vi?"Tiếp theo: ":"Next: ")+AssistantRules.ShortTitle(next.Title)+" · "+next.Due.Value.ToString("dd MMM HH:mm"));}return text;
  }
 }
 // All coordinates are logical pixels. Anchor is the real robot center, never a substitute button.
 public static class QuickMenuLayout {
  public const double ButtonWidth=70, ButtonHeight=46, Gap=8;
  public struct Point {public double X,Y;public Point(double x,double y){X=x;Y=y;}}
  public sealed class Plan {public double Left,Top,Width,Height;public Point Hub;public Point[] Buttons;public bool Fan;}
  static Point At(double x,double y,double angle,double radius){double a=angle*Math.PI/180;return new Point(x+radius*Math.Cos(a),y+radius*Math.Sin(a));}
  static bool Fits(Point[] points,double left,double top,double width,double height,double x,double y,double rw,double rh){
   for(int i=0;i<points.Length;i++){var b=points[i];if(b.X-ButtonWidth/2<left+4||b.X+ButtonWidth/2>left+width-4||b.Y-ButtonHeight/2<top+4||b.Y+ButtonHeight/2>top+height-4)return false;
    if(Math.Abs(b.X-x)<(rw+ButtonWidth)/2+Gap&&Math.Abs(b.Y-y)<(rh+ButtonHeight)/2+Gap)return false;
    for(int j=0;j<i;j++)if(Math.Abs(b.X-points[j].X)<ButtonWidth+Gap&&Math.Abs(b.Y-points[j].Y)<ButtonHeight+Gap)return false;
   }return true;
  }
  static Plan Make(Point[] points,double x,double y,double rw,double rh,bool fan){double l=points.Min(b=>b.X)-ButtonWidth/2-3,t=points.Min(b=>b.Y)-ButtonHeight/2-3,r=points.Max(b=>b.X)+ButtonWidth/2+3,bottom=points.Max(b=>b.Y)+ButtonHeight/2+3;
   // Window only spans the action buttons, not an opaque background. Hub may be outside this rectangle.
   return new Plan{Left=l,Top=t,Width=r-l,Height=bottom-t,Hub=new Point(x-l,y-t),Buttons=points.Select(b=>new Point(b.X-l,b.Y-t)).ToArray(),Fan=fan};}
  public static Plan Create(double left,double top,double width,double height,double x,double y,double rw=128,double rh=128){
   if(width<160||height<160||rw<=0||rh<=0||x<left||x>left+width||y<top||y>top+height)return null;
   double start=Math.Max(104,Math.Sqrt(Math.Pow((rw+ButtonWidth)/2+Gap,2)+Math.Pow((rh+ButtonHeight)/2+Gap,2)));
   // A complete circle is used only if it truly fits around the current position.
   for(double radius=start;radius<=start+40;radius+=10){var ring=Enumerable.Range(0,8).Select(i=>At(x,y,-90+i*45,radius)).ToArray();if(Fits(ring,left,top,width,height,x,y,rw,rh))return Make(ring,x,y,rw,rh,false);}
   bool edgeX=Math.Min(x-left,left+width-x)<start+ButtonWidth/2+4,edgeY=Math.Min(y-top,top+height-y)<start+ButtonHeight/2+4;
   double inwardX=x<left+width/2?1:-1,inwardY=y<top+height/2?1:-1;
   double preferred=Math.Atan2(edgeY?inwardY:edgeX?0:top+height/2-y,edgeX?inwardX:edgeY?0:left+width/2-x)*180/Math.PI;
   var angles=Enumerable.Range(0,24).Select(i=>i*15.0).OrderBy(a=>Math.Abs(((a-preferred+540)%360)-180)).ToArray();
   // Near edges: a single semicircle. Near corners: two evenly spaced concentric arcs (3 + 5).
   // Try the inward direction first, then nearby rotations; reject all clipped/overlapping candidates.
   foreach(double angle in angles){for(double radius=Math.Max(start,215);radius<=Math.Max(start,215)+60;radius+=15){var ring=Enumerable.Range(0,8).Select(i=>At(x,y,angle-82+i*164.0/7,radius)).ToArray();if(Fits(ring,left,top,width,height,x,y,rw,rh))return Make(ring,x,y,rw,rh,true);}}
   foreach(double angle in angles){for(double inner=start;inner<=start+30;inner+=10){for(double outer=Math.Max(inner+96,240);outer<=Math.Max(inner+96,240)+45;outer+=15){var points=new Point[8];for(int i=0;i<3;i++)points[i]=At(x,y,angle-38+i*38,inner);for(int i=0;i<5;i++)points[3+i]=At(x,y,angle-40+i*20,outer);if(Fits(points,left,top,width,height,x,y,rw,rh))return Make(points,x,y,rw,rh,true);}}}
   return null; // compact native menu fallback for unusually small work areas
  }
 }
}
