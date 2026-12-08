using System;
using System.Text.RegularExpressions;
namespace Nova {
 static class UpdateRules {
  public static bool Repository(string value) { return value != null && Regex.IsMatch(value, @"\A[A-Za-z0-9][A-Za-z0-9-]{0,38}/[A-Za-z0-9_.-]{1,100}\z") && !value.StartsWith("YOUR-USERNAME/", StringComparison.OrdinalIgnoreCase) && !value.EndsWith("/.") && !value.EndsWith("/.."); }
  public static Version StableVersion(string tag) { Version v; return tag != null && Regex.IsMatch(tag,@"\Av(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\.(0|[1-9][0-9]*)\z") && Version.TryParse(tag.Substring(1),out v) ? new Version(v.Major,v.Minor,v.Build,0) : null; }
  public static bool NewerStable(Version candidate,Version installed,bool preview){return candidate!=null&&installed!=null&&(candidate>installed||(preview&&candidate==installed));}
  public static bool Digest(string value) { return value != null && Regex.IsMatch(value,@"\Asha256:[0-9a-fA-F]{64}\z"); }
  public static bool AssetUrl(string repo,string tag,string url) { return Repository(repo) && StableVersion(tag)!=null && string.Equals(url,"https://github.com/"+repo+"/releases/download/"+tag+"/NOVA.exe",StringComparison.OrdinalIgnoreCase); }
 }
}
