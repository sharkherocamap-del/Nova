using System;
using System.Collections.Generic;
using System.IO;
using Nova;

static class DocumentDropTests {
 static int count;
 static void Check(bool ok,string name){if(!ok)throw new Exception("FAIL: Document drop: "+name);count++;Console.WriteLine("PASS: Document drop: "+name);}
 static readonly string[] Templates={"http://ap.example.test/document/{DocumentNumber}","http://eu.example.test/document/{DocumentNumber}","http://am.example.test/document/{DocumentNumber}"};
 public static int Run(){count=0;string number,template;
  Check(DocumentLookup.TryNumber("  00123456\r\n",out number)&&number=="00123456","trim and preserve leading zeros");
  Check(DocumentLookup.TryNumber("ABC-123_4.5",out number)&&number=="ABC-123_4.5","safe identifier characters");
  foreach(string invalid in new[]{null,""," ","https://example.test/abc","../secret","a/b","a\\b","a?b","a#b","a%2Fb","two words","a\nb","a..b","a.","<script>",new string('1',129)})Check(!DocumentLookup.TryNumber(invalid,out number),"reject unsafe or invalid identifier");
  Check(DocumentLookup.TryTemplate(Templates[0],out template)&&template==Templates[0],"valid template");
  foreach(string bad in new[]{"ftp://ap.example.test/document/{DocumentNumber}","http://user:password@ap.example.test/document/{DocumentNumber}","http://ap.example.test/document/{DocumentNumber}?x=1","http://ap.example.test/document/{DocumentNumber}/more","http://ap.example.test/document/no-placeholder","http://ap.example.test/{DocumentNumber}/{DocumentNumber}"})Check(!DocumentLookup.TryTemplate(bad,out template),"reject unsafe template");
  Check(DocumentLookup.BuildUri(Templates[0],"00123").AbsoluteUri=="http://ap.example.test/document/00123","exact URL and leading zeros");
  var opened=new List<Uri>();var navigation=new DocumentNavigation(Templates,"00123");
  Check(navigation.HasNext&&navigation.Opened==0&&opened.Count==0,"new session does not open or probe anything");
  Check(navigation.OpenNext(opened.Add)&&opened.Count==1&&opened[0].Host=="ap.example.test","first drop opens only AP");
  Check(navigation.HasNext&&navigation.OpenNext(opened.Add)&&opened.Count==2&&opened[1].Host=="eu.example.test","explicit retry opens EU only");
  Check(navigation.OpenNext(opened.Add)&&opened.Count==3&&opened[2].Host=="am.example.test","explicit retry opens AM only");
  Check(!navigation.HasNext&&!navigation.OpenNext(opened.Add)&&opened.Count==3,"exhausted sequence never wraps");
  Check(opened.TrueForAll(uri=>uri.AbsolutePath.EndsWith("/00123",StringComparison.Ordinal)),"all candidates preserve the same identifier");
  var retry=new DocumentNavigation(Templates,"ABC-123");bool failed=false;
  try{retry.OpenNext(uri=>{throw new InvalidOperationException("simulated shell failure");});}catch(InvalidOperationException){failed=true;}
  Check(failed&&retry.Opened==0,"failed shell launch does not advance");
  Check(retry.OpenNext(opened.Add)&&opened[3].Host=="ap.example.test","new drop resets to AP");
  var single=new DocumentNavigation(new[]{Templates[1]},"123");Check(single.OpenNext(opened.Add)&&!single.HasNext&&opened[4].Host=="eu.example.test","one configured server works");
  var empty=new DocumentNavigation(new string[0],"123");Check(!empty.HasNext&&!empty.OpenNext(opened.Add),"empty configuration cannot launch");
  string path=Path.Combine(Path.GetTempPath(),"nova-doc-test-"+Guid.NewGuid().ToString("N")+".txt");try{Check(DocumentLookup.LoadTemplates(path).Length==0,"missing configuration disables feature");File.WriteAllLines(path,new[]{"# comment",Templates[0],"",Templates[1],Templates[2]});Check(DocumentLookup.LoadTemplates(path).Length==3,"load three local templates");File.WriteAllText(path,"http://invalid.example.test/no-placeholder");bool rejected=false;try{DocumentLookup.LoadTemplates(path);}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid configuration fails closed");}finally{File.Delete(path);}
  var eat=new DocumentEatSequence();var delayed=new DocumentNavigation(Templates,"123");int launches=0;
  eat.Start();Check(eat.Active&&eat.Mouth==1&&delayed.NextLabel=="AP","drop starts with open mouth and AP pending");
  for(int i=0;i<9;i++)Check(!eat.Advance(.033),"no browser launch during eating");
  Check(eat.Elapsed<.30&&!eat.Smiling,"eat phase");
  while(eat.Elapsed<.50)eat.Advance(.033);
  Check(eat.Active&&!eat.Smiling&&eat.Mouth>=0&&eat.Mouth<=1,"chew phase");
  while(eat.Elapsed<.93)eat.Advance(.033);
  Check(eat.Active&&eat.Smiling&&eat.Mouth==0&&launches==0,"visible smile precedes launch");
  while(eat.Active)if(eat.Advance(.033))delayed.OpenNext(uri=>launches++);
  Check(launches==1&&delayed.NextLabel=="EU"&&!eat.Advance(1),"exactly one launch at end of animation");
  delayed.OpenNext(uri=>launches++);Check(delayed.NextLabel=="AM"&&launches==2,"next server label EU then AM");
  delayed.OpenNext(uri=>launches++);Check(delayed.NextLabel==""&&launches==3,"no next label after AM");
  eat.Start();Check(!eat.Advance(60)&&eat.Elapsed<=.08,"stalled UI cannot skip animation");eat.Cancel();Check(!eat.Active&&!eat.Advance(60)&&eat.Mouth==0,"cancelled animation cannot launch");
  eat.Start();Check(eat.Elapsed==0&&eat.Mouth==1,"new drop resets animation");eat.Cancel();
  Check(new DocumentNavigation(new[]{"https://docs.example.test/document/{DocumentNumber}"},"123").NextLabel=="Server 1","generic host label");
  Check(!DocumentLookup.TryTemplate("https://example.test/a\nb/{DocumentNumber}",out template),"reject multiline template");
  bool badSettings=false;try{new DocumentSettings(true,new string[0]);}catch(ArgumentException){badSettings=true;}
  Check(badSettings,"cannot enable without URLs");
  badSettings=false;try{new DocumentSettings(false,new[]{Templates[0],Templates[0]});}catch(ArgumentException){badSettings=true;}
  Check(badSettings,"duplicate URL rejected");
  var configured=new DocumentSettings(true,new[]{Templates[0],"",Templates[2]});
  Check(configured.Enabled&&configured.Templates.Length==2&&configured.Templates[1]==Templates[2],"blank slots skipped in order");
  var copy=configured.Templates;copy[0]="bad";Check(configured.Templates[0]==Templates[0],"settings immutable outside constructor");
  string settingsDir=Path.Combine(Path.GetTempPath(),"nova-document-settings-"+Guid.NewGuid().ToString("N"));
  Directory.CreateDirectory(settingsDir);
  try{
   var store=new DocumentSettingsStore(settingsDir);
   string legacyPath=Path.Combine(settingsDir,"document-servers.txt"), encryptedPath=Path.Combine(settingsDir,"document-settings.dat");
   var fresh=store.Load();Check(!fresh.Enabled&&fresh.Templates.Length==0&&!File.Exists(encryptedPath),"fresh install has no defaults");
   File.WriteAllLines(legacyPath,Templates);
   var migrated=store.Load();Check(migrated.Enabled&&migrated.Templates.Length==3&&migrated.Templates[1]==Templates[1]&&File.Exists(encryptedPath)&&File.Exists(legacyPath),"one-time migration keeps original");
   Check(!System.Text.Encoding.UTF8.GetString(File.ReadAllBytes(encryptedPath)).Contains(Templates[0]),"no plaintext URL in encrypted file");
   File.WriteAllText(legacyPath,Templates[2]);
   var reread=store.Load();Check(reread.Templates.Length==3&&reread.Templates[0]==Templates[0],"encrypted settings take precedence over legacy");
   store.Save(new DocumentSettings(false,Templates));var disabled=store.Load();Check(!disabled.Enabled&&disabled.Templates.Length==3,"disable retains configured URLs");
   store.Save(new DocumentSettings(false,new string[0]));var cleared=store.Load();Check(!cleared.Enabled&&cleared.Templates.Length==0,"cleared settings do not re-import legacy");
   File.WriteAllBytes(encryptedPath,new byte[]{1,2,3});bool corrupt=false;
   try{store.Load();}catch(System.Security.Cryptography.CryptographicException){corrupt=true;}catch(InvalidDataException){corrupt=true;}
   Check(corrupt,"corrupt encrypted settings fail closed even if legacy exists");
   store.Save(configured);var repaired=store.Load();Check(repaired.Enabled&&repaired.Templates.Length==2&&repaired.Templates[1]==Templates[2],"explicit save repairs unreadable configuration");
   File.Delete(legacyPath);Check(store.Load().Enabled,"encrypted settings survive legacy removal");
  }finally{Directory.Delete(settingsDir,true);}
  return count;
 }
}
