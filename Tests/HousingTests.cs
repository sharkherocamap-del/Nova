using System;
using System.IO;
using Nova;
static class HousingTests {
 public static int Run(){int count=0;Action<bool,string> check=(ok,n)=>{if(!ok)throw new Exception("FAIL: "+n);count++;Console.WriteLine("PASS: "+n);};
  double p=20;for(int i=0;i<2400;i++)p=HousingRules.Advance(p,1,true,true,false);check(Math.Abs(p-100)<.0001,"40 minute charge");
  p=100;for(int i=0;i<600;i++)p=HousingRules.Advance(p,1,true,false,false);check(Math.Abs(p-99)<.0001,"idle drain");
  p=100;for(int i=0;i<60;i++)p=HousingRules.Advance(p,1,true,false,true);check(Math.Abs(p-99)<.0001,"wander drain");
  check(HousingRules.Advance(50,100000,true,true,false)<51,"long gaps capped");check(HousingRules.Advance(50,1,false,true,false)==50,"disabled battery frozen");check(HousingRules.Spend(.2,.5,true)==0,"feed drains bounded");check(HousingRules.Spend(50,.5,false)==50,"disabled feed cost");
  check(HousingRules.HoldCharge(false,10)&&!HousingRules.HoldCharge(false,11)&&HousingRules.HoldCharge(true,99)&&!HousingRules.HoldCharge(true,100),"charge hysteresis");check(HousingRules.Step(2,1)==2&&HousingRules.Step(500,1)<=63,"bounded return movement");
  var s=new HousingSettings();s.Validate();check(!HousingRules.Visible(s,false)&&HousingRules.Visible(s,true),"default dock charging only");s.Visibility="Always";check(HousingRules.Visible(s,false),"explicit always-visible dock");s.Visibility="Charging only";check(!HousingRules.Visible(s,false)&&HousingRules.Visible(s,true),"charging-only visibility");s.Enabled=false;check(!HousingRules.Visible(s,true),"disabled dock hidden");
  string dir=Path.Combine(Path.GetTempPath(),"NOVA-housing-"+Guid.NewGuid().ToString("N"));try{string path=Path.Combine(dir,"housing.json");CompanionStorage.Write(path,s);string error;var round=CompanionStorage.Load(path,()=>new HousingSettings(),x=>x.Validate(),out error);check(error==null&&round.Visibility==s.Visibility&&!round.Enabled,"housing round trip");CompanionStorage.Write(path,new HousingSettings());check(CompanionStorage.Read<HousingSettings>(path).Enabled,"atomic replace");File.WriteAllText(path,"invalid");round=CompanionStorage.Load(path,()=>new HousingSettings(),x=>x.Validate(),out error);check(error!=null&&round.Enabled&&File.ReadAllText(path)=="invalid","bad file retained on load");}finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}return count;
 }
}
