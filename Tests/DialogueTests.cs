using System;
using Nova;
static class DialogueTests {
 public static int Run(){
  int count=0;Action<bool,string> check=(ok,label)=>{if(!ok)throw new Exception("FAIL: "+label);count++;Console.WriteLine("PASS: "+label);};
  var random=new Random(321);
  foreach(DialogueEvent kind in Enum.GetValues(typeof(DialogueEvent))){
   bool lines=DialogueRules.Count(kind)>=3;
   for(int i=0;i<DialogueRules.Count(kind);i++)lines &= !string.IsNullOrWhiteSpace(DialogueRules.Text(kind,i,false))&&!string.IsNullOrWhiteSpace(DialogueRules.Text(kind,i,true));
   check(lines,"three or more localized dialogue lines: "+kind);
   var schedule=new DialogueSchedule();string last=null;bool distinct=true;
   for(int i=0;i<30;i++){string value=schedule.Take(kind,i*3700d,random,false);distinct &= value!=null&&value!=last;last=value;}
   check(distinct,"no consecutive duplicate: "+kind);
  }
  var s=new DialogueSchedule();
  check(s.Take(DialogueEvent.Hover,0,random,false)=="You should go back to working. I need EBT 2.0","requested hover phrase");
  check(s.Take(DialogueEvent.Hover,10,random,false)==null&&s.Take(DialogueEvent.Hover,59,random,false)==null,"hover cooldown");
  check(s.Take(DialogueEvent.Hover,60,random,false)!=null,"hover resumes after minute");
  s=new DialogueSchedule();check(s.Take(DialogueEvent.DoubleTap,0,random,false)=="Hehe! That tickles!","double click first phrase");
  check(s.Take(DialogueEvent.RepeatedTap,.3,random,false,true)=="I'm a robot, not a button!","triple click may interrupt double click chatter");
  check(s.Take(DialogueEvent.RepeatedTap,2,random,false,true)==null,"repeat click still individually rate limited");
  s=new DialogueSchedule();
  check(s.Take(DialogueEvent.Feeding,0,random,false,true)=="Egg tarts are more delicious than this...","original egg tart phrase");
  check(s.Take(DialogueEvent.Feeding,2,random,false,true)==null&&s.Take(DialogueEvent.Feeding,12,random,false,true)!=null,"rapid feed chatter cooldown");
  check(s.Take(DialogueEvent.Idle,13,random,false)==null,"ambient global cooldown after feed");
  check(s.Take(DialogueEvent.BackToWork,13,random,false,true)=="Back to work!"&&s.Take(DialogueEvent.BackToWork,14,random,false,true)!=null,"functional return message never throttled");
  check(s.Take(DialogueEvent.AllDone,14,random,false,true)=="We make a pretty good team!","all done overrides incidental cooldown");
  check(s.Take(DialogueEvent.Idle,34,random,false)!=null&&s.Take(DialogueEvent.Idle,400,random,false)==null,"idle cooldown");
  var use=new ActiveUseClock();
  for(int i=0;i<=3599;i++)use.Tick(i,0,true);check(!use.Due,"no premature work reminder");
  use.Tick(3600,0,true);check(use.Due,"continuous use reminder at 60 minutes");
  use.Acknowledge();check(!use.Due,"acknowledgement delays next reminder");
  for(int i=3601;i<=7200;i++)use.Tick(i,0,true);check(use.Due,"next 60 minute reminder");
  use.Tick(7201,300000,true);check(!use.Due&&use.Elapsed==0,"five minute break resets active use");
  use.Tick(7202,0,true);use.Tick(7210,0,true);check(use.Elapsed==0,"suspension gap not counted");
  use.Tick(7211,0,true);use.Tick(7212,0,false);check(use.Elapsed==0&&!use.Due,"unavailable/hidden resets active use");
  return count;
 }
}
