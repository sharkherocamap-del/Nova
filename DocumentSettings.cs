using System;
using System.IO;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Nova {
 // Separate from task data, backup exports and undo. No factory server URLs.
 public sealed class DocumentSettings {
  readonly string[] templates;
  public bool Enabled { get; private set; }
  public string[] Templates { get { return (string[])templates.Clone(); } }
  public DocumentSettings(bool enabled, string[] values) {
   if(values==null||values.Length>3)throw new ArgumentException("Use up to three server templates.");
   var normalized=new System.Collections.Generic.List<string>();
   foreach(var value in values) {
    if(string.IsNullOrWhiteSpace(value))continue;
    string template;
    if(!DocumentLookup.TryTemplate(value,out template)||normalized.Contains(template,StringComparer.OrdinalIgnoreCase))throw new ArgumentException("Invalid or duplicate server template.");
    normalized.Add(template);
   }
   if(enabled&&normalized.Count==0)throw new ArgumentException("Add at least one server before enabling document drop.");
   templates=normalized.ToArray();Enabled=enabled;
  }
 }
 public sealed class DocumentSettingsStore {
  readonly string path, legacy;
  static readonly UTF8Encoding EncodingUtf8=new UTF8Encoding(false,true);
  public DocumentSettingsStore(string directory) {
   path=Path.Combine(directory,"document-settings.dat");legacy=Path.Combine(directory,"document-servers.txt");
  }
  public DocumentSettings Load() {
   // A disabled or corrupt saved configuration must never fall back to legacy URLs.
   try {
    byte[] encrypted;
    using(var stream=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read)) {
     if(stream.Length==0||stream.Length>65536)throw new InvalidDataException("Invalid document settings size.");
     encrypted=new byte[(int)stream.Length];int read=0;while(read<encrypted.Length){int n=stream.Read(encrypted,read,encrypted.Length-read);if(n==0)throw new EndOfStreamException();read+=n;}
    }
    byte[] clear=ProtectedData.Unprotect(encrypted,null,DataProtectionScope.CurrentUser);
    try {
     string[] lines=EncodingUtf8.GetString(clear).Split('\n');
     if(lines.Length<2||lines.Length>5||lines[0]!="NOVA-DOCUMENT-SETTINGS-1"||(lines[1]!="0"&&lines[1]!="1"))throw new InvalidDataException("Invalid document settings format.");
     return new DocumentSettings(lines[1]=="1",lines.Skip(2).ToArray());
    }finally{Array.Clear(clear,0,clear.Length);}
   }catch(FileNotFoundException){}catch(DirectoryNotFoundException){}
   string[] old=DocumentLookup.LoadTemplates(legacy);
   var migrated=new DocumentSettings(old.Length>0,old);
   // Leave the original file intact for rollback; never read it again once saved.
   if(old.Length>0)Save(migrated);
   return migrated;
  }
  public void Save(DocumentSettings settings) {
   if(settings==null)throw new ArgumentNullException("settings");
   byte[] clear=EncodingUtf8.GetBytes(string.Join("\n",new[]{"NOVA-DOCUMENT-SETTINGS-1",settings.Enabled?"1":"0"}.Concat(settings.Templates)));
   byte[] encrypted;
   try{encrypted=ProtectedData.Protect(clear,null,DataProtectionScope.CurrentUser);}finally{Array.Clear(clear,0,clear.Length);}
   Directory.CreateDirectory(Path.GetDirectoryName(path));
   string tmp=path+"."+Guid.NewGuid().ToString("N")+".tmp";
   try{
    using(var stream=new FileStream(tmp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){stream.Write(encrypted,0,encrypted.Length);stream.Flush(true);}
    if(File.Exists(path))File.Replace(tmp,path,null);else File.Move(tmp,path);
   }finally{try{if(File.Exists(tmp))File.Delete(tmp);}catch(IOException){}catch(UnauthorizedAccessException){}}
  }
 }
}
