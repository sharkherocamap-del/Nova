using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Shapes;
namespace Nova {
 internal sealed class QuickMenuWindow:Window {
  bool closing;
  internal QuickMenuWindow(State state,QuickMenuLayout.Plan plan,string[] labels,string[] glyphs,Action<int> invoke,Action more){
   var theme=new VisualTheme(state);WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=Brushes.Transparent;ShowInTaskbar=false;Topmost=true;ShowActivated=true;WindowStartupLocation=WindowStartupLocation.Manual;Width=Height=QuickMenuLayout.Size;Left=plan.Left;Top=plan.Top;
   var canvas=new Canvas{Background=Brushes.Transparent};Content=canvas;var frame=new Border{Width=Width-4,Height=Height-4,CornerRadius=new CornerRadius(22),Background=theme.Canvas,BorderBrush=theme.Line,BorderThickness=new Thickness(1),Opacity=.97,IsHitTestVisible=false};Canvas.SetLeft(frame,2);Canvas.SetTop(frame,2);canvas.Children.Add(frame);
   for(int i=0;i<8;i++){var point=plan.Buttons[i];canvas.Children.Add(new Line{X1=plan.Hub.X,Y1=plan.Hub.Y,X2=point.X,Y2=point.Y,Stroke=theme.Accent,Opacity=.24,StrokeThickness=1,IsHitTestVisible=false});}
   Action<Action> finish=action=>{if(closing)return;closing=true;Close();action();};
   for(int i=0;i<8;i++){int index=i;var point=plan.Buttons[i];var body=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};body.Children.Add(new TextBlock{Text=glyphs[i],FontSize=16,Foreground=theme.Accent,HorizontalAlignment=HorizontalAlignment.Center});body.Children.Add(new TextBlock{Text=labels[i],FontSize=10,Foreground=theme.Ink,TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center,MaxWidth=72});var button=ButtonFor(body,theme,QuickMenuLayout.ButtonWidth,QuickMenuLayout.ButtonHeight);button.ToolTip=labels[i];button.Click+=(s,e)=>finish(()=>invoke(index));Canvas.SetLeft(button,point.X-button.Width/2);Canvas.SetTop(button,point.Y-button.Height/2);canvas.Children.Add(button);
    if(state.DesktopTransitions){var shift=new TranslateTransform(plan.Hub.X-point.X,plan.Hub.Y-point.Y);button.RenderTransform=shift;var duration=TimeSpan.FromMilliseconds(170);shift.BeginAnimation(TranslateTransform.XProperty,new DoubleAnimation(0,duration){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut}});shift.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(0,duration){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut}});button.BeginAnimation(OpacityProperty,new DoubleAnimation(0,1,duration));}
   }
   var hub=ButtonFor(new TextBlock{Text=state.Language=="vi"?"NOVA\nThêm":"NOVA\nMore",FontWeight=FontWeights.SemiBold,TextAlignment=TextAlignment.Center,Foreground=theme.Accent},theme,72,62);hub.ToolTip=state.Language=="vi"?"Mở menu đầy đủ":"Open full menu";hub.Click+=(s,e)=>finish(more);Canvas.SetLeft(hub,plan.Hub.X-hub.Width/2);Canvas.SetTop(hub,plan.Hub.Y-hub.Height/2);canvas.Children.Add(hub);
   canvas.MouseLeftButtonDown+=(s,e)=>{if(e.OriginalSource==canvas){closing=true;Close();}};PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape){e.Handled=true;closing=true;Close();}};Deactivated+=(s,e)=>{if(!closing){closing=true;Close();}};Loaded+=(s,e)=>hub.Focus();
  }
  protected override void OnClosing(System.ComponentModel.CancelEventArgs e){closing=true;base.OnClosing(e);}
  internal void Dismiss(){if(closing)return;closing=true;Close();}
  static Button ButtonFor(UIElement content,VisualTheme theme,double width,double height){var b=new Button{Content=content,Width=width,Height=height,Padding=new Thickness(3),Background=theme.Surface,Foreground=theme.Ink,BorderBrush=theme.Accent,BorderThickness=new Thickness(1),Cursor=Cursors.Hand};var f=new FrameworkElementFactory(typeof(Border));f.SetValue(Border.CornerRadiusProperty,new CornerRadius(16));f.SetBinding(Border.BackgroundProperty,new System.Windows.Data.Binding("Background"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});f.SetBinding(Border.BorderBrushProperty,new System.Windows.Data.Binding("BorderBrush"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});f.SetValue(Border.BorderThicknessProperty,new Thickness(1));var cp=new FrameworkElementFactory(typeof(ContentPresenter));cp.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Center);cp.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);f.AppendChild(cp);var template=new ControlTemplate(typeof(Button)){VisualTree=f};var hover=new Trigger{Property=UIElement.IsMouseOverProperty,Value=true};hover.Setters.Add(new Setter(Control.BackgroundProperty,theme.Tint));template.Triggers.Add(hover);var focus=new Trigger{Property=UIElement.IsKeyboardFocusedProperty,Value=true};focus.Setters.Add(new Setter(Control.BackgroundProperty,theme.Tint));template.Triggers.Add(focus);b.Template=template;return b;}
 }
}
