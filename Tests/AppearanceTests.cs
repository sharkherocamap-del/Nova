using System;
using System.IO;
using Nova;
static class AppearanceTests {
 public static int Run(){int n=0;Action<bool,string> check=(ok,label)=>{if(!ok)throw new Exception("FAIL: "+label);n++;Console.WriteLine("PASS: "+label);};
  foreach(string name in AppearanceRules.Presets){var p=AppearanceRules.Preset(name);p.Validate();check(p.Enabled,"valid preset "+name);}
  var structures=new System.Collections.Generic.HashSet<string>();foreach(string name in AppearanceRules.Presets){var a=AppearanceRules.Preset(name);structures.Add(a.Shape+"|"+a.Eye+"|"+a.Ear+"|"+a.Antenna+"|"+a.Accessory+"|"+a.Visor);}check(structures.Count==AppearanceRules.Presets.Length,"nine structurally distinct built-in presets");
  foreach(string shape in AppearanceRules.Shapes)foreach(string material in AppearanceRules.Materials)foreach(string eye in AppearanceRules.Eyes){var a=new RobotAppearance{Enabled=true,Shape=shape,Material=material,Eye=eye};a.Validate();}check(true,"210 appearance combinations validate");
  check(!AppearanceRules.ValidName("../test")&&!AppearanceRules.ValidName("CON.txt")&&!AppearanceRules.ValidName("a/b")&&AppearanceRules.ValidName("My NOVA"),"safe preset names");check(AppearanceRules.FrameInterval(12,30)==34&&AppearanceRules.FrameInterval(100,60)==100,"frame cap preserves adaptive idle");check(Math.Abs(AppearanceRules.SignedPower(-.5,.5)+Math.Sqrt(.5))<.0001,"signed mesh power");
  var x=new RobotAppearance();var y=x.Copy();y.Enabled=true;check(x.Key!=y.Key&&!x.Enabled,"appearance copy / cache key");bool invalid=false;try{x.EyeColor="bad";x.Validate();}catch(ArgumentException){invalid=true;}check(invalid,"invalid color rejected");
  string dir=Path.Combine(Path.GetTempPath(),"NOVA-workshop-"+Guid.NewGuid().ToString("N"));try{var a=AppearanceRules.Preset("Galaxy");string path=Path.Combine(dir,"preset.json");CompanionStorage.Write(path,a);var b=CompanionStorage.Read<RobotAppearance>(path);b.Validate();check(a.Key==b.Key,"appearance JSON roundtrip");check(!File.ReadAllText(path).Contains("DocumentNumber"),"appearance export excludes URLs");}finally{if(Directory.Exists(dir))Directory.Delete(dir,true);}return n;
 }
}
