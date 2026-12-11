using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace Nova {
// Configuration is local, never bundled with public releases. Only an explicit drop sends a request.
public static class DocumentLookup {
 public const string Placeholder="{DocumentNumber}";
 public const int ProbeTimeoutMs=5000;
 static readonly HttpClient Client=new HttpClient(new HttpClientHandler{AllowAutoRedirect=false,UseCookies=false,UseDefaultCredentials=false,AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate}){Timeout=System.Threading.Timeout.InfiniteTimeSpan};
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
  if(line.Length>2048||!line.EndsWith("/"+Placeholder,StringComparison.Ordinal)||line.IndexOf(Placeholder,StringComparison.Ordinal)!=line.LastIndexOf(Placeholder,StringComparison.Ordinal))return false;
  string sample=line.Substring(0,line.Length-Placeholder.Length)+"NOVA123";Uri uri;
  if(!Uri.TryCreate(sample,UriKind.Absolute,out uri)||(uri.Scheme!=Uri.UriSchemeHttp&&uri.Scheme!=Uri.UriSchemeHttps)||string.IsNullOrEmpty(uri.Host)||uri.UserInfo!=""||uri.Query!=""||uri.Fragment!=""||!uri.AbsolutePath.EndsWith("/NOVA123",StringComparison.Ordinal)||line.IndexOf('\\')>=0||line.IndexOf('{')!=line.Length-Placeholder.Length)return false;
  template=line;return true;
 }
 public static string[] LoadTemplates(string path){
  if(!File.Exists(path))return new string[0];if(new FileInfo(path).Length>16384)throw new InvalidDataException("Document server configuration is too large.");
  var result=new List<string>();foreach(string line in File.ReadAllLines(path)){
   if(string.IsNullOrWhiteSpace(line)||line.TrimStart().StartsWith("#",StringComparison.Ordinal))continue;
   string template;if(!TryTemplate(line,out template))throw new InvalidDataException("Invalid document server template. Use an HTTP(S) URL ending in /{DocumentNumber}.");
   if(!result.Contains(template))result.Add(template);
   if(result.Count>3)throw new InvalidDataException("Use no more than three document servers.");
  }return result.ToArray();
 }
 public static Uri BuildUri(string template,string number){string validTemplate,validNumber;if(!TryTemplate(template,out validTemplate)||!TryNumber(number,out validNumber))throw new ArgumentException("Invalid document identifier or server template.");return new Uri(validTemplate.Replace(Placeholder,Uri.EscapeDataString(validNumber)),UriKind.Absolute);}
 static bool Starts(byte[] data,int count,params byte[] signature){if(count<signature.Length)return false;for(int i=0;i<signature.Length;i++)if(data[i]!=signature[i])return false;return true;}
 public static bool IsDocument(byte[] bytes,int count,string mediaType,string fileName){
  if(bytes==null||count<1||count>bytes.Length)return false;
  string media=(mediaType??"").ToLowerInvariant();string name=(fileName??"").Trim('"').ToLowerInvariant();
  // HTTP 200 alone is not evidence: HTML login/error pages, JSON, XML and empty bodies are rejected.
  if(media=="text/html"||media=="application/xhtml+xml"||media=="application/json"||media.EndsWith("+json",StringComparison.Ordinal)||media=="application/xml"||media=="text/xml"||media.EndsWith("+xml",StringComparison.Ordinal))return false;
  if(Starts(bytes,count,0x25,0x50,0x44,0x46,0x2d)&&count>=8&&bytes[5]>=48&&bytes[5]<=57&&bytes[6]==46&&bytes[7]>=48&&bytes[7]<=57)return true; // %PDF-x.y
  if(Starts(bytes,count,0x7b,0x5c,0x72,0x74,0x66))return true; // RTF
  if(Starts(bytes,count,0xff,0xd8,0xff)||Starts(bytes,count,0x89,0x50,0x4e,0x47,0x0d,0x0a,0x1a,0x0a)||Starts(bytes,count,0x49,0x49,0x2a,0x00)||Starts(bytes,count,0x4d,0x4d,0x00,0x2a))return true;
  bool officeZip=media.StartsWith("application/vnd.openxmlformats-officedocument.",StringComparison.Ordinal)||media.StartsWith("application/vnd.oasis.opendocument.",StringComparison.Ordinal)||name.EndsWith(".docx")||name.EndsWith(".xlsx")||name.EndsWith(".pptx")||name.EndsWith(".odt")||name.EndsWith(".ods")||name.EndsWith(".odp");
  if(officeZip&&Starts(bytes,count,0x50,0x4b,0x03,0x04))return true;
  bool oldOffice=media=="application/msword"||media=="application/vnd.ms-excel"||media=="application/vnd.ms-powerpoint"||name.EndsWith(".doc")||name.EndsWith(".xls")||name.EndsWith(".ppt");
  return oldOffice&&Starts(bytes,count,0xd0,0xcf,0x11,0xe0,0xa1,0xb1,0x1a,0xe1);
 }
 // Sequential order is intentional: only the first confirmed candidate is returned.
 public static async Task<Uri> FindAsync(string[] templates,string number,Func<Uri,CancellationToken,Task<bool>> probe,CancellationToken cancellation){
  foreach(string template in templates){cancellation.ThrowIfCancellationRequested();Uri uri=BuildUri(template,number);if(await probe(uri,cancellation).ConfigureAwait(false)){cancellation.ThrowIfCancellationRequested();return uri;}}
  cancellation.ThrowIfCancellationRequested();return null;
 }
 public static Task<Uri> FindAsync(string[] templates,string number,CancellationToken cancellation){return FindAsync(templates,number,(uri,token)=>ProbeWithDeadlineAsync(Client,uri,token),cancellation);}
 public static async Task<bool> ProbeWithDeadlineAsync(HttpClient client,Uri uri,CancellationToken cancellation){
  using(var deadline=CancellationTokenSource.CreateLinkedTokenSource(cancellation)){
   Task<bool> probe=ProbeAsync(client,uri,deadline.Token);Task delay=Task.Delay(ProbeTimeoutMs,deadline.Token);
   if(await Task.WhenAny(probe,delay).ConfigureAwait(false)!=probe){deadline.Cancel(); // observe any late fault; it cannot launch a browser
    _ = probe.ContinueWith(faulted=>{var observed=faulted.Exception;},CancellationToken.None,TaskContinuationOptions.OnlyOnFaulted|TaskContinuationOptions.ExecuteSynchronously,TaskScheduler.Default);
    cancellation.ThrowIfCancellationRequested();return false;}
   try{bool ok=await probe.ConfigureAwait(false);cancellation.ThrowIfCancellationRequested();return ok;}finally{deadline.Cancel();}
  }
 }
 public static async Task<bool> ProbeAsync(HttpClient client,Uri uri,CancellationToken cancellation){
  try{using(var response=await client.GetAsync(uri,HttpCompletionOption.ResponseHeadersRead,cancellation).ConfigureAwait(false)){
   if(response.StatusCode!=HttpStatusCode.OK||response.Content==null)return false;
   // Reject redirects and read a tiny prefix, not the full document. Dispose on cancellation even if the stream ignores its token.
   using(cancellation.Register(()=>response.Dispose())){using(var stream=await response.Content.ReadAsStreamAsync().ConfigureAwait(false)){
    byte[] bytes=new byte[32];int count=0;while(count<bytes.Length){int n=await stream.ReadAsync(bytes,count,bytes.Length-count,cancellation).ConfigureAwait(false);if(n==0)break;count+=n;}
    cancellation.ThrowIfCancellationRequested();var headers=response.Content.Headers;var disposition=headers.ContentDisposition;
    return IsDocument(bytes,count,headers.ContentType==null?null:headers.ContentType.MediaType,disposition==null?null:(disposition.FileNameStar??disposition.FileName));
   }}
  }}catch(OperationCanceledException){cancellation.ThrowIfCancellationRequested();return false;}catch(HttpRequestException){return false;}catch(IOException){return false;}catch(ObjectDisposedException){return false;}catch(InvalidOperationException){return false;}
 }
}
}
