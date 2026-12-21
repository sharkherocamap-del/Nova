using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
namespace Nova {
 // Preview uses the actual desktop renderers, scaled to fit without changing user settings.
 sealed class CompanionPreview:Canvas {
  readonly DockArt dock=new DockArt{IsHitTestVisible=false};public readonly Face RobotFace;
  public CompanionPreview(Face face){RobotFace=face;Width=330;Height=292;ClipToBounds=true;Children.Add(dock);Children.Add(face);}
  public void UpdatePreview(HousingSettings housing,RobotAppearance appearance,double battery,bool showDock,double zoom,bool sleeping,int classicSize=100){
   double r=174*(appearance.Enabled?appearance.Size:classicSize)/100.0*zoom;var g=new HomeLayout(0,0,10000,10000,r,r,showDock,housing.Size,housing.Style);
   // Fit before computing final anchor (including upper enclosure and any side clearance).
   double scale=Math.Min(1,Math.Min((Width-12)/g.FootWidth,(Height-12)/g.FootHeight));r*=scale;g=new HomeLayout(0,0,Width,Height,r,r,showDock,housing.Size,housing.Style);
   double x=g.X(.5),y=g.Y(.5);RobotFace.Width=RobotFace.Height=r;SetLeft(RobotFace,x);SetTop(RobotFace,y);
   dock.Visibility=showDock?Visibility.Visible:Visibility.Collapsed;if(showDock){dock.Width=g.DockWidth;dock.Height=g.DockHeight;SetLeft(dock,g.DockX(x));SetTop(dock,g.DockY(y));dock.Opacity=housing.Opacity/100.0;dock.Set(housing,battery,sleeping,true,0,housing.SyncColors&&appearance.Enabled?appearance.Accent:housing.Color);}
   RobotFace.DockPose=sleeping&&showDock?1:0;RobotFace.Refresh();
  }
 }
 static class VisualGallery {
  public static Button Tile(string title,FrameworkElement art,Action select){var stack=new StackPanel{HorizontalAlignment=HorizontalAlignment.Center};stack.Children.Add(art);stack.Children.Add(new TextBlock{Text=title,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,FontSize=11});var button=new Button{Content=stack,Width=104,Margin=new Thickness(3),Padding=new Thickness(3),ToolTip=title};button.Click+=(s,e)=>select();return button;}
  public static Face Sample(RobotAppearance a){return new Face{Width=84,Height=84,Renderer="Cached 3D",CustomAppearance=a,Season="Classic",IsHitTestVisible=false};}
  public static DockArt DockSample(HousingSettings source,string style){var s=source.Copy();s.Style=style;var g=new HomeLayout(0,0,400,400,75,75,true,100,style);var art=new DockArt{Width=94,Height=Math.Min(104,94*g.DockHeight/g.DockWidth),IsHitTestVisible=false};art.Set(s,67,true,true,0,s.Color);return art;}
 }
}
