using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace Nova {
 // An owned, non-modal bubble, with no automatic choice or timeout.
 internal sealed class FeedSelectionWindow:Window {
  bool closing;
  internal FeedSelectionWindow(State state,string value,bool consent,string provider,Action<FeedKind> select){
   bool vi=state.Language=="vi";var theme=new VisualTheme(state);
   WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=Brushes.Transparent;ShowInTaskbar=false;ShowActivated=true;Topmost=true;WindowStartupLocation=WindowStartupLocation.Manual;
   theme.Apply(this);Background=Brushes.Transparent;Width=310;Height=consent?235:174;
   var root=new Border{Background=theme.Surface,BorderBrush=theme.Accent,BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(15),Padding=new Thickness(12)};Content=root;
   var p=new StackPanel();root.Child=p;
   p.Children.Add(new TextBlock{Text=consent?(vi?"Tìm kiếm trên web?":"Search the web?"):(vi?"Văn bản hay tài liệu?":"Text or document?"),Foreground=theme.Accent,FontWeight=FontWeights.SemiBold,FontSize=14,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap});
   p.Children.Add(new TextBlock{Text=value.Length>72?value.Substring(0,72)+"…":value,Foreground=theme.Ink,FontSize=12,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.NoWrap,TextTrimming=TextTrimming.CharacterEllipsis,Margin=new Thickness(0,6,0,6)});
   if(consent)p.Children.Add(new TextBlock{Text=(vi?"Nội dung sẽ được gửi đến ":"Text will be sent to ")+provider+(vi?". Không tìm kiếm dữ liệu mật.":". Do not search confidential information."),Foreground=theme.Ink,TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center,FontSize=12,Margin=new Thickness(0,0,0,6)});
   var grid=new Grid();grid.ColumnDefinitions.Add(new ColumnDefinition());grid.ColumnDefinitions.Add(new ColumnDefinition());p.Children.Add(grid);
   Action<FeedKind> finish=kind=>{if(closing)return;closing=true;Close();select(kind);};
   var left=Make(consent?(vi?"Cho phép & tìm":"Allow & search"):(vi?"Văn bản":"Text"),consent?(vi?"Lưu lựa chọn":"Remember consent"):(vi?"Tìm trên web":"Web search"),theme,()=>finish(FeedKind.Text));
   var right=Make(consent?(vi?"Hủy":"Cancel"):(vi?"Tài liệu":"Document"),consent?"Esc":(vi?"Mở tài liệu":"Open document"),theme,()=>{if(consent)Dismiss();else finish(FeedKind.Document);});
   Grid.SetColumn(right,1);grid.Children.Add(left);grid.Children.Add(right);
   p.Children.Add(new TextBlock{Text=vi?"Esc hoặc bấm ra ngoài để hủy":"Esc or click outside to cancel",Foreground=theme.Ink,Opacity=.65,FontSize=10,TextAlignment=TextAlignment.Center,Margin=new Thickness(0,5,0,0)});
   PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape){e.Handled=true;Dismiss();}};Deactivated+=(s,e)=>Dismiss();Loaded+=(s,e)=>right.Focus();
  }
  Button Make(string title,string caption,VisualTheme theme,Action click){var p=new StackPanel();p.Children.Add(new TextBlock{Text=title,FontWeight=FontWeights.SemiBold,FontSize=13,TextAlignment=TextAlignment.Center});p.Children.Add(new TextBlock{Text=caption,FontSize=10,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap});var b=new Button{Content=p,Background=theme.Tint,Foreground=theme.Ink,BorderBrush=theme.Accent,BorderThickness=new Thickness(1),Margin=new Thickness(2),Padding=new Thickness(4),MinHeight=52,Cursor=Cursors.Hand};b.Click+=(s,e)=>click();return b;}
  internal void Dismiss(){if(closing)return;closing=true;Close();}
  protected override void OnClosing(System.ComponentModel.CancelEventArgs e){closing=true;base.OnClosing(e);}
 }
}
