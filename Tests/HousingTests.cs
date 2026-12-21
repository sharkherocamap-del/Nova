using System;
using System.IO;
using Nova;
static class HousingTests {
 public static int Run(){int count=0;Action<bool,string> check=(ok,n)=>{if(!ok)throw new Exception("FAIL: "+n);count++;Console.WriteLine("PASS: "+n);};
  double p=0;for(int i=0;i<1799;i++)p=HousingRules.Advance(p,1,true,EnergyActivity.Charging);check(p<100,"not full before 30 minutes");p=HousingRules.Advance(p,1,true,EnergyActivity.Charging);check(p==100,"empty to full in 30 minutes");
  p=50;for(int i=0;i<900;i++)p=HousingRules.Advance(p,1,true,EnergyActivity.Charging);check(p==100,"50 percent to full in 15 minutes");
  p=100;for(int i=0;i<600;i++)p=HousingRules.Advance(p,1,true,EnergyActivity.Idle);check(Math.Abs(p-99)<.0001,"home idle drain");
  p=100;for(int i=0;i<60;i++)p=HousingRules.Advance(p,1,true,EnergyActivity.Wandering);check(Math.Abs(p-99)<.0001,"wander drain");
  p=100;for(int i=0;i<600;i++)p=HousingRules.Advance(p,1,true,EnergyActivity.Working);check(Math.Abs(p-97.5)<.0001,"tracked work drain");
  p=100;for(int i=0;i<600;i++)p=HousingRules.Advance(p,1,true,EnergyActivity.Away);check(Math.Abs(p-98)<.0001,"away drain");
  check(HousingRules.Advance(50,100000,true,EnergyActivity.Charging)<51,"long gaps capped");check(HousingRules.Advance(50,1,false,EnergyActivity.Charging)==50,"disabled battery frozen");check(HousingRules.Spend(.2,.5,true)==0,"feed drains bounded");check(HousingRules.Spend(50,.5,false)==50,"disabled feed cost");
  check(HousingRules.HoldCharge(false,10,false)&&!HousingRules.HoldCharge(false,11,false)&&HousingRules.HoldCharge(false,20,true)&&!HousingRules.HoldCharge(false,20,false)&&!HousingRules.HoldCharge(false,21,true)&&HousingRules.HoldCharge(true,99,true)&&!HousingRules.HoldCharge(true,100,true),"charge thresholds and hysteresis");
  check(HousingRules.Step(2,1)==2&&HousingRules.Step(500,1)<=63,"bounded return movement");
  var random=new Random(321);var date=new DateTime(2026,12,18);var energy=new CompanionEnergy();
  check(energy.BeginDay(date,random)&&energy.Percent>=45&&energy.Percent<=90,"first daily random battery");
  energy.Percent=27.5;energy.ChargeCycle=true;check(!energy.BeginDay(date.AddHours(20),random)&&energy.Percent==27.5&&energy.ChargeCycle,"same day preserves actual energy and charge session");
  check(!energy.BeginDay(date.AddDays(-1),random)&&energy.Percent==27.5,"clock rollback cannot reroll");
  check(energy.BeginDay(date.AddDays(1),random)&&energy.Percent>=45&&energy.Percent<=90&&!energy.ChargeCycle,"next local day random battery and unlatch prior cycle");
  bool dailyRange=true;for(int day=2;day<1002;day++){dailyRange &= energy.BeginDay(date.AddDays(day),random)&&energy.Percent>=45&&energy.Percent<=90;}
  check(dailyRange,"1000 daily random values bounded");
  var s=new HousingSettings();s.Validate();check(!HousingRules.Visible(s,false)&&HousingRules.Visible(s,true),"default dock charging only");s.Visibility="Always";check(HousingRules.Visible(s,false),"explicit always-visible dock");s.Visibility="Charging only";check(!HousingRules.Visible(s,false)&&HousingRules.Visible(s,true),"charging-only visibility");s.Enabled=false;check(!HousingRules.Visible(s,true),"disabled dock hidden");
  string dir=Path.Combine(Path.GetTempPath(),"NOVA-housing-"+Guid.NewGuid().ToString("N"));try{string path=Path.Combine(dir,"housing.json");
   string energyPath=Path.Combine(dir,"companion-state.json");energy.ChargeCycle=true;CompanionStorage.Write(energyPath,energy);var persisted=CompanionStorage.Read<CompanionEnergy>(energyPath);
   check(persisted.EnergyDay==energy.EnergyDay&&persisted.Percent==energy.Percent&&persisted.ChargeCycle&&!persisted.BeginDay(date.AddDays(1001),random),"daily date and battery round trip");
   File.WriteAllText(energyPath,"{\"Percent\":42}");var legacy=CompanionStorage.Read<CompanionEnergy>(energyPath);legacy.Validate();check(legacy.Percent==42&&legacy.EnergyDay==null&&legacy.BeginDay(date,random),"legacy percent-only storage migrates");
   CompanionStorage.Write(path,s);string error;var round=CompanionStorage.Load(path,()=>new HousingSettings(),x=>x.Validate(),out error);check(error==null&&round.Visibility==s.Visibility&&!round.Enabled,"housing round trip");CompanionStorage.Write(path,new HousingSettings());check(CompanionStorage.Read<HousingSettings>(path).Enabled,"atomic replace");File.WriteAllText(path,"invalid");round=CompanionStorage.Load(path,()=>new HousingSettings(),x=>x.Validate(),out error);check(error!=null&&round.Enabled&&File.ReadAllText(path)=="invalid","bad file retained on load");}finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}return count;
 }
}
