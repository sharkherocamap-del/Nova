using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Reflection;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Security.Cryptography;
using System.Threading;
using System.Threading.Tasks;
using System.Windows;

namespace Nova {
 [DataContract] sealed class ReleaseInfo {
  [DataMember(Name="tag_name")] public string Tag;
  [DataMember(Name="draft")] public bool Draft;
  [DataMember(Name="prerelease")] public bool Prerelease;
  [DataMember(Name="assets")] public ReleaseAsset[] Assets;
 }
 [DataContract] sealed class ReleaseAsset {
  [DataMember(Name="name")] public string Name;
  [DataMember(Name="browser_download_url")] public string Url;
  [DataMember(Name="digest")] public string Digest;
  [DataMember(Name="size")] public long Size;
 }
 sealed class GitHubUpdate : IDisposable {
  const long MaxExe=64L*1024*1024;
  readonly Core core; readonly string repo; readonly HttpClient http;
  readonly Stopwatch clock=Stopwatch.StartNew(); TimeSpan next=TimeSpan.FromSeconds(10);
  bool checking,installing,disposed; ReleaseInfo available; ReleaseAsset asset;
  static bool CurrentPreview {get{var a=Assembly.GetExecutingAssembly().GetCustomAttribute<AssemblyInformationalVersionAttribute>();return a!=null&&a.InformationalVersion.Split('+')[0].Contains("-");}}
  static Version Current {get{return Assembly.GetExecutingAssembly().GetName().Version;}}
  public GitHubUpdate(Core c) {core=c; using(var s=Assembly.GetExecutingAssembly().GetManifestResourceStream("Nova.UpdateRepository.txt")){if(s!=null)using(var r=new StreamReader(s))repo=r.ReadToEnd().Trim();} http=new HttpClient(new HttpClientHandler{AllowAutoRedirect=true,MaxAutomaticRedirections=5}){Timeout=TimeSpan.FromSeconds(90)};http.DefaultRequestHeaders.UserAgent.ParseAdd("NOVA/"+Current.ToString(3));}
  public void Tick(){if(!disposed&&clock.Elapsed>=next&&!checking&&!installing){next=clock.Elapsed+TimeSpan.FromHours(1);Check(false);}}
  public async void Check(bool manual){if(disposed||checking||installing)return;if(!UpdateRules.Repository(repo)){if(manual)NovaMessage.Show(core.S,"This build has no GitHub update repository configured.","NOVA Update");return;}checking=true;next=clock.Elapsed+TimeSpan.FromHours(1);try{
   using(var req=new HttpRequestMessage(HttpMethod.Get,"https://api.github.com/repos/"+repo+"/releases/latest")){
    req.Headers.Accept.ParseAdd("application/vnd.github+json");req.Headers.Add("X-GitHub-Api-Version","2022-11-28");
    using(var response=await http.SendAsync(req,HttpCompletionOption.ResponseHeadersRead)){
     if(response.StatusCode==HttpStatusCode.NotFound){if(!disposed&&manual)NovaMessage.Show(core.S,"No public release found. Check the repository and publish a stable release.","NOVA Update");return;}
     response.EnsureSuccessStatusCode();using(var stream=await response.Content.ReadAsStreamAsync())using(var buf=new MemoryStream()){
      await CopyBounded(stream,buf,2*1024*1024);buf.Position=0;var r=(ReleaseInfo)new DataContractJsonSerializer(typeof(ReleaseInfo)).ReadObject(buf);if(disposed)return;
      var version=UpdateRules.StableVersion(r.Tag);var a=(r.Assets??new ReleaseAsset[0]).FirstOrDefault(x=>x.Name=="NOVA.exe"&&x.Size>0&&x.Size<=MaxExe&&UpdateRules.Digest(x.Digest)&&UpdateRules.AssetUrl(repo,r.Tag,x.Url));
      if(!r.Draft&&!r.Prerelease&&UpdateRules.NewerStable(version,Current,CurrentPreview)&&a!=null){available=r;asset=a;core.Robot.SetUpdate(r.Tag);if(manual)Install();}
      else {available=null;asset=null;core.Robot.SetUpdate(null);if(manual)NovaMessage.Show(core.S,UpdateRules.NewerStable(version,Current,CurrentPreview)?"The release has no supported, hash-verified NOVA.exe asset.":"You are running the latest supported version.","NOVA Update");}
     }
    }
   }
  }catch(Exception ex){if(!disposed&&manual)NovaMessage.Show(core.S,"Could not check for updates. NOVA can continue offline.\n"+ex.Message,"NOVA Update");}finally{checking=false;}}
  static async Task CopyBounded(Stream input,Stream output,long max){byte[] b=new byte[32768];long total=0;using(var timeout=new CancellationTokenSource(TimeSpan.FromMinutes(2))){int n;while((n=await input.ReadAsync(b,0,b.Length,timeout.Token))>0){total+=n;if(total>max)throw new IOException("Update download exceeded the allowed size.");await output.WriteAsync(b,0,n,timeout.Token);}}}
  public async void Install(){if(disposed||installing)return;if(available==null||asset==null){Check(true);return;}if(!core.CanInstallUpdate){NovaMessage.Show(core.S,"Close any task editing or settings dialog before updating.","NOVA Update");return;}var r=available;var a=asset;installing=true;string folder=null;bool handedOff=false;try{
   if(NovaMessage.Show(core.S,"Install NOVA "+r.Tag+" from "+repo+"?\nNOVA will save your tasks, stop any active timer and restart.\nCurrent: "+Current.ToString(3),"NOVA Update",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
   string target=Assembly.GetExecutingAssembly().Location; if(!string.Equals(Path.GetFileName(target),"NOVA.exe",StringComparison.OrdinalIgnoreCase))throw new IOException("The portable executable must be named NOVA.exe.");
   folder=Path.Combine(Path.GetTempPath(),"NOVA-update-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(folder);string staged=Path.Combine(folder,"download.exe");
   using(var response=await http.GetAsync(a.Url,HttpCompletionOption.ResponseHeadersRead)){response.EnsureSuccessStatusCode();using(var input=await response.Content.ReadAsStreamAsync())using(var f=new FileStream(staged,FileMode.CreateNew,FileAccess.Write,FileShare.None)){await CopyBounded(input,f,a.Size);}}
   Verify(staged,a.Digest,a.Size,UpdateRules.StableVersion(r.Tag));if(disposed)return;
   string helper=Path.Combine(folder,"NOVA-updater.exe");File.Copy(target,helper);if(File.Exists(target+".config"))File.Copy(target+".config",helper+".config");
   if(!core.PrepareUpdate())throw new InvalidOperationException("NOVA could not safely save and close. No files were replaced.");
   string args="--apply-nova-update "+Process.GetCurrentProcess().Id+" "+Quote(target)+" "+Quote(staged)+" "+a.Digest+" "+a.Size+" "+r.Tag;
   using(var p=Process.Start(new ProcessStartInfo(helper,args){UseShellExecute=false,WorkingDirectory=folder})){if(p==null)throw new IOException("Could not start the updater.");}
   handedOff=true;core.ExitForUpdate();
  }catch(Exception ex){if(!disposed)NovaMessage.Show(core.S,"Update not installed.\n"+ex.Message,"NOVA Update",MessageBoxButton.OK,MessageBoxImage.Warning);}finally{installing=false;if(!handedOff&&folder!=null)try{Directory.Delete(folder,true);}catch{}}}
  static string Quote(string path){return "\""+path+"\"";}
  static void Verify(string path,string digest,long size,Version version){if(!UpdateRules.Digest(digest)||version==null||size<=0||size>MaxExe||new FileInfo(path).Length!=size)throw new IOException("Invalid update metadata or file size.");using(var f=File.OpenRead(path))using(var sha=SHA256.Create()){string actual="sha256:"+BitConverter.ToString(sha.ComputeHash(f)).Replace("-","");if(!string.Equals(actual,digest,StringComparison.OrdinalIgnoreCase))throw new IOException("Update SHA-256 verification failed.");}var name=AssemblyName.GetAssemblyName(path);if(name.Name!="NOVA"||name.Version!=version)throw new IOException("Unexpected executable name or version.");}
  public static void Apply(string[] args){string target=null,backup=null,pending=null;bool replaced=false;try{
   if(args.Length!=7)throw new ArgumentException("Invalid update arguments.");int pid=int.Parse(args[1]);target=Path.GetFullPath(args[2]);string staged=Path.GetFullPath(args[3]);var version=UpdateRules.StableVersion(args[6]);long size=long.Parse(args[5]);
   if(!string.Equals(Path.GetFileName(target),"NOVA.exe",StringComparison.OrdinalIgnoreCase)||!UpdateRules.NewerStable(version,Current,CurrentPreview)||AssemblyName.GetAssemblyName(target).Version!=Current)throw new IOException("Unexpected installation path or version.");
   try{using(var parent=Process.GetProcessById(pid)){if(!parent.WaitForExit(60000))throw new IOException("NOVA did not close. Please retry.");}}catch(ArgumentException){}
   Verify(staged,args[4],size,version);pending=target+".pending-"+Guid.NewGuid().ToString("N");File.Copy(staged,pending);Verify(pending,args[4],size,version);backup=target+".previous-"+Current.ToString(3)+"-"+Guid.NewGuid().ToString("N")+".bak";File.Replace(pending,target,backup);replaced=true;
   using(var p=Process.Start(new ProcessStartInfo(target){UseShellExecute=false,WorkingDirectory=Path.GetDirectoryName(target)})){if(p==null)throw new IOException("Could not restart NOVA.");}
   try{File.Delete(staged);}catch{}
  }catch(Exception ex){string note="";if(replaced)try{File.Replace(backup,target,null);note="\nPrevious executable restored.";}catch(Exception rollback){note="\nRestore the previous executable manually from: "+backup+"\n"+rollback.Message;}if(pending!=null)try{File.Delete(pending);}catch{}MessageBox.Show("NOVA update failed.\n"+ex.Message+note+"\nYou can restart NOVA manually.","NOVA Update",MessageBoxButton.OK,MessageBoxImage.Warning);}
  }
  public void Dispose(){disposed=true;http.Dispose();}
 }
}
