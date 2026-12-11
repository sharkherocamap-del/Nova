using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Nova;

static class DocumentDropTests {
 static int count;
 static void Check(bool ok,string name){if(!ok)throw new Exception("FAIL: Document drop: "+name);count++;Console.WriteLine("PASS: Document drop: "+name);}
 static readonly string[] Templates={"http://ap.example.test/document/{DocumentNumber}","http://eu.example.test/document/{DocumentNumber}","http://am.example.test/document/{DocumentNumber}"};
 sealed class FakeHandler:HttpMessageHandler {
  readonly Func<HttpRequestMessage,HttpResponseMessage> response;public readonly List<Uri> Calls=new List<Uri>();
  public FakeHandler(Func<HttpRequestMessage,HttpResponseMessage> response){this.response=response;}
  protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token){token.ThrowIfCancellationRequested();Calls.Add(request.RequestUri);return Task.FromResult(response(request));}
 }
 static HttpResponseMessage Reply(HttpStatusCode code,string media,string content){var result=new HttpResponseMessage(code){Content=new ByteArrayContent(Encoding.ASCII.GetBytes(content))};result.Content.Headers.ContentType=new MediaTypeHeaderValue(media);return result;}
 public static int Run(){count=0;string number,template;
  Check(DocumentLookup.TryNumber("  00123456\r\n",out number)&&number=="00123456","trim and preserve leading zeros");
  Check(DocumentLookup.TryNumber("ABC-123_4.5",out number)&&number=="ABC-123_4.5","safe identifier characters");
  foreach(string invalid in new[]{null,""," ","https://example.test/abc","../secret","a/b","a\\b","a?b","a#b","a%2Fb","two words","a\nb","a..b","a.","<script>",new string('1',129)})Check(!DocumentLookup.TryNumber(invalid,out number),"reject unsafe or invalid identifier");
  Check(DocumentLookup.TryTemplate(Templates[0],out template)&&template==Templates[0],"valid template");
  foreach(string bad in new[]{"ftp://ap.example.test/document/{DocumentNumber}","http://user:password@ap.example.test/document/{DocumentNumber}","http://ap.example.test/document/{DocumentNumber}?x=1","http://ap.example.test/document/{DocumentNumber}/more","http://ap.example.test/document/no-placeholder","http://ap.example.test/{DocumentNumber}/{DocumentNumber}"})Check(!DocumentLookup.TryTemplate(bad,out template),"reject unsafe template");
  Check(DocumentLookup.BuildUri(Templates[0],"00123").AbsoluteUri=="http://ap.example.test/document/00123","exact URL and leading zeros");
  byte[] pdf=Encoding.ASCII.GetBytes("%PDF-1.7\n%Document");byte[] html=Encoding.ASCII.GetBytes("<html>Login</html>");byte[] json=Encoding.ASCII.GetBytes("{\"error\":\"missing\"}");
  Check(DocumentLookup.IsDocument(pdf,pdf.Length,"application/pdf",null),"PDF signature");
  Check(DocumentLookup.IsDocument(pdf,pdf.Length,"application/octet-stream",null),"binary PDF response");
  Check(!DocumentLookup.IsDocument(pdf,pdf.Length,"text/html",null),"HTML media type rejected even with signature");
  Check(!DocumentLookup.IsDocument(html,html.Length,"application/pdf",null),"HTML body falsely labelled PDF rejected");
  Check(!DocumentLookup.IsDocument(json,json.Length,"application/octet-stream",null),"JSON error rejected");
  Check(!DocumentLookup.IsDocument(pdf,0,"application/pdf",null),"empty body rejected");
  Check(!DocumentLookup.IsDocument(pdf,5,"application/pdf",null),"truncated PDF header rejected");
  byte[] zip={0x50,0x4b,3,4,5};Check(DocumentLookup.IsDocument(zip,zip.Length,"application/octet-stream","report.docx"),"office ZIP with filename hint");
  Check(!DocumentLookup.IsDocument(zip,zip.Length,"application/octet-stream",null),"unknown ZIP not treated as document");
  var handler=new FakeHandler(request=>request.RequestUri.Host.StartsWith("ap.")?Reply(HttpStatusCode.OK,"text/html","<html>Login</html>"):Reply(HttpStatusCode.OK,"application/octet-stream","%PDF-1.7\n%Document"));
  using(var client=new HttpClient(handler)){Uri chosen=DocumentLookup.FindAsync(Templates,"00123",(uri,token)=>DocumentLookup.ProbeWithDeadlineAsync(client,uri,token),CancellationToken.None).GetAwaiter().GetResult();Check(chosen!=null&&chosen.Host=="eu.example.test"&&handler.Calls.Count==2,"AP login rejected, EU selected, AM not queried");}
  var firstHandler=new FakeHandler(request=>Reply(HttpStatusCode.OK,"application/pdf","%PDF-1.7\n%Document"));using(var client=new HttpClient(firstHandler)){Uri first=DocumentLookup.FindAsync(Templates,"123",(uri,token)=>DocumentLookup.ProbeWithDeadlineAsync(client,uri,token),CancellationToken.None).GetAwaiter().GetResult();Check(first.Host=="ap.example.test"&&firstHandler.Calls.Count==1,"first valid server stops lookup");}
  var thirdHandler=new FakeHandler(request=>request.RequestUri.Host.StartsWith("am.")?Reply(HttpStatusCode.OK,"application/pdf","%PDF-1.7\n%Document"):Reply(HttpStatusCode.NotFound,"application/pdf","%PDF-1.7\n%Document"));using(var client=new HttpClient(thirdHandler)){Uri third=DocumentLookup.FindAsync(Templates,"123",(uri,token)=>DocumentLookup.ProbeWithDeadlineAsync(client,uri,token),CancellationToken.None).GetAwaiter().GetResult();Check(third.Host=="am.example.test"&&thirdHandler.Calls.Count==3,"third server fallback");}
  var failedHandler=new FakeHandler(request=>Reply(HttpStatusCode.Redirect,"text/html","<html>redirect</html>"));using(var client=new HttpClient(failedHandler)){Uri none=DocumentLookup.FindAsync(Templates,"123",(uri,token)=>DocumentLookup.ProbeWithDeadlineAsync(client,uri,token),CancellationToken.None).GetAwaiter().GetResult();Check(none==null&&failedHandler.Calls.Count==3,"all redirects rejected; no candidate");}
  var attempts=new List<Uri>();using(var cancel=new CancellationTokenSource()){cancel.Cancel();bool cancelled=false;try{DocumentLookup.FindAsync(Templates,"123",(uri,token)=>{attempts.Add(uri);return Task.FromResult(true);},cancel.Token).GetAwaiter().GetResult();}catch(OperationCanceledException){cancelled=true;}Check(cancelled&&attempts.Count==0,"cancelled lookup never probes");}
  using(var cancelAfterProbe=new CancellationTokenSource()){bool cancelled=false;try{DocumentLookup.FindAsync(Templates,"123",(uri,token)=>{cancelAfterProbe.Cancel();return Task.FromResult(true);},cancelAfterProbe.Token).GetAwaiter().GetResult();}catch(OperationCanceledException){cancelled=true;}Check(cancelled,"cancelled successful probe cannot select browser URL");}
  string path=Path.Combine(Path.GetTempPath(),"nova-doc-test-"+Guid.NewGuid().ToString("N")+".txt");try{Check(DocumentLookup.LoadTemplates(path).Length==0,"missing configuration disables feature");File.WriteAllLines(path,new[]{"# comment",Templates[0],"",Templates[1],Templates[2]});Check(DocumentLookup.LoadTemplates(path).Length==3,"load three local templates");File.WriteAllText(path,"http://invalid.example.test/no-placeholder");bool rejected=false;try{DocumentLookup.LoadTemplates(path);}catch(InvalidDataException){rejected=true;}Check(rejected,"invalid configuration fails closed");}finally{File.Delete(path);}
  return count;
 }
}
