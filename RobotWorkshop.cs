using System;
using System.IO;
using System.Windows;
namespace Nova {
 partial class Robot {
  RobotAppearance appearance=new RobotAppearance();string appearanceError;
  string AppearancePath {get{return Path.Combine(Path.GetDirectoryName(c.PathName),"appearance.json");}}
  public string PresetDirectory {get{return Path.Combine(Path.GetDirectoryName(c.PathName),"Presets");}}
  public RobotAppearance CurrentAppearance {get{return appearance.Copy();}}
  public string AppearanceError {get{return appearanceError;}}
  void InitWorkshop(){appearance=CompanionStorage.Load(AppearancePath,()=>new RobotAppearance(),a=>a.Validate(),out appearanceError);Head.CustomAppearance=appearance;}
  double EffectiveRobotSize(){return appearance.Enabled?appearance.Size:c.S.RobotSize;}
  public bool SaveWorkshop(RobotAppearance next,out string error){error=null;if(DocumentInteraction){error="Finish or cancel the current feeding interaction first.";return false;}try{next.Validate();CompanionStorage.Write(AppearancePath,next);}catch(Exception ex) when(CompanionStorage.IsError(ex)){error=ex.Message;return false;}appearance=next.Copy();appearanceError=null;Head.CustomAppearance=appearance;ApplyAppearance();RefreshHousing();return true;}
  public void SaveAppearancePreset(string name,RobotAppearance value){if(!AppearanceRules.ValidName(name))throw new ArgumentException("Invalid preset name.");value.Validate();CompanionStorage.Write(Path.Combine(PresetDirectory,name+".json"),value);}
  public RobotAppearance ReadAppearancePreset(string path){var value=CompanionStorage.Read<RobotAppearance>(path);value.Validate();return value;}
 }
}
