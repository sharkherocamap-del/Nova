using System;
using System.Collections.Generic;

namespace Nova {
 public enum DialogueEvent { Idle, WanderStart, BackToWork, LowBattery, ReturningDock, Charged, Feeding, TaskDone, AllDone, LongWork, DoubleTap, RepeatedTap, Hover, WizardSpell }
 // Exact first line for each event in a session, then randomly select a different line. Both languages share indices.
 public static class DialogueRules {
  static readonly string[] Spells={"Lumos!","Nox!","Accio!","Alohomora!","Wingardium Leviosa!","Reparo!","Expecto Patronum!","Riddikulus!","Expelliarmus!"};
  static readonly Dictionary<DialogueEvent,string[]> English=new Dictionary<DialogueEvent,string[]> {
   {DialogueEvent.Idle,new[]{"It's a little quiet here...","Just keeping you company.","I wonder if there are any egg tarts around.","Systems nominal. Snacks missing."}},
   {DialogueEvent.WanderStart,new[]{"Time for a little adventure!","Exploration mode activated!","Let's see what's over there.","A tiny expedition awaits."}},
   {DialogueEvent.BackToWork,new[]{"Back to work!","Oops! Back to my station!","Mission resumed!"}},
   {DialogueEvent.LowBattery,new[]{"I'm running out of juice...","My battery could use a little love.","Low power. I should find my dock."}},
   {DialogueEvent.ReturningDock,new[]{"Even robots need a nap.","Heading home for a recharge.","Dock, here I come!"}},
   {DialogueEvent.Charged,new[]{"Fully charged! Let's go!","Battery full. Ready for missions!","Power restored. I'm back!"}},
   {DialogueEvent.Feeding,new[]{"Egg tarts are more delicious than this...","Hmm... needs more egg tart.","Crunchy data. Not quite dessert.","Processing snack... I mean, data."}},
   {DialogueEvent.TaskDone,new[]{"Another mission accomplished!","Nice work, captain!","One more off the list!","High five! Mission complete."}},
   {DialogueEvent.AllDone,new[]{"We make a pretty good team!","All missions complete. Egg tart time?","Look at us, all caught up!"}},
   {DialogueEvent.LongWork,new[]{"Hey, don't forget to take a break.","A little stretch might feel good.","Even humans need recharge time."}},
   {DialogueEvent.DoubleTap,new[]{"Hehe! That tickles!","Hey! My circuits are ticklish.","I felt that! Hehe."}},
   {DialogueEvent.RepeatedTap,new[]{"I'm a robot, not a button!","Hey, easy there!","My circuits need personal space!"}},
   {DialogueEvent.Hover,new[]{"You should go back to working. I need EBT 2.0","Any progress on EBT 2.0?","Back to work, captain. EBT 2.0 awaits!"}},
   {DialogueEvent.WizardSpell,Spells}
  };
  static readonly Dictionary<DialogueEvent,string[]> Vietnamese=new Dictionary<DialogueEvent,string[]> {
   {DialogueEvent.Idle,new[]{"Ở đây yên tĩnh quá...","Mình vẫn ở đây với bạn.","Không biết có bánh tart trứng quanh đây không.","Hệ thống ổn định. Thiếu đồ ăn vặt."}},
   {DialogueEvent.WanderStart,new[]{"Đến lúc đi phiêu lưu rồi!","Bật chế độ khám phá!","Cùng xem bên kia có gì nào.","Một chuyến thám hiểm nhỏ đang chờ."}},
   {DialogueEvent.BackToWork,new[]{"Quay lại làm việc!","Ối! Về vị trí thôi!","Tiếp tục nhiệm vụ!"}},
   {DialogueEvent.LowBattery,new[]{"Mình sắp hết pin rồi...","Pin của mình cần được chăm sóc chút.","Pin yếu. Mình nên tìm trạm sạc."}},
   {DialogueEvent.ReturningDock,new[]{"Robot cũng cần ngủ một giấc.","Về nhà sạc pin thôi.","Trạm sạc ơi, mình đến đây!"}},
   {DialogueEvent.Charged,new[]{"Sạc đầy rồi! Đi thôi!","Pin đầy. Sẵn sàng làm nhiệm vụ!","Đã hồi phục năng lượng. Mình trở lại!"}},
   {DialogueEvent.Feeding,new[]{"Egg tarts are more delicious than this...","Hmm... cần thêm bánh tart trứng.","Dữ liệu giòn ghê. Chưa phải món tráng miệng.","Đang xử lý đồ ăn... à nhầm, dữ liệu."}},
   {DialogueEvent.TaskDone,new[]{"Lại hoàn thành một nhiệm vụ!","Làm tốt lắm, đội trưởng!","Bớt thêm một việc trong danh sách!","Đập tay nào! Nhiệm vụ hoàn thành."}},
   {DialogueEvent.AllDone,new[]{"Chúng ta đúng là một đội tuyệt vời!","Xong mọi nhiệm vụ. Ăn tart trứng nhé?","Tuyệt quá, xong hết rồi!"}},
   {DialogueEvent.LongWork,new[]{"Này, đừng quên nghỉ ngơi nhé.","Vươn vai một chút sẽ dễ chịu hơn.","Con người cũng cần sạc lại năng lượng."}},
   {DialogueEvent.DoubleTap,new[]{"Hi hi! Nhột quá!","Này! Mạch điện của mình nhột lắm.","Mình cảm thấy rồi! Hi hi."}},
   {DialogueEvent.RepeatedTap,new[]{"Mình là robot, không phải nút bấm!","Này, nhẹ thôi!","Mạch điện của mình cần không gian riêng!"}},
   {DialogueEvent.Hover,new[]{"Bạn nên quay lại làm việc đi. Mình cần EBT 2.0","EBT 2.0 tiến triển thế nào rồi?","Làm việc tiếp nào, đội trưởng. EBT 2.0 đang chờ!"}},
   {DialogueEvent.WizardSpell,Spells}
  };
  public static int Count(DialogueEvent kind){return English[kind].Length;}
  public static string Text(DialogueEvent kind,int index,bool vi){return (vi?Vietnamese:English)[kind][index];}
  public static double Cooldown(DialogueEvent kind){
   switch(kind){
    case DialogueEvent.Idle:return 480;
    case DialogueEvent.WizardSpell:return WizardRules.CastInterval;
    case DialogueEvent.WanderStart:return 120;
    case DialogueEvent.LowBattery:case DialogueEvent.ReturningDock:case DialogueEvent.Charged:return 60;
    case DialogueEvent.LongWork:return 3600;
    case DialogueEvent.Hover:return 60;
    case DialogueEvent.DoubleTap:case DialogueEvent.RepeatedTap:return 12;
    case DialogueEvent.Feeding:return 12;
    case DialogueEvent.TaskDone:case DialogueEvent.AllDone:return 15;
    default:return 0;
   }
  }
  public static bool Ambient(DialogueEvent kind){return kind==DialogueEvent.WizardSpell||kind==DialogueEvent.Idle||kind==DialogueEvent.WanderStart||kind==DialogueEvent.LowBattery||kind==DialogueEvent.ReturningDock||kind==DialogueEvent.Charged||kind==DialogueEvent.LongWork||kind==DialogueEvent.TaskDone||kind==DialogueEvent.AllDone;}
 }
 public sealed class DialogueSchedule {
  readonly Dictionary<DialogueEvent,int> previous=new Dictionary<DialogueEvent,int>();
  readonly Dictionary<DialogueEvent,double> next=new Dictionary<DialogueEvent,double>();
  double ambientNext,gestureNext;
  public string Take(DialogueEvent kind,double now,Random random,bool vi,bool bypassGlobal=false,double multiplier=1,bool wizard=false){
   double due;
   if(next.TryGetValue(kind,out due)&&now<due)return null;
   bool ambient=DialogueRules.Ambient(kind);
   bool gesture=kind==DialogueEvent.Hover||kind==DialogueEvent.DoubleTap||kind==DialogueEvent.RepeatedTap;
   if(!bypassGlobal&&((ambient&&now<ambientNext)||(gesture&&now<gestureNext)))return null;
   int prior,count=DialogueRules.Count(kind),index=0;
   if(kind==DialogueEvent.WizardSpell&&!previous.ContainsKey(kind))index=random.Next(count);
   if(previous.TryGetValue(kind,out prior)){index=random.Next(count-1);if(index>=prior)index++;}
   previous[kind]=index;next[kind]=now+DialogueRules.Cooldown(kind)*(kind==DialogueEvent.WizardSpell?1:multiplier);
   ambientNext=Math.Max(ambientNext,now+20*multiplier);
   if(gesture)gestureNext=now+8*multiplier;
   string line=DialogueRules.Text(kind,index,vi);return wizard&&!vi?WizardRules.SeasonalLine(kind,index,line):line;
  }
 }
 // Only tracks duration of activity using Windows' idle duration, never actual keyboard content.
 public sealed class ActiveUseClock {
  public const double ReminderSeconds=3600, BreakSeconds=300;
  double last=-1,elapsed,next=ReminderSeconds;
  public double Elapsed {get{return elapsed;}}
  public bool Due {get{return elapsed>=next;}}
  public void Reset(){last=-1;elapsed=0;next=ReminderSeconds;}
  public void Tick(double now,uint idleMs,bool available){
   if(!available||idleMs>=BreakSeconds*1000){Reset();return;}
   if(last<0||now<last||now-last>5){Reset();last=now;return;}
   elapsed+=now-last;last=now;
  }
  public void Acknowledge(){next=elapsed+ReminderSeconds;}
 }
}

