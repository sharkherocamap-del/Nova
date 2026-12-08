using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Shell;
namespace Nova {
 // Shared client-side caption for every NOVA-owned non-transparent window.
 internal static class WindowFrame {
  static Button CaptionButton(Window w,string text,string tip,Action action,VisualTheme t,bool close=false){
   var style=new Style(typeof(Button),(Style)w.Resources[typeof(Button)]);
   style.Setters.Add(new Setter(Control.BackgroundProperty,t.Canvas));
   style.Setters.Add(new Setter(Control.ForegroundProperty,t.Ink));
   style.Setters.Add(new Setter(Control.BorderBrushProperty,t.Canvas));
   var hover=new Trigger{Property=UIElement.IsMouseOverProperty,Value=true};
   hover.Setters.Add(new Setter(Control.BackgroundProperty,close?t.Bad:t.Tint));
   hover.Setters.Add(new Setter(Control.ForegroundProperty,close?t.OnAccent:t.Ink));
   style.Triggers.Add(hover);
   var b=new Button{Style=style,Content=text,ToolTip=tip,Width=38,Height=26,MinHeight=0,Padding=new Thickness(0),Margin=new Thickness(1,0,0,0),BorderThickness=new Thickness(0),FontSize=14,Focusable=true};
   System.Windows.Automation.AutomationProperties.SetName(b,tip);
   WindowChrome.SetIsHitTestVisibleInChrome(b,true);b.Click+=(s,e)=>action();return b;
  }
  internal static void SetContent(Window w,UIElement body,VisualTheme t,bool canMinimize){
   // Do not change ResizeMode: standard forms remain resizable; alerts remain fixed-size.
   if(WindowChrome.GetWindowChrome(w)==null){w.WindowStyle=WindowStyle.None;WindowChrome.SetWindowChrome(w,new WindowChrome{CaptionHeight=32,ResizeBorderThickness=new Thickness(w.ResizeMode==ResizeMode.NoResize?0:6),GlassFrameThickness=new Thickness(0),CornerRadius=new CornerRadius(0),UseAeroCaptionButtons=false});}
   if(ReferenceEquals(w.Content,body))w.Content=null;
   var root=new DockPanel{Background=t.Canvas,LastChildFill=true};
   var caption=new Border{Height=32,Background=t.Canvas,BorderBrush=t.Line,BorderThickness=new Thickness(0,0,0,1)};DockPanel.SetDock(caption,Dock.Top);root.Children.Add(caption);
   var bar=new DockPanel{Margin=new Thickness(8,0,8,0)};caption.Child=bar;
   var buttons=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};DockPanel.SetDock(buttons,Dock.Right);bar.Children.Add(buttons);
   if(canMinimize)buttons.Children.Add(CaptionButton(w,"−","Minimize",()=>SystemCommands.MinimizeWindow(w),t));
   Button max=null;
   if(w.ResizeMode==ResizeMode.CanResize||w.ResizeMode==ResizeMode.CanResizeWithGrip){max=CaptionButton(w,w.WindowState==WindowState.Maximized?"❐":"□","Maximize / restore",()=>{if(w.WindowState==WindowState.Maximized)SystemCommands.RestoreWindow(w);else SystemCommands.MaximizeWindow(w);},t);buttons.Children.Add(max);}
   buttons.Children.Add(CaptionButton(w,"×","Close",()=>SystemCommands.CloseWindow(w),t,true));
   var title=new TextBlock{Foreground=t.Accent,FontSize=12,FontWeight=FontWeights.SemiBold,VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(5,0,4,0),TextTrimming=TextTrimming.CharacterEllipsis};title.SetBinding(TextBlock.TextProperty,new Binding("Title"){Source=w});bar.Children.Add(title);root.Children.Add(body);
   // Native caption drag/double-click and resize hit testing; keep controls inside maximized work area.
   var frame=new Border{Background=t.Canvas,Child=root};Action sync=()=>{frame.Padding=w.WindowState==WindowState.Maximized?new Thickness(7):new Thickness(0);if(max!=null)max.Content=w.WindowState==WindowState.Maximized?"❐":"□";};EventHandler changed=(a,b)=>sync();frame.Loaded+=(a,b)=>{w.StateChanged-=changed;w.StateChanged+=changed;sync();};frame.Unloaded+=(a,b)=>w.StateChanged-=changed;sync();w.Content=frame;
  }
 }
}
