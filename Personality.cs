using System;
using System.Linq;

namespace Nova {
// Pure logic: no WPF, sound, or system dependencies.
public static class Personality {
 public static readonly string[] Skins={"Pearl","Midnight","Mint","Sunset","Violet","Retro","Aurora","Solar"};
 public static readonly string[] Modes={"Calm","Playful","Minimal"};
 public static readonly string[] Expressions={"Idle","Curious","Happy","Sleepy","LookLeft","LookRight","Yawn","Wink","Excited","Reminder","Overdue","Celebrate","Hearts","Blush","Scan","Bounce","Confused","Wave","Startled","Rush","Relieved","Annoyed"};
 public static void Normalize(State s){if(!Skins.Contains(s.Skin))s.Skin="Pearl";if(!Modes.Contains(s.PersonalityMode))s.PersonalityMode="Calm";s.RobotSize=Math.Max(60,Math.Min(160,s.RobotSize));}
 public static string IdleMood(string mode,int roll){roll=Math.Max(0,Math.Min(99,roll));if(mode=="Minimal")return "Idle";if(mode=="Playful"){if(roll<24)return "Idle";if(roll<40)return "LookLeft";if(roll<55)return "LookRight";if(roll<68)return "Curious";if(roll<80)return "Happy";if(roll<90)return "Wink";if(roll<94)return "Excited";if(roll<97)return "Confused";if(roll<99)return "Wave";return "Yawn";}if(roll<48)return "Idle";if(roll<61)return "LookLeft";if(roll<74)return "LookRight";if(roll<84)return "Curious";if(roll<93)return "Happy";return "Yawn";}
 public static string Resolve(bool suppressed,string alert,bool celebrating,bool hovering,bool reactions,bool animate,string idle){if(suppressed)return "Sleepy";if(alert=="Overdue"||alert=="Reminder")return alert;if(alert=="Greeting")return "Happy";if(celebrating)return "Celebrate";if(hovering&&reactions)return "Curious";return animate?idle:"Idle";}
 public static int IdleDelay(string mode,Random random){return mode=="Playful"?random.Next(3,8):mode=="Minimal"?random.Next(20,31):random.Next(7,15);}
 public static int ExpressionDuration(string mood){return mood=="Idle"?0:(mood=="Yawn"||mood=="Wave")?3:mood=="Wink"?1:2;}
 public static string Greeting(string mode,int roll){string[] calm={"A little mission check!","You have tasks waiting.","Time for a quick check-in."};string[] playful={"Incoming transmission!","Captain, missions await!","Beep boop! Mission check!","Ready for your next mission?"};var a=mode=="Playful"?playful:calm;return mode=="Minimal"?"Task reminder":a[Math.Max(0,roll)%a.Length];}
}
}
