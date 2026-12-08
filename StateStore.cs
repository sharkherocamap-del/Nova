using System;
using System.IO;
using System.Runtime.Serialization.Json;
using System.Collections.Generic;
using System.Linq;

namespace Nova {
// A single writer (the UI dispatcher) owns this store. A failed read never
// causes an unvalidated primary file to overwrite a known-good backup.
public sealed class StateStore {
 readonly string path;
 bool trusted;
 public string RecoveryMessage {get;private set;}
 public StateStore(string path){this.path=Path.GetFullPath(path);}
 public State Load(DateTime now){
  trusted=false;RecoveryMessage=null;var errors=new List<string>();
  var candidates=new List<string>{path,path+".bak",path+".previous"};
  try{var daily=Path.Combine(Path.GetDirectoryName(path),"DailyBackups");if(Directory.Exists(daily))candidates.AddRange(Directory.GetFiles(daily,"NOVA-????????.json").Where(x=>ReleaseRules.IsDailyBackupName(Path.GetFileName(x))).OrderByDescending(x=>x,StringComparer.Ordinal));}catch(IOException ex){errors.Add("Daily backups: "+ex.Message);}catch(UnauthorizedAccessException ex){errors.Add("Daily backups: "+ex.Message);}
  foreach(string candidate in candidates){
   if(!File.Exists(candidate))continue;
   try{var state=BackupData.Read(candidate,now);trusted=candidate==path;
    if(!trusted)RecoveryMessage="Recovered task data from "+Path.GetFileName(candidate)+". Any unreadable primary file will be archived before saving.";
    return state;
   }catch(Exception ex){errors.Add(Path.GetFileName(candidate)+": "+ex.Message);}
  }
  if(errors.Count>0)RecoveryMessage="No valid NOVA data file could be read. Starting with an empty workspace. Existing files are retained; restore a known-good backup if available.\n"+string.Join("\n",errors);
  var fresh=new State();fresh.Normalize(now);return fresh;
 }
 public void Save(State state){
  Directory.CreateDirectory(Path.GetDirectoryName(path));
  string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
  try{
   using(var stream=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){
    new DataContractJsonSerializer(typeof(State)).WriteObject(stream,state);
    if(stream.Length>BackupData.MaxBytes)throw new InvalidDataException("Task data exceeds the 32 MB recovery limit. Export or archive completed tasks.");
    stream.Flush(true);
   }
   if(File.Exists(path)){
    // A prior failed load means the original must not replace the backup.
    if(!trusted){string archive=path+".recovery-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N");File.Copy(path,archive,false);File.Replace(tmp,path,null);}
    else File.Replace(tmp,path,path+".bak");
   }else File.Move(tmp,path);
   trusted=true;
  }finally{try{if(File.Exists(tmp))File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}
 }
}
}
