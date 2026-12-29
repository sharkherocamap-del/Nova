using System;
using Nova;
static class WizardTests {
 public static int Run(){
  int n=0;Action<bool,string> check=(ok,label)=>{if(!ok)throw new Exception("FAIL: "+label);n++;Console.WriteLine("PASS: "+label);};
  check(SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,12,28,23,59,59))=="Classic","wizard begins Dec 29");
  check(SeasonalRules.Resolve("Auto",0,0,new DateTime(2026,12,29))=="Wizard","wizard active on launch date");
  check(SeasonalRules.Resolve("Auto",0,0,new DateTime(2027,1,29,23,59,59))=="Wizard"&&SeasonalRules.Resolve("Auto",0,0,new DateTime(2027,1,30))=="Tet","automatic handoff to Tet on Jan 30 2027");
  for(int year=2027;year<=2045;year++){
   var start=new DateTime(year-1,12,29);var end=SeasonalRules.TetDate(year).Value.AddDays(-7);
   bool correct=true;for(var day=start;day<end;day=day.AddDays(1))correct&=SeasonalRules.Resolve("Auto",0,0,day)=="Wizard";
   check(correct&&SeasonalRules.Resolve("Auto",0,0,end)=="Tet","wizard interval "+year);
  }
  check(SeasonalRules.Resolve("Auto",0,0,new DateTime(2045,12,29))=="Classic","unknown future Tet date fails safely");
  check(SeasonalRules.Resolve("Classic",0,0,new DateTime(2026,12,29))=="Classic"&&SeasonalRules.Resolve("Wizard",0,0,new DateTime(2027,7,1))=="Wizard","manual override and off");
  check(SeasonalRules.Resolve("Auto",12,29,new DateTime(2026,12,29))=="Birthday","birthday keeps priority");
  foreach(string shape in AppearanceRules.Shapes){
   var fit=WizardRules.Fit(shape);bool ok=true;
   foreach(double scale in new[]{.6,.7,1,1.5,1.6})foreach(double offset in new[]{-2.7,0,7.7}){
    double vertical=Math.Min(1.08,(fit.BrimY-5)/60);
    double top=(fit.BrimY+(6-65)*vertical+offset-1)*scale;
    double right=(128+fit.BrimHalfWidth+1)*scale;
    double bottom=(fit.BrimY+(83-65)*vertical+offset+1)*scale;
    ok&=top>=0&&right<256*scale&&bottom<116*scale;
   }
   check(ok&&fit.NativeY+fit.NativeHeight*.55<1.40&&fit.NativeWidth*.80<1.0,"shape fit at minimum, maximum and dock pose: "+shape);
  }
  foreach(WizardEffect effect in new[]{WizardEffect.Wave,WizardEffect.Summon,WizardEffect.Miscast,WizardEffect.Celebrate}){
   check(Math.Abs(WizardRules.WandAngle(new WizardPose(effect,0))+9)<1e-8&&Math.Abs(WizardRules.WandAngle(new WizardPose(effect,1))+9)<1e-8,"wave starts and ends at rest "+effect);
   bool safe=true,visible=false;
   for(int i=0;i<=100;i++){
    var pose=new WizardPose(effect,i/100.0);double angle=WizardRules.WandAngle(pose);double x=240+76*Math.Sin(angle*Math.PI/180);double y=179+WizardRules.WandLift(pose)-76*Math.Cos(angle*Math.PI/180);
    safe&=x>188&&x<250&&y>80&&y<180;visible|=Math.Abs(angle+9)>15;
   }
   check(safe&&visible,"wand actually sweeps without crossing the eyes "+effect);
  }
  var random=new Random(340);var schedule=new WizardSchedule();WizardEffect started;
  int attempts=0;bool allowSpeech=true;Func<WizardEffect> tryCast=()=>{attempts++;return allowSpeech?WizardEffect.Wave:WizardEffect.None;};
  check(schedule.Tick(0,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.None,"initial quiet period");
  check(schedule.Tick(179.99,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.None&&attempts==0,"no spell before three minutes");
  check(WizardRules.IsWave(schedule.Tick(180,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect)&&started==WizardEffect.Wave&&attempts==1,"spell and wave start together at three minutes");
  check(schedule.Tick(181,true,CompanionPhase.Idle,true,false,tryCast,out started).Progress>0&&started==WizardEffect.None&&attempts==1,"active animation does not retrigger speech");
  check(schedule.Tick(182,true,CompanionPhase.Feeding,false,false,tryCast,out started).Effect==WizardEffect.Feeding&&started==WizardEffect.None,"feeding interrupts wave without delaying action");
  check(schedule.Tick(183,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.None,"cooldown after interruption");
  check(schedule.Tick(184,true,CompanionPhase.DirectInteraction,false,true,tryCast,out started).Effect==WizardEffect.Celebrate,"completion flourish");
  check(schedule.Tick(185,true,CompanionPhase.Reminder,false,true,tryCast,out started).Effect==WizardEffect.None,"reminder cancels completion flourish");
  check(schedule.Tick(186,true,CompanionPhase.Charging,false,false,tryCast,out started).Effect==WizardEffect.Charging,"charging has passive particles only");
  check(schedule.Tick(187,true,CompanionPhase.ReturningHome,false,false,tryCast,out started).Effect==WizardEffect.None,"returning home has priority");
  check(schedule.Tick(359.99,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.None&&attempts==1,"exactly three minutes between spell starts despite interruption and celebration");
  check(schedule.Tick(360,true,CompanionPhase.Charging,false,false,tryCast,out started).Effect==WizardEffect.Charging&&attempts==1,"due spell waits during charging");
  allowSpeech=false;
  check(schedule.Tick(800,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.None&&started==WizardEffect.None&&attempts==2,"rejected bubble never starts a wave or consumes pending spell");
  allowSpeech=true;
  check(schedule.Tick(801,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.Wave&&started==WizardEffect.Wave&&attempts==3,"overdue spell resumes as soon as speech is accepted");
  check(schedule.Tick(805,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.None&&attempts==3,"missed intervals never cause a catch-up burst");
  check(schedule.Tick(981,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.Wave&&attempts==4,"new three-minute interval begins at accepted cast");
  check(schedule.Tick(982,false,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.None&&schedule.Tick(983,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.None,"disabled and reenabled reset schedule");
  check(schedule.Tick(1162.99,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.None&&attempts==4,"no spell leaks into new season");
  check(schedule.Tick(1163,true,CompanionPhase.Idle,true,false,tryCast,out started).Effect==WizardEffect.Wave&&attempts==5,"fresh seasonal interval");
  check(WizardRules.SpellEffect("Accio!")==WizardEffect.Summon&&WizardRules.SpellEffect("Riddikulus!")==WizardEffect.Miscast&&WizardRules.SpellEffect("Lumos!")==WizardEffect.Wave,"spells use matching animated effects");
  var spells=new DialogueSchedule();
  string first=spells.Take(DialogueEvent.WizardSpell,0,random,false,false,2,true);
  check(first!=null&&spells.Take(DialogueEvent.WizardSpell,179.99,random,false,false,2,true)==null,"spell cooldown is three minutes even on rare dialogue");
  string second=spells.Take(DialogueEvent.WizardSpell,180,random,false,false,2,true);
  check(second!=null&&second!=first,"spell not repeated and rare dialogue does not extend interval");
  check(spells.Take(DialogueEvent.Idle,181,random,false)==null,"spell uses the shared ambient cooldown");
  check(DialogueRules.Text(DialogueEvent.WizardSpell,0,false)==DialogueRules.Text(DialogueEvent.WizardSpell,0,true),"spell names remain untranslated");
  var shared=new DialogueSchedule();
  shared.Take(DialogueEvent.Idle,180,random,false);
  check(shared.Take(DialogueEvent.WizardSpell,181,random,false,false,1,true)==null&&shared.Take(DialogueEvent.WizardSpell,200,random,false,false,1,true)!=null,"normal chatter delays spell without consuming it");
  var dialogue=new DialogueSchedule();
  check(dialogue.Take(DialogueEvent.TaskDone,0,random,false,false,1,true).Contains("Perfectum"),"wizard task incantation");
  check(dialogue.Take(DialogueEvent.TaskDone,1,random,false,false,1,true)==null,"wizard dialogue keeps cooldown");
  check(new DialogueSchedule().Take(DialogueEvent.Feeding,0,random,false,false,1,true)=="Egg tarts are more delicious than this...","feeding line retained");
  check(new DialogueSchedule().Take(DialogueEvent.Hover,0,random,false,false,1,true)=="You should go back to working. I need EBT 2.0","EBT 2.0 line retained");
  return n;
 }
}
