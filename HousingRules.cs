using System;
using System.Runtime.Serialization;
namespace Nova {
 [DataContract] public sealed class HousingSettings {
  [DataMember(IsRequired=true)] public bool Enabled=true;
  [DataMember(IsRequired=true)] public bool Battery=true;
  [DataMember(IsRequired=true)] public bool Locked=false;
  [DataMember(IsRequired=true)] public string Style="Standard";
  [DataMember(IsRequired=true)] public string Visibility="Charging only";
  [DataMember(IsRequired=true)] public string Color="#35D9FF";
  [DataMember(IsRequired=true)] public string Secondary="#344A64";
  [DataMember(IsRequired=true)] public int Size=100;
  [DataMember(IsRequired=true)] public int Opacity=100;
  [DataMember(IsRequired=true)] public bool SyncColors=false;
  [DataMember(IsRequired=true)] public string Lighting="Breathing";
  [DataMember(IsRequired=true)] public bool Decorations=true;
  public HousingSettings Copy(){return (HousingSettings)MemberwiseClone();}
  public void Validate(){if(Array.IndexOf(HousingRules.Styles,Style)<0||Array.IndexOf(HousingRules.Visibilities,Visibility)<0||Array.IndexOf(HousingRules.Lights,Lighting)<0||!HousingRules.ValidColor(Color)||!HousingRules.ValidColor(Secondary)||Size<70||Size>150||Opacity<20||Opacity>100)throw new ArgumentException("Invalid housing configuration.");}
 }
 [DataContract] public sealed class CompanionEnergy {
  [DataMember(IsRequired=true)] public double Percent=100;
  public void Validate(){if(double.IsNaN(Percent)||double.IsInfinity(Percent)||Percent<0||Percent>100)throw new ArgumentException("Invalid energy level.");}
 }
 // Cosmetic, rate-limited messages; not a behavior owner or a new timer.
 public sealed class ChargingNoticeSchedule {
  public const double InitialDelay=10,Interval=120,Duration=4;
  bool eligibleBefore;double next,until;
  public bool Tick(double now,bool eligible){
   if(!eligible){eligibleBefore=false;until=0;return false;}
   if(!eligibleBefore){eligibleBefore=true;next=Math.Max(next,now+InitialDelay);}
   if(now>=next){until=now+Duration;next=now+Interval;}
   return now<until;
  }
 }
 public static class HousingRules {
  public static readonly string[] Styles={"Standard","Cyberpunk","Capsule","Home"},Visibilities={"Always","Charging only","Hidden"},Lights={"Static","Breathing","Rainbow"};
  // Normalized landing surface, matched by DockArt in every design.
  public static double LandingFraction(string style){return style=="Capsule"?.82:style=="Home"?.80:style=="Cyberpunk"?.60:.30;}
  public static bool ValidColor(string s){return s!=null&&System.Text.RegularExpressions.Regex.IsMatch(s,@"\A#[0-9A-Fa-f]{6}\z");}
  public static double Bound(double p){return double.IsNaN(p)||double.IsInfinity(p)?100:Math.Max(0,Math.Min(100,p));}
  public static double Advance(double p,double seconds,bool enabled,bool charging,bool wandering){if(!enabled||double.IsNaN(seconds)||double.IsInfinity(seconds)||seconds<=0)return Bound(p);return Bound(p+Math.Min(2,seconds)/60*(charging?2:wandering?-1:-.1));}
  public static double Spend(double p,double cost,bool enabled){return Bound(enabled?p-Math.Max(0,cost):p);}
  public static bool HoldCharge(bool held,double p){return p<=10||(held&&p<100);}
  public static bool Visible(HousingSettings s,bool charging){return s.Enabled&&s.Visibility!="Hidden"&&(s.Visibility=="Always"||charging);}
  public static double Step(double distance,double seconds){return Math.Min(Math.Max(0,distance),420*Math.Max(0,Math.Min(.15,seconds)));}
 }
}
