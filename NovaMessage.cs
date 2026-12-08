using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
namespace Nova {
 // Only application-owned OK and Yes/No messages. Native startup/helper failure paths stay independent of UI resources.
 internal static class NovaMessage {
  internal static MessageBoxResult Show(Window owner,string message,string title="NOVA",MessageBoxButton buttons=MessageBoxButton.OK,MessageBoxImage image=MessageBoxImage.None){
   var t=owner.Resources[typeof(VisualTheme)] as VisualTheme;
   if(t==null)return MessageBox.Show(owner,message,title,buttons,image);
   return ShowThemed(owner,t,message,title,buttons,image);
  }
  internal static MessageBoxResult Show(State state,string message,string title="NOVA",MessageBoxButton buttons=MessageBoxButton.OK,MessageBoxImage image=MessageBoxImage.None){
   if(Application.Current==null||state==null)return MessageBox.Show(message,title,buttons,image);
   var owner=Application.Current.Windows.Cast<Window>().FirstOrDefault(x=>!(x is Robot)&&x.IsVisible&&x.IsActive&&x.IsEnabled);
   return ShowThemed(owner,new VisualTheme(state),message,title,buttons,image);
  }
  static MessageBoxResult ShowThemed(Window owner,VisualTheme theme,string message,string title,MessageBoxButton buttons,MessageBoxImage image){
   if(buttons!=MessageBoxButton.OK&&buttons!=MessageBoxButton.YesNo)return owner==null?MessageBox.Show(message,title,buttons,image):MessageBox.Show(owner,message,title,buttons,image);
   bool confirm=buttons==MessageBoxButton.YesNo;var result=confirm?MessageBoxResult.No:MessageBoxResult.OK;
   var work=SystemParameters.WorkArea;
   var w=new Window{Title=title,Width=Math.Min(480,Math.Max(200,work.Width-28)),MaxHeight=Math.Max(160,work.Height-28),SizeToContent=SizeToContent.Height,ResizeMode=ResizeMode.NoResize,ShowInTaskbar=owner==null,WindowStartupLocation=owner==null?WindowStartupLocation.CenterScreen:WindowStartupLocation.CenterOwner};
   if(owner!=null)w.Owner=owner;
   theme.Apply(w);
   var root=new DockPanel{Margin=new Thickness(16)};
   var row=new StackPanel{Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Right,Margin=new Thickness(0,14,0,0)};DockPanel.SetDock(row,Dock.Bottom);root.Children.Add(row);
   var heading=new TextBlock{Text=title,FontSize=18,FontWeight=FontWeights.SemiBold,Foreground=image==MessageBoxImage.Error?theme.Bad:image==MessageBoxImage.Warning?theme.Amber:theme.Accent,TextWrapping=TextWrapping.Wrap,Margin=new Thickness(0,0,0,10)};DockPanel.SetDock(heading,Dock.Top);root.Children.Add(heading);
   var text=new TextBlock{Text=message,Foreground=theme.Ink,TextWrapping=TextWrapping.Wrap};var scroll=new ScrollViewer{Content=text,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled,MaxHeight=Math.Max(45,Math.Min(360,work.Height-160))};root.Children.Add(scroll);
   Func<string,MessageBoxResult,bool,Button> add=(label,value,primary)=>{var b=new Button{Content=label,MinWidth=76,Margin=new Thickness(6,0,0,0),Background=primary?theme.Accent:theme.Surface,Foreground=primary?theme.OnAccent:theme.Ink};b.Click+=(s,e)=>{result=value;w.Close();};row.Children.Add(b);return b;};
   bool vi=UiText.Vietnamese;
   Button safe;
   if(confirm){add(vi?"Có":"Yes",MessageBoxResult.Yes,true);safe=add(vi?"Không":"No",MessageBoxResult.No,false);}
   else safe=add("OK",MessageBoxResult.OK,true);
   safe.IsDefault=true;w.PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape){e.Handled=true;result=confirm?MessageBoxResult.No:MessageBoxResult.OK;w.Close();}};w.Loaded+=(s,e)=>safe.Focus();
   WindowFrame.SetContent(w,root,theme,false);w.ShowDialog();return result;
  }
 }
}
