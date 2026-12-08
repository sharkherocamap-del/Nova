using System;
using System.Linq;

namespace Nova {
// Local cosmetic progression. No background work, AI, network or decay.
public static class Pet {
 public static readonly string[] Accessories={"None","Bow","Halo","Crown","Star pin"};
 public static int Required(string item){switch(item){case "Halo":return 5;case "Aurora":return 10;case "Crown":return 15;case "Star pin":return 25;case "Solar":return 30;default:return 0;}}
 public static bool Unlocked(State s,string item){return (Accessories.Contains(item)||Personality.Skins.Contains(item))&&s.PetCompletions>=Required(item);}
 public static string[] AvailableAccessories(State s){return Accessories.Where(x=>Unlocked(s,x)).ToArray();}
 public static string[] AvailableSkins(State s){return Personality.Skins.Where(x=>Unlocked(s,x)).ToArray();}
 public static void Normalize(State s){
  // Import historical completed tasks once. Do not invent completion dates.
  if(!s.PetInitialized){s.PetCompletions=s.Tasks.Count(x=>x.Done);foreach(var t in s.Tasks.Where(x=>x.Done))t.PetCredited=true;s.PetHappiness=(int)(50+Math.Min(50L,s.PetCompletions*5L));s.PetInitialized=true;}
  s.PetCompletions=Math.Max(0,s.PetCompletions);s.PetHappiness=Math.Max(0,Math.Min(100,s.PetHappiness));
  if(!Accessories.Contains(s.PetAccessory)||!Unlocked(s,s.PetAccessory))s.PetAccessory="None";
  if(!Personality.Skins.Contains(s.Skin)||!Unlocked(s,s.Skin))s.Skin="Pearl";
 }
 public static bool Reward(State s,Mission t){if(!t.Done||t.PetCredited)return false;t.PetCredited=true;if(s.PetCompletions<int.MaxValue)s.PetCompletions++;s.PetHappiness=Math.Min(100,s.PetHappiness+8);return true;}
 // Greetings are optional, once per local calendar day, not a streak or obligation.
 public static bool Greet(State s,DateTime now){if(s.PetLastGreet.HasValue&&s.PetLastGreet.Value.Date>=now.Date)return false;s.PetLastGreet=now.Date;s.PetHappiness=Math.Min(100,s.PetHappiness+2);return true;}
 public static string MoodName(int value){return value>=85?"Delighted":value>=65?"Happy":"Content";}
 public static string IdleMood(State s,int roll,int fallbackRoll){if(!s.PetAnimations||s.PersonalityMode=="Minimal")return Personality.IdleMood(s.PersonalityMode,fallbackRoll);int threshold=s.PersonalityMode=="Playful"?35:20;if(roll>=threshold)return Personality.IdleMood(s.PersonalityMode,fallbackRoll);if(roll%4==0)return "Scan";if(roll%4==1)return "Blush";if(roll%4==2)return "Bounce";return s.PetHappiness>=65?"Hearts":"Blush";}
}
}
