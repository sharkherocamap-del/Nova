using System;
using System.Collections.Generic;
using System.IO;

namespace Nova {
// Local URL templates; NOVA does not perform network requests.
public static class DocumentLookup {
 public const string Placeholder="{DocumentNumber}";
 public static bool TryNumber(string text,out string number){
  number=null;if(text==null||text.Length>1024)return false;string value=text.Trim();if(value.Length<1||value.Length>128)return false;
  // One document identifier, never a URL, path, query, control character or multiple lines.
  if(!AsciiAlnum(value[0]))return false;
  foreach(char ch in value)if(!AsciiAlnum(ch)&&ch!='-'&&ch!='_'&&ch!='.')return false;
  if(value.Contains("..")||value.EndsWith(".",StringComparison.Ordinal))return false;
  number=value;return true;
 }
 static bool AsciiAlnum(char c){return (c>='0'&&c<='9')||(c>='a'&&c<='z')||(c>='A'&&c<='Z');}
 public static bool TryTemplate(string line,out string template){
  template=null;if(string.IsNullOrWhiteSpace(line))return false;line=line.Trim();
  if(line.Length>2048||System.Linq.Enumerable.Any(line,ch=>char.IsWhiteSpace(ch)||char.IsControl(ch))||!line.EndsWith("/"+Placeholder,StringComparison.Ordinal)||line.IndexOf(Placeholder,StringComparison.Ordinal)!=line.LastIndexOf(Placeholder,StringComparison.Ordinal))return false;
  string sample=line.Substring(0,line.Length-Placeholder.Length)+"NOVA123";Uri uri;
  if(!Uri.TryCreate(sample,UriKind.Absolute,out uri)||(uri.Scheme!=Uri.UriSchemeHttp&&uri.Scheme!=Uri.UriSchemeHttps)||string.IsNullOrEmpty(uri.Host)||uri.UserInfo!=""||uri.Query!=""||uri.Fragment!=""||!uri.AbsolutePath.EndsWith("/NOVA123",StringComparison.Ordinal)||line.IndexOf('\\')>=0||line.IndexOf('{')!=line.Length-Placeholder.Length)return false;
  template=line;return true;
 }
 public static string[] LoadTemplates(string path){
  if(!File.Exists(path))return new string[0];if(new FileInfo(path).Length>16384)throw new InvalidDataException("Document server configuration is too large.");
  return ParseTemplates(File.ReadAllLines(path));
 }
 public static string[] ParseTemplates(IEnumerable<string> lines){
  var result=new List<string>();foreach(string line in lines){
   if(string.IsNullOrWhiteSpace(line)||line.TrimStart().StartsWith("#",StringComparison.Ordinal))continue;
   string template;if(!TryTemplate(line,out template))throw new InvalidDataException("Invalid document server template. Use an HTTP(S) URL ending in /{DocumentNumber}.");
   if(!result.Contains(template))result.Add(template);
   if(result.Count>3)throw new InvalidDataException("Use no more than three document servers.");
  }return result.ToArray();
 }
 public static Uri BuildUri(string template,string number){string validTemplate,validNumber;if(!TryTemplate(template,out validTemplate)||!TryNumber(number,out validNumber))throw new ArgumentException("Invalid document identifier or server template.");return new Uri(validTemplate.Replace(Placeholder,Uri.EscapeDataString(validNumber)),UriKind.Absolute);}
 }
 // Explicit, one-shot eating animation. A stalled UI cannot skip the smile stage.
 public sealed class DocumentEatSequence {
  public const double EatSeconds=.30, ChewEnd=.80, Duration=1.20;
  public bool Active {get;private set;}
  public double Elapsed {get;private set;}
  public bool Smiling {get{return Active&&Elapsed>=ChewEnd+.10;}}
  public double Mouth {
   get {
    if(!Active)return 0;
    double t=Elapsed;
    if(t<EatSeconds){double p=t/EatSeconds;return 1-.72*p*p*(3-2*p);}
    if(t<ChewEnd){double p=(t-EatSeconds)/(ChewEnd-EatSeconds);return .28+.48*Math.Pow(Math.Sin(3*Math.PI*p),2);}
    return .28*Math.Max(0,1-(t-ChewEnd)/.10);
   }
  }
  public void Start(){Elapsed=0;Active=true;}
  public void Cancel(){Elapsed=0;Active=false;}
  // Returns true exactly once; bounded increments preserve visible phases after stalls.
  public bool Advance(double seconds){
   if(!Active||double.IsNaN(seconds)||seconds<=0)return false;
   Elapsed=Math.Min(Duration,Elapsed+Math.Min(.08,seconds));
   if(Elapsed<Duration-1e-9)return false;
   Elapsed=Duration;Active=false;return true;
  }
 }
 // Per-drop session in memory. A browser launch is not proof of document availability.
 public sealed class DocumentNavigation {
  readonly Uri[] candidates;
  int opened;
  public DocumentNavigation(string[] templates,string number){
   if(templates==null)throw new ArgumentNullException("templates");
   if(templates.Length>3)throw new ArgumentException("Too many document servers.");
   candidates=new Uri[templates.Length];for(int i=0;i<templates.Length;i++)candidates[i]=DocumentLookup.BuildUri(templates[i],number);
  }
  public int Opened {get{return opened;}}
  public int Count {get{return candidates.Length;}}
  public bool HasNext {get{return opened<candidates.Length;}}
  public string NextLabel {get{
   if(!HasNext)return "";
   string host=candidates[opened].Host.Split('.')[0];
   foreach(string region in new[]{"AP","EU","AM"})if(host.EndsWith(region,StringComparison.OrdinalIgnoreCase))return region;
   return "Server "+(opened+1);
  }}
  // Advance only after the explicit launch succeeds. Never automatically open another URL.
  public bool OpenNext(Action<Uri> launch){
   if(launch==null)throw new ArgumentNullException("launch");if(!HasNext)return false;
   launch(candidates[opened]);opened++;return true;
  }
 }
}
