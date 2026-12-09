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
  internal QuickMenuWindow(State state,QuickMenuLayout.Plan plan,string[] labels,string[] glyphs,Action<int> invoke){
   var theme=new VisualTheme(state);WindowStyle=WindowStyle.None;ResizeMode=ResizeMode.NoResize;AllowsTransparency=true;Background=Brushes.Transparent;ShowInTaskbar=false;Topmost=true;ShowActivated=true;WindowStartupLocation=WindowStartupLocation.Manual;Width=plan.Width;Height=plan.Height;Left=plan.Left;Top=plan.Top;
   // No frame, background panel, hub or replica: transparent pixels leave the real Robot visible.
   var canvas=new Canvas();Content=canvas;
   Action<Action> finish=action=>{if(closing)return;closing=true;Close();action();};
   for(int i=0;i<8;i++){int index=i;var point=plan.Buttons[i];var body=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};body.Children.Add(new TextBlock{Text=glyphs[i],FontSize=15,Foreground=theme.Accent,HorizontalAlignment=HorizontalAlignment.Center});body.Children.Add(new TextBlock{Text=labels[i],FontSize=10,Foreground=theme.Ink,TextWrapping=TextWrapping.Wrap,TextAlignment=TextAlignment.Center,MaxWidth=66});var button=ButtonFor(body,theme,QuickMenuLayout.ButtonWidth,QuickMenuLayout.ButtonHeight);button.ToolTip=labels[i];button.Click+=(s,e)=>finish(()=>invoke(index));Canvas.SetLeft(button,point.X-button.Width/2);Canvas.SetTop(button,point.Y-button.Height/2);canvas.Children.Add(button);
    if(state.DesktopTransitions){double dx=plan.Hub.X-point.X,dy=plan.Hub.Y-point.Y,travel=Math.Max(1,Math.Sqrt(dx*dx+dy*dy));var shift=new TranslateTransform(3*dx/travel,3*dy/travel);button.RenderTransform=shift;var duration=TimeSpan.FromMilliseconds(170);shift.BeginAnimation(TranslateTransform.XProperty,new DoubleAnimation(0,duration){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut}});shift.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(0,duration){EasingFunction=new QuadraticEase{EasingMode=EasingMode.EaseOut}});button.BeginAnimation(OpacityProperty,new DoubleAnimation(0,1,duration));}
   }
   PreviewKeyDown+=(s,e)=>{if(e.Key==Key.Escape){e.Handled=true;Dismiss();}};Deactivated+=(s,e)=>Dismiss();
   Loaded+=(s,e)=>{if(canvas.Children.Count>0)((Button)canvas.Children[0]).Focus();};
  }
  protected override void OnClosing(System.ComponentModel.CancelEventArgs e){closing=true;base.OnClosing(e);}
  internal void Dismiss(){if(closing)return;closing=true;Close();}
  static Button ButtonFor(UIElement content,VisualTheme theme,double width,double height){var b=new Button{Content=content,Width=width,Height=height,Padding=new Thickness(3),Background=theme.Surface,Foreground=theme.Ink,BorderBrush=theme.Accent,BorderThickness=new Thickness(1),Cursor=Cursors.Hand};var f=new FrameworkElementFactory(typeof(Border));f.SetValue(Border.CornerRadiusProperty,new CornerRadius(12));f.SetBinding(Border.BackgroundProperty,new System.Windows.Data.Binding("Background"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});f.SetBinding(Border.BorderBrushProperty,new System.Windows.Data.Binding("BorderBrush"){RelativeSource=new System.Windows.Data.RelativeSource(System.Windows.Data.RelativeSourceMode.TemplatedParent)});f.SetValue(Border.BorderThicknessProperty,new Thickness(1));var cp=new FrameworkElementFactory(typeof(ContentPresenter));cp.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Center);cp.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);f.AppendChild(cp);var template=new ControlTemplate(typeof(Button)){VisualTree=f};var hover=new Trigger{Property=UIElement.IsMouseOverProperty,Value=true};hover.Setters.Add(new Setter(Control.BackgroundProperty,theme.Tint));template.Triggers.Add(hover);var focus=new Trigger{Property=UIElement.IsKeyboardFocusedProperty,Value=true};focus.Setters.Add(new Setter(Control.BackgroundProperty,theme.Tint));template.Triggers.Add(focus);b.Template=template;return b;}
 }
}
