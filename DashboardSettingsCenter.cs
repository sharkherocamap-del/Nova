using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
namespace Nova {
 partial class Dashboard {
  int settingsPage,settingsSub;
  public void Settings(){SettingsCenter(settingsPage,settingsSub);}
  void SettingsCenter(int page,int sub){
   if(!IsEnabled)return;Theme();
   var w=new Window{Title="NOVA · Settings",Owner=this,Width=Math.Min(930,SystemParameters.WorkArea.Width-28),Height=Math.Min(770,SystemParameters.WorkArea.Height-28),MinWidth=510,MinHeight=320,ShowInTaskbar=false,WindowStartupLocation=WindowStartupLocation.CenterOwner};
   var layout=new DockPanel{Margin=new Thickness(14)};var header=Text("Settings",24,Blue,true);header.Margin=new Thickness(0,0,0,12);DockPanel.SetDock(header,Dock.Top);layout.Children.Add(header);
   var footer=Text("Save applies the current page and closes Settings. Other unsaved changes are not applied.",11,Muted);footer.Margin=new Thickness(0,8,0,0);DockPanel.SetDock(footer,Dock.Bottom);layout.Children.Add(footer);
   var navigation=new ListBox{Width=174,Margin=new Thickness(0,0,14,0),ItemsSource=new[]{"Tasks & Reminders","NOVA Studio","Companion Behavior","Feeding & Search","General & Data"}};DockPanel.SetDock(navigation,Dock.Left);layout.Children.Add(navigation);
   var content=new DockPanel();layout.Children.Add(content);w.Content=layout;StyleSecondary(w);
   Action<int,int> select=(section,initial)=>{
    content.Children.Clear();string[] labels;Action<Window,StackPanel>[] builders;
    switch(section){
     case 0:labels=new[]{"Reminders","Smart reminders","Categories"};builders=new Action<Window,StackPanel>[]{BuildTaskSettings,BuildAssistant,BuildCategories};break;
     case 1:labels=new[]{"Design & dock"};builders=new Action<Window,StackPanel>[]{BuildWorkshop};break;
     case 2:labels=new[]{"Behavior","Wandering","Desktop"};builders=new Action<Window,StackPanel>[]{BuildCompanion,BuildWandering,BuildDesktop};break;
     case 3:labels=new[]{"Search & feeding","Private document links"};builders=new Action<Window,StackPanel>[]{BuildFeeding,BuildDocuments};break;
     default:labels=new[]{"General","Data & tools"};builders=new Action<Window,StackPanel>[]{BuildGeneral,BuildDataTools};break;
    }
    var tabs=new TabControl();content.Children.Add(tabs);for(int i=0;i<labels.Length;i++)tabs.Items.Add(new TabItem{Header=labels[i]});
    Action load=()=>{int index=tabs.SelectedIndex;if(index<0)return;settingsPage=section;settingsSub=index;var tab=(TabItem)tabs.Items[index];if(tab.Content!=null)return;var panel=new StackPanel{Margin=new Thickness(14)};var scroll=new ScrollViewer{Content=panel,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};tab.Content=scroll;builders[index](w,panel);};tabs.SelectionChanged+=(a,b)=>{if(b.Source==tabs)load();};tabs.SelectedIndex=Math.Max(0,Math.Min(initial,labels.Length-1));load();
   };
   navigation.SelectionChanged+=(a,b)=>{if(navigation.SelectedIndex>=0)select(navigation.SelectedIndex,navigation.SelectedIndex==page?sub:0);};navigation.SelectedIndex=Math.Max(0,Math.Min(page,4));w.ShowDialog();Refresh();
  }
  void BuildTaskSettings(Window w,StackPanel p){
   var enabled=Check(p,"Enable reminders",c.S.Enabled);var interval=Field(p,"Reminder interval (1–1440 minutes)",c.S.Interval.ToString());var quiet=Check(p,"Quiet hours",c.S.QuietHours);var start=Field(p,"Quiet from (HH:mm)",TimeSpan.FromMinutes(c.S.QuietStart).ToString(@"hh\:mm"));var end=Field(p,"Quiet until (HH:mm)",TimeSpan.FromMinutes(c.S.QuietEnd).ToString(@"hh\:mm"));
   Btn(p,"Save reminders",()=>{int n,a,b;if(!int.TryParse(interval.Text,out n)||n<1||n>1440||!AssistantRules.TryMinute(start.Text,out a)||!AssistantRules.TryMinute(end.Text,out b)||(quiet.IsChecked==true&&a==b)){NovaMessage.Show(w,"Enter a valid reminder interval and quiet hours.");return;}c.S.Enabled=enabled.IsChecked==true;c.S.Interval=n;c.S.QuietHours=quiet.IsChecked==true;c.S.QuietStart=a;c.S.QuietEnd=b;c.ResetSchedule();w.Close();});
  }
  void BuildCategories(Window w,StackPanel p){
   Label(p,"Create and organize categories. Archiving removes a category from the active list and reminders. Its original name and all items remain in History → Archived categories.");
   var list=new ListBox{Height=225};p.Children.Add(list);Action refresh=()=>{list.ItemsSource=c.S.KnowledgeCategories.ToArray();if(list.Items.Count>0)list.SelectedIndex=0;};refresh();
   var name=Field(p,"Category name","");list.SelectionChanged+=(a,b)=>{name.Text=list.SelectedItem as string??"";};var row=new WrapPanel{Margin=new Thickness(0,12,0,0)};p.Children.Add(row);
   Btn(row,"Add",()=>{if(!KnowledgeRules.ValidCategory(c.S,name.Text)){NovaMessage.Show(w,"Enter a unique category name (1–60 characters). Archived names are reserved; restore them in History.");return;}c.Undo.Record(c.S);string n=name.Text.Trim();c.S.KnowledgeCategories.Add(n);c.S.KnowledgeCategoryKinds[n]=KnowledgeRules.Kind(n);c.Save();refresh();list.SelectedItem=n;Refresh();});
   Btn(row,"Rename",()=>{var old=list.SelectedItem as string;if(old==null)return;if(!KnowledgeRules.ValidCategory(c.S,name.Text,old)){NovaMessage.Show(w,"Enter a unique category name.");return;}c.Undo.Record(c.S);string n=name.Text.Trim();KnowledgeRules.Rename(c.S,old,n);c.Save();refresh();list.SelectedItem=n;Refresh();});
   Btn(row,"Archive",()=>{var old=list.SelectedItem as string;if(old==null)return;if(NovaMessage.Show(w,"Archive "+old+"? All items and their original category will be kept in History. Pending items will stop appearing in reminders.","NOVA",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;c.Undo.Record(c.S);KnowledgeRules.Remove(c.S,old);c.Save();refresh();Refresh();});
   Btn(p,"Close",()=>w.Close());
  }
  void BuildGeneral(Window w,StackPanel p){
   var dark=Check(p,"Dark theme",c.S.DarkTheme);var accent=Choice(p,"Accent color",ThemeRules.Accents,ThemeRules.Normalize(c.S.UiAccent));var startup=Check(p,"Start with Windows",c.Startup);var visible=Check(p,"Show companion",!c.S.Hidden);var mini=Check(p,"Mini task list beside NOVA",c.S.MiniWidget);var miniDismiss=Field(p,"After closing Upcoming tasks, hide for (1–1440 minutes)",c.S.MiniDismissMinutes.ToString());var backup=Check(p,"Automatic daily local backup (14 copies)",c.S.DailyBackup);
   Btn(p,"Save general settings",()=>{int minutes;if(!int.TryParse(miniDismiss.Text,out minutes)||minutes<1||minutes>1440){NovaMessage.Show(w,"Enter a hide interval between 1 and 1440 minutes.");return;}c.S.MiniDismissMinutes=minutes;if(mini.IsChecked==true&&!c.S.MiniWidget)c.S.MiniDismissedUntilUtc=null;c.S.DarkTheme=dark.IsChecked==true;c.S.UiAccent=ThemeRules.Normalize(accent.SelectedItem as string);c.S.Hidden=visible.IsChecked!=true;c.S.MiniWidget=mini.IsChecked==true;c.S.DailyBackup=backup.IsChecked==true;c.SetStartup(startup.IsChecked==true);c.Robot.RefreshDesktop();c.Save();w.Close();Build();});
   Btn(p,"Check for updates",()=>c.Updates.Check(true));
  }
  void BuildDataTools(Window w,StackPanel p){
   Action<Action> launch=a=>{w.Close();Dispatcher.BeginInvoke(a);};
   Label(p,"Data");Btn(p,"Backup, restore and export CSV",()=>launch(()=>ProductivityPanel(2)));Btn(p,"Task templates",()=>launch(Templates));Btn(p,"Activity log",()=>launch(Activity));
   Label(p,"Optional tools");if(c.S.FocusModule)Btn(p,"Focus timer",()=>launch(Advanced));if(c.S.CalendarModule)Btn(p,"Calendar",()=>launch(()=>ProductivityPanel(1)));if(c.S.SmartModule)Btn(p,"Daily briefing",()=>launch(BriefingWindow));Btn(p,"Manage optional features",()=>launch(Modules));
   Label(p,"Diagnostics");Btn(p,"Companion status",()=>NovaMessage.Show(w,c.Robot.BehaviorStatus()));Btn(p,"Wandering status",()=>NovaMessage.Show(w,c.Robot.WanderingStatus()));Btn(p,"Use cached 3D (safe mode)",()=>{c.S.RobotRenderer="Cached 3D";c.Robot.ApplyAppearance();c.Save();w.Close();});Btn(p,"Close",()=>w.Close());
  }
 }
}
