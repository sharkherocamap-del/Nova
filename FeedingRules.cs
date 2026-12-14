using System;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Text.RegularExpressions;

namespace Nova {
 public enum FeedKind { Empty, Document, Text, Ask, Invalid }
 public static class FeedingRules {
  public const int MaxText=500;
  static readonly Regex Shape=new Regex(@"\A[A-Za-z0-9]{2,4}-[A-Za-z0-9]+\z",RegexOptions.CultureInvariant);
  public static FeedKind Classify(string input,bool force,out string value){
   value=null;if(input==null)return FeedKind.Empty;
   if(input.Length>4096)return FeedKind.Invalid;
   string t=input.Trim();if(t.Length==0)return FeedKind.Empty;if(t.Length>MaxText)return FeedKind.Invalid;
   for(int i=0;i<t.Length;i++){
    char ch=t[i];if(char.IsControl(ch)&&ch!='\r'&&ch!='\n'&&ch!='\t')return FeedKind.Invalid;
    if(char.IsHighSurrogate(ch)){if(i+1>=t.Length||!char.IsLowSurrogate(t[++i]))return FeedKind.Invalid;}else if(char.IsLowSurrogate(ch))return FeedKind.Invalid;
   }
   value=t;if(force)return FeedKind.Ask;
   if(!Shape.IsMatch(t))return FeedKind.Text;
   // Too-long identifiers must never silently go to public search.
   if(!DocumentLookup.TryNumber(t,out _))return FeedKind.Invalid;
   return t.Substring(t.IndexOf('-')+1).Any(ch=>ch>='0'&&ch<='9')?FeedKind.Document:FeedKind.Ask;
  }
  public static readonly string[] Providers={"Google","Bing","DuckDuckGo","Custom"};
  public static bool ValidCustom(string template){
   if(string.IsNullOrWhiteSpace(template)||template.Length>2048||template.Any(ch=>char.IsControl(ch)||char.IsWhiteSpace(ch))||template.Contains("\\"))return false;
   const string token="{Query}";int index=template.IndexOf(token,StringComparison.Ordinal);if(index<0||index!=template.LastIndexOf(token,StringComparison.Ordinal))return false;
   int query=template.IndexOf('?');if(query<0||index<=query||template.IndexOf('#')>=0)return false;
   string sample=template.Replace(token,"NOVAQUERY");Uri uri;
   return sample.IndexOfAny(new[]{'{','}'})<0&&Uri.TryCreate(sample,UriKind.Absolute,out uri)&&uri.Scheme==Uri.UriSchemeHttps&&uri.Host.Length>0&&uri.UserInfo.Length==0&&uri.Query.Contains("NOVAQUERY");
  }
  public static Uri SearchUri(string input,string provider,string custom){
   string t;var kind=Classify(input,false,out t);if(kind==FeedKind.Invalid||kind==FeedKind.Empty)throw new ArgumentException("Invalid search text.");
   string template;switch(provider){case "Google":template="https://www.google.com/search?q={Query}";break;case "Bing":template="https://www.bing.com/search?q={Query}";break;case "DuckDuckGo":template="https://duckduckgo.com/?q={Query}";break;case "Custom":if(!ValidCustom(custom))throw new ArgumentException("Invalid search template.");template=custom;break;default:throw new ArgumentException("Unknown provider.");}
   return new Uri(template.Replace("{Query}",Uri.EscapeDataString(t)),UriKind.Absolute);
  }
 }
 [DataContract] public sealed class FeedingSettings {
  [DataMember(IsRequired=true)] public bool Enabled=true;
  [DataMember(IsRequired=true)] public bool RecognizeDocuments=true;
  [DataMember(IsRequired=true)] public bool WebSearch=true;
  [DataMember(IsRequired=true)] public bool ShiftOverride=true;
  [DataMember(IsRequired=true)] public string Provider="Google";
  [DataMember(IsRequired=true)] public string CustomTemplate="";
  [DataMember(IsRequired=true)] public bool SearchConsent=false;
  public FeedingSettings Copy(){return (FeedingSettings)MemberwiseClone();}
  public void Validate(){if(!FeedingRules.Providers.Contains(Provider)||CustomTemplate==null||CustomTemplate.Length>2048||(Provider=="Custom"&&!FeedingRules.ValidCustom(CustomTemplate)))throw new ArgumentException("Invalid search provider configuration.");}
 }
 public sealed class FeedingSettingsStore {
  readonly string path;static readonly DataContractJsonSerializer Codec=new DataContractJsonSerializer(typeof(FeedingSettings));
  public FeedingSettingsStore(string directory){path=Path.Combine(directory,"feeding-settings.json");}
  public FeedingSettings Load(){try{using(var stream=File.OpenRead(path)){if(stream.Length==0||stream.Length>16384)throw new InvalidDataException("Invalid feeding settings size.");var value=(FeedingSettings)Codec.ReadObject(stream);if(value==null)throw new InvalidDataException("Missing feeding settings.");value.Validate();return value;}}catch(FileNotFoundException){return new FeedingSettings();}catch(DirectoryNotFoundException){return new FeedingSettings();}}
  public void Save(FeedingSettings value){value.Validate();Directory.CreateDirectory(Path.GetDirectoryName(path));string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";try{using(var stream=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){Codec.WriteObject(stream,value);stream.Flush(true);}if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);}finally{try{if(File.Exists(tmp))File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}}
 }
}
