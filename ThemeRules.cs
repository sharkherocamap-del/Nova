using System;
using System.Linq;
namespace Nova {
 public static class ThemeRules {
  public static readonly string[] Accents={"Ocean","Lavender","Mint","Rose","Amber","Slate"};
  static readonly uint[] Light={0x285EB4,0x6843AC,0x146F5B,0xA33B68,0x88520D,0x475D75};
  static readonly uint[] Dark={0x35D9FF,0xC59BFF,0x43F5BA,0xFF78CA,0xFFD166,0xA9C9F4};
  public static string Normalize(string value){return Accents.Contains(value)?value:Accents[0];}
  public static uint Accent(string value,bool dark){return (dark?Dark:Light)[Array.IndexOf(Accents,Normalize(value))];}
  public static uint OnAccent(bool dark){return dark?0x081422u:0xFFFFFFu;}
  public static uint Blend(uint a,uint b,double amount){amount=Math.Max(0,Math.Min(1,amount));uint result=0;for(int i=0;i<=16;i+=8){var n=(uint)Math.Round(((a>>i)&255)*(1-amount)+((b>>i)&255)*amount);result|=n<<i;}return result;}
  public static double Fraction(int done,int total){return total<=0?0:Math.Max(0,Math.Min(1,(double)done/total));}
  static double Linear(double v){v/=255;return v<=.04045?v/12.92:Math.Pow((v+.055)/1.055,2.4);}
  public static double Luminance(uint rgb){return .2126*Linear((rgb>>16)&255)+.7152*Linear((rgb>>8)&255)+.0722*Linear(rgb&255);}
  public static double Contrast(uint a,uint b){double x=Luminance(a),y=Luminance(b);return (Math.Max(x,y)+.05)/(Math.Min(x,y)+.05);}
 }
}
