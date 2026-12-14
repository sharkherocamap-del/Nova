using System;
using System.IO;
using System.Runtime.Serialization.Json;
namespace Nova {
 public static class CompanionStorage {
  public static T Read<T>(string path) where T:class {using(var stream=File.OpenRead(path)){if(stream.Length==0||stream.Length>65536)throw new InvalidDataException("Invalid companion settings size.");var v=new DataContractJsonSerializer(typeof(T)).ReadObject(stream) as T;if(v==null)throw new InvalidDataException("Missing settings.");return v;}}
  public static T Load<T>(string path,Func<T> fresh,Action<T> validate,out string error) where T:class {error=null;try{var v=Read<T>(path);validate(v);return v;}catch(FileNotFoundException){return fresh();}catch(DirectoryNotFoundException){return fresh();}catch(Exception ex) when(IsError(ex)){error=ex.Message;return fresh();}}
  public static bool IsError(Exception ex){return ex is InvalidDataException||ex is IOException||ex is UnauthorizedAccessException||ex is System.Runtime.Serialization.SerializationException||ex is System.Xml.XmlException||ex is ArgumentException||ex is System.Security.SecurityException;}
  public static void Write<T>(string path,T value){path=Path.GetFullPath(path);Directory.CreateDirectory(Path.GetDirectoryName(path));string temp=path+"."+Guid.NewGuid().ToString("N")+".tmp";try{using(var s=new FileStream(temp,FileMode.CreateNew,FileAccess.Write,FileShare.None)){new DataContractJsonSerializer(typeof(T)).WriteObject(s,value);if(s.Length>65536)throw new InvalidDataException("Settings too large.");s.Flush(true);}if(File.Exists(path))File.Replace(temp,path,null);else File.Move(temp,path);}finally{try{File.Delete(temp);}catch(IOException){}catch(UnauthorizedAccessException){}}}
 }
}
