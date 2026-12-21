using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Controls.Primitives;
using Microsoft.Win32;
namespace Nova {
partial class Dashboard:Window {
 readonly Core c; TextBlock status;bool refreshing;DateTime lastChecked,nextDeadline=DateTime.MaxValue;
 string layoutSignature;
 static Brush BackgroundColor=B(0xF2F6FB),Ink=B(0x23384E),Muted=B(0x637A90),Blue=B(0x366ECA),AccentInk=Brushes.White,White=Brushes.White,Line=B(0xDCE6F0),PaleBlue=B(0xEAF2FE),PaleGreen=B(0xE8F6EF),PaleRose=B(0xFCEBEA),Red=B(0xA83943),Green=B(0x247B58);
 static Brush B(uint rgb){var b=new SolidColorBrush(Color.FromRgb((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb));b.Freeze();return b;}
 string L(string en,string vi){return c.S.Language=="vi"?vi:en;}
 public Dashboard(Core core){c=core;Theme();Width=1100;Height=740;MinWidth=630;MinHeight=420;Background=BackgroundColor;FontFamily=new FontFamily("Segoe UI");Foreground=Ink;Build();}
 static TextBlock Text(string text,double size=13,Brush color=null,bool strong=false){return new TextBlock{Text=text,FontSize=size,Foreground=color??Ink,FontWeight=strong?FontWeights.SemiBold:FontWeights.Normal,TextWrapping=TextWrapping.Wrap};}
 static Border Surface(Brush background,double radius=18){return new Border{Background=background,CornerRadius=new CornerRadius(radius),Padding=new Thickness(14)};}
 static Button MakeButton(string text,Action action,bool primary=false){var b=new Button{Content=text,FontSize=13,FontWeight=FontWeights.SemiBold,Foreground=primary?AccentInk:Ink,Background=primary?Blue:White,BorderBrush=primary?Blue:Line,BorderThickness=new Thickness(1),Padding=new Thickness(10,4,10,4),Margin=new Thickness(0,0,5,0),Cursor=Cursors.Hand};
  b.Click+=(s,e)=>action();return b;}
 Window Dialog(string title,double height,out StackPanel p){var w=new Window{Title=title,Width=450,Height=Math.Min(height,SystemParameters.WorkArea.Height-28),MinWidth=330,Owner=this,WindowStartupLocation=WindowStartupLocation.CenterOwner,Background=BackgroundColor,Foreground=Ink,FontFamily=FontFamily,ShowInTaskbar=false};var shell=Surface(White,20);shell.Margin=new Thickness(16);p=new StackPanel();shell.Child=p;w.Content=new ScrollViewer{Content=shell,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};p.Children.Add(Text(title,23,Ink,true));StyleSecondary(w);return w;}
 void Label(StackPanel p,string label){var t=Text(label,13,Muted,true);t.Margin=new Thickness(0,13,0,5);p.Children.Add(t);}
 TextBox Field(StackPanel p,string label,string value){Label(p,label);var t=new TextBox{Text=value??"",FontSize=14,Padding=new Thickness(9,7,9,7),BorderBrush=Line,BorderThickness=new Thickness(1),Foreground=Ink,Background=BackgroundColor};p.Children.Add(t);return t;}
 CheckBox Check(StackPanel p,string label,bool value){var b=new CheckBox{Content=label,IsChecked=value,Foreground=Ink,Margin=new Thickness(0,12,0,6)};p.Children.Add(b);return b;}
 }
}
