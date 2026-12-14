using System;
using System.IO;
using Nova;
static class FeedingTests {
 static int count;
 static void Check(bool ok,string name){if(!ok)throw new Exception("FAIL: Feeding: "+name);count++;Console.WriteLine("PASS: Feeding: "+name);}
 public static int Run(){count=0;string value;
  foreach(var text in new[]{"923-3030","EC-A00EL0000","948-A1X1","ABCD-X001","ec-a00el0000","00-0001","ISO-9001"}){Check(FeedingRules.Classify(text,false,out value)==FeedKind.Document&&value==text,"document: "+text);Check(FeedingRules.Classify(text,true,out value)==FeedKind.Ask,"forced choice: "+text);}
  foreach(var text in new[]{"EC-ABCDE","Wi-Fi","USB-C","923-ABC","Test-Device"})Check(FeedingRules.Classify(text,false,out value)==FeedKind.Ask,"ambiguous: "+text);
  foreach(var text in new[]{"EtherNet-IP","DHCP Server","192.168.2.2","00.01.05","A-123","ABCDE-123","AB-CD-123","https://example.test/?a=b","kiểm tra thiết bị","a\nb"}){Check(FeedingRules.Classify(text,false,out value)==FeedKind.Text,"text: "+text);Check(FeedingRules.Classify(text,true,out value)==FeedKind.Ask,"force text choice");}
  Check(FeedingRules.Classify("  00-001\r\n",false,out value)==FeedKind.Document&&value=="00-001","trim without rewriting identifier");
  foreach(var text in new[]{null,""," \r\n"})Check(FeedingRules.Classify(text,true,out value)==FeedKind.Empty,"empty never launches");
  foreach(var text in new[]{new string('x',501),"AB-"+new string('1',126),"bad\0text","x\uD800"})Check(FeedingRules.Classify(text,false,out value)==FeedKind.Invalid,"invalid/oversize rejected");
  Check(FeedingRules.Classify(new string('x',500),false,out value)==FeedKind.Text,"500 character limit inclusive");
  var uri=FeedingRules.SearchUri("a & b#? + tiếng Việt","Google","");Check(uri.Host=="www.google.com"&&Uri.UnescapeDataString(uri.Query.Substring(3))=="a & b#? + tiếng Việt"&&uri.Fragment=="","UTF-8 search round trip and no query injection");
  Check(FeedingRules.SearchUri("A B","Bing","").Host=="www.bing.com","Bing");Check(FeedingRules.SearchUri("A B","DuckDuckGo","").Host=="duckduckgo.com","DuckDuckGo");
  const string custom="https://search.example.test/find?q={Query}&lang=en";
  Check(FeedingRules.ValidCustom(custom)&&FeedingRules.SearchUri("x&admin=1","Custom",custom).Query=="?q=x%26admin%3D1&lang=en","custom provider encoded");
  foreach(var bad in new[]{"http://search.example.test/?q={Query}","file:///C:/?q={Query}","https://u:p@search.example.test/?q={Query}","https://{Query}.example.test/?x=1","https://search.example.test/?q={Query}#{Query}","https://search.example.test/?q={Query}&x={Query}","https://search.example.test/?q=x"})Check(!FeedingRules.ValidCustom(bad),"reject unsafe custom template");
  string dir=Path.Combine(Path.GetTempPath(),"nova-feed-test-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(dir);
  try{var store=new FeedingSettingsStore(dir);var fresh=store.Load();Check(fresh.Enabled&&fresh.WebSearch&&fresh.ShiftOverride&&fresh.RecognizeDocuments&&!fresh.SearchConsent&&fresh.Provider=="Google","fresh defaults with no consent");fresh.WebSearch=false;fresh.ShiftOverride=false;fresh.Provider="Custom";fresh.CustomTemplate=custom;store.Save(fresh);var loaded=store.Load();Check(!loaded.WebSearch&&!loaded.ShiftOverride&&loaded.CustomTemplate==custom&&!loaded.SearchConsent,"settings round trip");loaded.Provider="Bing";loaded.SearchConsent=true;store.Save(loaded);Check(store.Load().SearchConsent&&store.Load().Provider=="Bing","atomic settings replacement");Check(!File.ReadAllText(Path.Combine(dir,"feeding-settings.json")).Contains("EC-A00EL0000"),"no feeding history");}
  finally{Directory.Delete(dir,true);}
  return count;
 }
}
