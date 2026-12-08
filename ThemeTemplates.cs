using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
namespace Nova {
 // Explicit templates avoid OS defaults that put a white face behind light text in dark mode.
 internal static class ThemeTemplates {
  static ResourceDictionary templates;
  internal static void Apply(ResourceDictionary r,VisualTheme t){
   r["NovaSurface"]=t.Surface;r["NovaCanvas"]=t.Canvas;r["NovaInk"]=t.Ink;r["NovaMuted"]=t.Muted;r["NovaLine"]=t.Line;r["NovaAccent"]=t.Accent;r["NovaOnAccent"]=t.OnAccent;r["NovaTint"]=t.Tint;
   if(templates==null)templates=(ResourceDictionary)Application.LoadComponent(new Uri("/NOVA;component/ThemeTemplates.xaml",UriKind.Relative));
   foreach(var type in new[]{typeof(ComboBox),typeof(ComboBoxItem),typeof(TabControl),typeof(TabItem),typeof(ScrollBar)})r[type]=templates[type];
  }
 }
}
