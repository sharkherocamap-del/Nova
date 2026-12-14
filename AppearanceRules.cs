using System;
using System.IO;
using System.Runtime.Serialization;
namespace Nova {
 [DataContract] public sealed class RobotAppearance {
  [DataMember(IsRequired=true)] public bool Enabled=false;
  [DataMember(IsRequired=true)] public string Shape="Round";
  [DataMember(IsRequired=true)] public string Material="Ceramic";
  [DataMember(IsRequired=true)] public string ShellColor="#D9E6F2";
  [DataMember(IsRequired=true)] public string EyeColor="#6FF0FB";
  [DataMember(IsRequired=true)] public string Accent="#53DFF9";
  [DataMember(IsRequired=true)] public string Visor="Dark glass";
  [DataMember(IsRequired=true)] public string Eye="Classic";
  [DataMember(IsRequired=true)] public string Mouth="Curve";
  [DataMember(IsRequired=true)] public string Ear="Standard";
  [DataMember(IsRequired=true)] public string Antenna="Single";
  [DataMember(IsRequired=true)] public string Accessory="None";
  [DataMember(IsRequired=true)] public bool Ring=false;
  [DataMember(IsRequired=true)] public bool Particles=false;
  [DataMember(IsRequired=true)] public int Glow=65;
  [DataMember(IsRequired=true)] public int MaxFps=30;
  [DataMember(IsRequired=true)] public int Size=100;
  [DataMember(IsRequired=true)] public string Quality="Balanced";
  public RobotAppearance Copy(){return (RobotAppearance)MemberwiseClone();}
  public void Validate(){if(Array.IndexOf(AppearanceRules.Shapes,Shape)<0||Array.IndexOf(AppearanceRules.Materials,Material)<0||Array.IndexOf(AppearanceRules.Visors,Visor)<0||Array.IndexOf(AppearanceRules.Eyes,Eye)<0||Array.IndexOf(AppearanceRules.Mouths,Mouth)<0||Array.IndexOf(AppearanceRules.Ears,Ear)<0||Array.IndexOf(AppearanceRules.Antennas,Antenna)<0||Array.IndexOf(AppearanceRules.Accessories,Accessory)<0||Array.IndexOf(AppearanceRules.Qualities,Quality)<0||!HousingRules.ValidColor(ShellColor)||!HousingRules.ValidColor(EyeColor)||!HousingRules.ValidColor(Accent)||Glow<0||Glow>100||(MaxFps!=15&&MaxFps!=30&&MaxFps!=60)||Size<70||Size>150)throw new ArgumentException("Invalid robot appearance.");}
  public string Key {get{return string.Join("|",new object[]{Enabled,Shape,Material,ShellColor,EyeColor,Accent,Visor,Eye,Mouth,Ear,Antenna,Accessory,Ring,Particles,Glow,MaxFps,Size,Quality});}}
 }
 public static class AppearanceRules {
  public static readonly string[] Shapes={"Round","Oval","Rounded square","Angular","Capsule"},Materials={"Ceramic","Metallic","Chrome","Carbon fiber","Glass","Gold","Matte"},Visors={"Dark glass","Tinted glass","LED matrix","Holographic"},Eyes={"Classic","Round","Anime","Mechanical","Pixel","Narrow"},Mouths={"Curve","Pixel","Mechanical"},Ears={"Standard","Circular","Fins","Headphones","None"},Antennas={"Single","Double","Orb","None"},Accessories={"None","Halo","Bow","Crown","Star pin","Headphones","Glasses"},Qualities={"Low","Balanced","High","Ultra"};
  public static readonly string[] Presets={"Original","Cyberpunk","Golden","Arctic","Inferno","Emerald","Galaxy","Stealth","Sakura"};
  public static RobotAppearance Preset(string name){var a=new RobotAppearance{Enabled=true};switch(name){case "Original":break;case "Cyberpunk":a.ShellColor="#34485A";a.EyeColor="#83E8F7";a.Accent="#A78CF0";a.Material="Metallic";a.Shape="Rounded square";a.Visor="Tinted glass";a.Eye="Round";a.Ear="Headphones";a.Antenna="None";a.Glow=45;a.Ring=true;break;case "Golden":a.ShellColor="#D8BC83";a.EyeColor="#FFF0BD";a.Accent="#E8BD67";a.Material="Gold";a.Shape="Round";a.Ear="Circular";a.Antenna="None";a.Accessory="Halo";a.Glow=40;break;case "Arctic":a.ShellColor="#DCEEF3";a.EyeColor="#8DDEFF";a.Accent="#6EB7E1";a.Material="Ceramic";a.Shape="Oval";a.Eye="Round";a.Ear="Standard";a.Antenna="Orb";a.Glow=48;break;case "Inferno":a.ShellColor="#A34F54";a.EyeColor="#FFBA88";a.Accent="#F48B69";a.Material="Metallic";a.Shape="Round";a.Ear="Circular";a.Antenna="Double";a.Glow=55;break;case "Emerald":a.ShellColor="#6A9B8E";a.EyeColor="#BCF5D2";a.Accent="#6EDEB5";a.Material="Ceramic";a.Shape="Rounded square";a.Eye="Classic";a.Ear="Circular";a.Antenna="Single";a.Visor="Tinted glass";a.Glow=48;break;case "Galaxy":a.ShellColor="#49436F";a.EyeColor=a.Accent="#BD88FF";a.Shape="Capsule";a.Antenna="Orb";a.Accessory="Halo";a.Visor="Holographic";a.Ring=true;a.Particles=true;break;case "Stealth":a.ShellColor="#48515D";a.EyeColor="#C9DCEB";a.Accent="#8199AE";a.Material="Matte";a.Shape="Capsule";a.Eye="Narrow";a.Ear="Standard";a.Antenna="None";a.Glow=22;break;case "Sakura":a.ShellColor="#D9A5BB";a.EyeColor=a.Accent="#FF8FC7";a.Accessory="Bow";a.Shape="Oval";a.Eye="Anime";a.Ear="Circular";a.Antenna="None";break;default:throw new ArgumentException("Unknown preset.");}return a;}
  public static bool ValidName(string name){return !string.IsNullOrWhiteSpace(name)&&name.Length<=64&&name.Trim()==name&&name!="."&&name!=".."&&!name.EndsWith(".")&&name.IndexOfAny(Path.GetInvalidFileNameChars())<0&&name.IndexOfAny(new[]{'/', '\\',':','*','?','"','<','>','|'})<0&&Array.IndexOf(new[]{"CON","PRN","AUX","NUL","COM1","COM2","COM3","COM4","COM5","COM6","COM7","COM8","COM9","LPT1","LPT2","LPT3","LPT4","LPT5","LPT6","LPT7","LPT8","LPT9"},name.Split('.')[0].ToUpperInvariant())<0;}
  public static double SignedPower(double v,double exponent){return Math.Sign(v)*Math.Pow(Math.Abs(v),exponent);}
  public static int FrameInterval(int current,int max){return Math.Max(current,(int)Math.Ceiling(1000.0/max));}
 }
}
