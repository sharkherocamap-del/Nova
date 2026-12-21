using System;
using System.Linq;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
namespace Nova {
 partial class Dashboard {
  int knowledgePage; DateTime? selectedWeek; DateTime knowledgeDay=DateTime.MinValue;
  StackPanel knowledgeContent; ScrollViewer knowledgeScroll; Button[] knowledgeTabs;
  string historyCategory="All categories"; bool historyAllDates=true;
  DateTime? historyFrom,historyTo; int historyLimit=100;
  void Build(){
   KnowledgeRules.Ensure(c.S);knowledgeDay=DateTime.Today;Theme();Title=c.S.RobotName+" · Workspace";Background=BackgroundColor;Foreground=Ink;
   var root=new DockPanel{Margin=new Thickness(18,9,18,13)};WindowFrame.SetContent(this,root,visual,true);
   var header=new DockPanel{Margin=new Thickness(0,0,0,12)};DockPanel.SetDock(header,Dock.Top);root.Children.Add(header);
   var actions=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};DockPanel.SetDock(actions,Dock.Right);header.Children.Add(actions);
   actions.Children.Add(MakeButton("+ Add item",()=>Edit(null),true));actions.Children.Add(MakeButton("Settings",Settings));
   var heading=new StackPanel();header.Children.Add(heading);heading.Children.Add(Text(c.S.RobotName,24,Blue,true));heading.Children.Add(Text(DateTime.Today.ToString("dddd, dd MMMM yyyy",CultureInfo.InvariantCulture),12,Muted));
   var bar=new DockPanel{Margin=new Thickness(0,0,0,14)};DockPanel.SetDock(bar,Dock.Top);root.Children.Add(bar);
   var query=new TextBox{Width=180,Text=search,ToolTip="Search titles, notes, links and solutions",Margin=new Thickness(10,0,0,0)};DockPanel.SetDock(query,Dock.Right);bar.Children.Add(query);
   var nav=new WrapPanel();bar.Children.Add(nav);knowledgeTabs=new Button[3];string[] names={"To-do List","Overview","History"};
   for(int i=0;i<names.Length;i++){int page=i;knowledgeTabs[i]=MakeButton(names[i],()=>{knowledgePage=page;search="";query.Text="";historyLimit=100;knowledgeScroll.ScrollToTop();Refresh();},i==knowledgePage);nav.Children.Add(knowledgeTabs[i]);}
   var footer=new DockPanel{Margin=new Thickness(0,10,0,0)};DockPanel.SetDock(footer,Dock.Bottom);root.Children.Add(footer);
   status=Text("",12,Muted);footer.Children.Add(status);
   knowledgeContent=new StackPanel();knowledgeScroll=new ScrollViewer{Content=knowledgeContent,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};root.Children.Add(knowledgeScroll);
   query.TextChanged+=(a,b)=>{search=query.Text;historyLimit=100;Refresh();};
   Refresh();
  }
  protected override void OnPreviewKeyDown(KeyEventArgs e){base.OnPreviewKeyDown(e);if((Keyboard.Modifiers&ModifierKeys.Control)==0||e.Handled||Keyboard.FocusedElement is TextBox)return;if(e.Key==Key.Z||e.Key==Key.Y){UndoAction(e.Key==Key.Y);e.Handled=true;}}
  public void Refresh(){
   if(knowledgeContent==null||refreshing)return;if(knowledgeDay!=DateTime.Today){Build();return;}refreshing=true;try{
    knowledgeDay=DateTime.Today;lastChecked=DateTime.Now;nextDeadline=PerformanceRules.NextDeadline(c.S.Tasks,lastChecked);
    for(int i=0;i<knowledgeTabs.Length;i++){var b=knowledgeTabs[i];bool selected=i==knowledgePage;b.Background=selected?Blue:White;b.Foreground=selected?AccentInk:Ink;b.BorderBrush=selected?Blue:Line;}
    knowledgeContent.Children.Clear();if(knowledgePage==0)BuildTodo();else if(knowledgePage==1)BuildOverview();else BuildHistory();UpdateStatus();
   }finally{refreshing=false;}
  }
  public void UpdateStatus(){if(status==null)return;var now=DateTime.Now;var next=Rules.NextAlert(c.S,now);status.Text=(c.SaveError!=null?"Unsaved changes · ":"")+(!c.S.Enabled?"Reminders paused":Modular.Quiet(c.S,now)?"Quiet hours":next==DateTime.MaxValue?"No upcoming reminders":next<=now?"Reminder ready when NOVA closes":"Next reminder in "+Math.Ceiling((next-now).TotalMinutes)+" min");if(!refreshing&&(knowledgeDay!=now.Date||PerformanceRules.RefreshDue(lastChecked,nextDeadline,now))&&IsEnabled){if(knowledgeDay!=now.Date)Build();else Refresh();}}
  IEnumerable<Mission> Pending(){return c.S.Tasks.Where(t=>!t.Done&&!t.Archived);}
  IEnumerable<Mission> SortedPending(IEnumerable<Mission> source){return source.OrderByDescending(x=>x.Pinned).ThenBy(x=>x.Due??DateTime.MaxValue).ThenByDescending(x=>x.CreatedAt);}
  static IEnumerable<Mission> SortedDone(IEnumerable<Mission> source){return source.OrderByDescending(x=>x.CompletedAt??DateTime.MinValue).ThenByDescending(x=>x.CreatedAt);}
  Border KnowledgeTile(UIElement child){var tile=visual.Tile(child);tile.Margin=new Thickness(0,0,0,9);return tile;}
  void BuildTodo(){
   var heading=Text("To-do List",23,Ink,true);knowledgeContent.Children.Add(heading);
   var allPending=Pending().ToArray();var allToday=c.S.Tasks.Where(t=>KnowledgeRules.CompletedBetween(t,knowledgeDay,knowledgeDay.AddDays(1))).ToArray();
   var sub=Text(allPending.Length+" remaining  ·  "+allToday.Length+" completed today",13,Muted);sub.Margin=new Thickness(0,4,0,13);knowledgeContent.Children.Add(sub);
   var columns=new Grid{Margin=new Thickness(9,0,9,8)};columns.ColumnDefinitions.Add(new ColumnDefinition());columns.ColumnDefinitions.Add(new ColumnDefinition());var leftTitle=Text("TO DO",12,Blue,true);columns.Children.Add(leftTitle);var rightTitle=Text("COMPLETED TODAY",12,Green,true);Grid.SetColumn(rightTitle,1);columns.Children.Add(rightTitle);knowledgeContent.Children.Add(columns);
   foreach(var cat in c.S.KnowledgeCategories.ToArray()){
    var todo=SortedPending(allPending.Where(t=>t.Category==cat&&KnowledgeRules.Match(t,search))).ToArray();
    var done=SortedDone(allToday.Where(t=>t.Category==cat&&KnowledgeRules.Match(t,search))).ToArray();
    if(search.Trim().Length>0&&todo.Length+done.Length==0)continue;
    var section=new StackPanel();var top=new DockPanel{Margin=new Thickness(0,0,0,9)};section.Children.Add(top);
    var add=MakeButton("+",()=>Edit(null,false,null,new Mission{Category=cat,KnowledgeKind=KnowledgeRules.CategoryKind(c.S,cat)}));add.ToolTip="Add item to "+cat;DockPanel.SetDock(add,Dock.Right);top.Children.Add(add);top.Children.Add(Text(cat,17,Ink,true));
    var pair=new Grid();pair.ColumnDefinitions.Add(new ColumnDefinition());pair.ColumnDefinitions.Add(new ColumnDefinition());section.Children.Add(pair);
    var pending=new StackPanel{Margin=new Thickness(0,0,8,0)};var completed=new StackPanel{Margin=new Thickness(8,0,0,0)};pair.Children.Add(pending);Grid.SetColumn(completed,1);pair.Children.Add(completed);
    if(todo.Length==0)pending.Children.Add(Text(KnowledgeRules.CategoryKind(c.S,cat)==KnowledgeRules.Notes?"Notes are saved directly":"Nothing pending",12,Muted));
    foreach(var t in todo)pending.Children.Add(KnowledgeCard(t,false));
    if(done.Length==0)completed.Children.Add(Text("Nothing completed today",12,Muted));
    foreach(var t in done)completed.Children.Add(KnowledgeCard(t,true));
    knowledgeContent.Children.Add(KnowledgeTile(section));
   }
  }
  Border KnowledgeCard(Mission t,bool done){
   var card=Surface(done?visual.GoodTint:visual.Canvas,9);card.Padding=new Thickness(9);card.Margin=new Thickness(0,0,0,6);
   var row=new DockPanel();card.Child=row;
   if(!done){var check=new CheckBox{VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(0,3,8,0),ToolTip="Mark complete"};DockPanel.SetDock(check,Dock.Left);row.Children.Add(check);check.Click+=(a,b)=>{Move(t,SimpleRules.Done);if(!t.Done)check.IsChecked=false;};}
   var more=MakeButton("⋯",()=>KnowledgeMenu(t));more.Padding=new Thickness(5,0,5,0);more.MinHeight=25;more.Margin=new Thickness(4,0,0,0);DockPanel.SetDock(more,Dock.Right);row.Children.Add(more);
   var stack=new StackPanel();row.Children.Add(stack);var title=Text((t.Pinned?"★  ":"")+t.Title,14,done?Green:Ink,true);title.Cursor=Cursors.Hand;title.ToolTip="Edit item";title.MouseLeftButtonUp+=(a,b)=>Edit(t);stack.Children.Add(title);
   string date=done?(t.CompletedAt.HasValue?t.CompletedAt.Value.ToString("dd MMM · HH:mm",CultureInfo.InvariantCulture):"Completion date unavailable"):t.Due.HasValue?(SimpleRules.Overdue(t,DateTime.Now)?"Overdue · ":"")+t.Due.Value.ToString("dd MMM yyyy · HH:mm",CultureInfo.InvariantCulture):"No due date";
   stack.Children.Add(Text(date,11,!done&&SimpleRules.Overdue(t,DateTime.Now)?Red:Muted));
   if(KnowledgeRules.ValidLink(t.WebLink)){var link=Text(t.WebLink,11,Blue);link.MaxHeight=34;link.Cursor=Cursors.Hand;link.ToolTip=t.WebLink;link.MouseLeftButtonUp+=(a,b)=>{try{System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo(t.WebLink){UseShellExecute=true});}catch(Exception ex){NovaMessage.Show(this,ex.Message);}};stack.Children.Add(link);}
   string note=done&&!string.IsNullOrWhiteSpace(t.SolutionKnowledge)?t.SolutionKnowledge:t.Notes;
   if(!string.IsNullOrWhiteSpace(note)){var snippet=Text(note.Length>220?note.Substring(0,220)+"…":note,12,Muted);snippet.ToolTip=note;stack.Children.Add(snippet);}
   return card;
  }
  void KnowledgeMenu(Mission t){
   var menu=new ContextMenu{Placement=System.Windows.Controls.Primitives.PlacementMode.MousePoint};Action<string,Action> item=(name,action)=>{var m=new MenuItem{Header=name};m.Click+=(a,b)=>action();menu.Items.Add(m);};
   item("Edit",()=>Edit(t));if(t.Done&&t.KnowledgeKind!=KnowledgeRules.Notes)item("Reopen",()=>Move(t,SimpleRules.Todo));if(!t.Done)item(t.Archived?"Restore to to-do":"Pin / unpin",()=>Change(t,()=>{if(t.Archived)t.Archived=false;else t.Pinned=!t.Pinned;},"Updated item"));
   if(c.S.AdvancedModule)item("Save as template",()=>{c.Undo.Record(c.S);c.S.Templates.Add(Modular.Template(t));c.Save();});
   if(c.S.FocusModule&&!t.Done)item("Focus on this item",()=>{c.S.WorkTargetId=t.Id;Advanced();});
   if(t.Attachments.Count>0)item("Attachments",()=>Attachments(t));menu.IsOpen=true;
  }
  void Move(Mission t,string lane){
   if(t==null||!c.S.Tasks.Contains(t)||t.Done==(lane==SimpleRules.Done))return;if(t.KnowledgeKind==KnowledgeRules.Notes){NovaMessage.Show(this,"Saved notes are not actionable tasks. Edit the note instead.");return;}
   if(t.Done&&!string.IsNullOrEmpty(t.NextOccurrenceId)){NovaMessage.Show(this,"A recurring successor exists. Use Ctrl+Z to undo the original completion.");return;}
   if(!t.Done&&WorkRules.Blocked(c.S,t)){NovaMessage.Show(this,"Complete the linked prerequisites first.");return;}
   string solution=t.SolutionKnowledge;
   if(lane==SimpleRules.Done&&t.KnowledgeKind==KnowledgeRules.Issues){StackPanel p;var w=Dialog("Resolve issue",390,out p);var active=OwnedWindows.Cast<Window>().FirstOrDefault(x=>x.IsActive&&x.IsEnabled);if(active!=null)w.Owner=active;Label(p,t.Title);var field=Field(p,"Solution / knowledge gained",solution??"");field.AcceptsReturn=true;field.TextWrapping=TextWrapping.Wrap;field.Height=130;bool accepted=false;Btn(p,"Resolve",()=>{if(string.IsNullOrWhiteSpace(field.Text)){NovaMessage.Show(w,"Add what solved the issue.");return;}solution=field.Text.Trim();accepted=true;w.Close();});Btn(p,"Cancel",()=>w.Close());w.ShowDialog();if(!accepted)return;}
   c.StopWorkFor(t);c.Undo.Record(c.S);if(!Modular.Move(c.S,t,lane,DateTime.Now))return;t.SolutionKnowledge=solution;if(t.Done)c.Celebrate();c.Save();Refresh();
  }
  void BuildOverview(){
   DateTime week=selectedWeek??KnowledgeRules.WeekStart(knowledgeDay);var end=week.AddDays(7);
   var top=new DockPanel{Margin=new Thickness(0,0,0,12)};knowledgeContent.Children.Add(top);
   var controls=new StackPanel{Orientation=Orientation.Horizontal};DockPanel.SetDock(controls,Dock.Right);top.Children.Add(controls);
   controls.Children.Add(MakeButton("←",()=>{selectedWeek=week.AddDays(-7);Refresh();}));controls.Children.Add(MakeButton("This week",()=>{selectedWeek=null;Refresh();}));var next=MakeButton("→",()=>{selectedWeek=week.AddDays(7);if(selectedWeek>=KnowledgeRules.WeekStart(knowledgeDay))selectedWeek=null;Refresh();});next.IsEnabled=week<KnowledgeRules.WeekStart(knowledgeDay);controls.Children.Add(next);
   var title=new StackPanel();top.Children.Add(title);title.Children.Add(Text("Weekly Overview",23,Ink,true));title.Children.Add(Text(week.ToString("dd MMM",CultureInfo.InvariantCulture)+" – "+end.AddDays(-1).ToString("dd MMM yyyy",CultureInfo.InvariantCulture),12,Muted));
   var done=c.S.Tasks.Where(t=>KnowledgeRules.CompletedBetween(t,week,end)).ToArray();var pending=Pending().ToArray();
   var kinds=KnowledgeRules.Defaults;int[] totals=kinds.Select(k=>done.Count(t=>t.KnowledgeKind==k)).ToArray();
   var colors=new[]{B(0x46B5F4),B(0x36C99B),B(0xF5A858),B(0xAF92F5)};
   var metrics=new System.Windows.Controls.Primitives.UniformGrid{Columns=3,Margin=new Thickness(0,0,0,9)};knowledgeContent.Children.Add(metrics);
   string[] labels={"Learned","Not yet learned (now)","Read","Not yet read (now)","Issues resolved","Notes added"};int[] values={totals[0],pending.Count(t=>t.KnowledgeKind==kinds[0]),totals[1],pending.Count(t=>t.KnowledgeKind==kinds[1]),totals[2],totals[3]};Brush[] metricColors={colors[0],Muted,colors[1],Muted,colors[2],colors[3]};
   for(int i=0;i<6;i++){var panel=new StackPanel();panel.Children.Add(Text(values[i].ToString(),25,metricColors[i],true));panel.Children.Add(Text(labels[i],12,Muted));var tile=visual.Tile(panel);tile.Margin=new Thickness(0,0,7,7);metrics.Children.Add(tile);}
   var chart=new StackPanel();chart.Children.Add(Text("Weekly progress",18,Ink,true));chart.Children.Add(Text(totals.Sum()+" learning, reading, issue and note items completed",12,Muted));
   var bars=new Grid{Height=205,Margin=new Thickness(0,12,0,4)};for(int i=0;i<7;i++)bars.ColumnDefinitions.Add(new ColumnDefinition());chart.Children.Add(bars);
   var dayCounts=Enumerable.Range(0,7).Select(i=>kinds.Select(k=>done.Count(t=>t.KnowledgeKind==k&&t.CompletedAt.Value.Date==week.AddDays(i))).ToArray()).ToArray();int max=Math.Max(1,dayCounts.Max(x=>x.Sum()));
   for(int day=0;day<7;day++){int[] data=dayCounts[day];var col=new StackPanel{VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(4,0,4,0)};Grid.SetColumn(col,day);bars.Children.Add(col);var total=Text(data.Sum().ToString(),12,Ink,true);total.TextAlignment=TextAlignment.Center;col.Children.Add(total);var stack=new StackPanel{Width=34,HorizontalAlignment=HorizontalAlignment.Center,ToolTip=string.Join("\n",kinds.Select((k,i)=>k+": "+data[i]))};for(int j=3;j>=0;j--)if(data[j]>0)stack.Children.Add(new Border{Height=150.0*data[j]/max,Background=colors[j],CornerRadius=new CornerRadius(3),Margin=new Thickness(0,1,0,0)});if(data.Sum()==0)stack.Children.Add(new Border{Height=2,Background=Line});col.Children.Add(stack);var label=Text(week.AddDays(day).ToString("ddd",CultureInfo.InvariantCulture),12,Muted,true);label.TextAlignment=TextAlignment.Center;col.Children.Add(label);}
   var legend=new WrapPanel{HorizontalAlignment=HorizontalAlignment.Center};for(int i=0;i<4;i++){var l=Text("● "+kinds[i],12,colors[i],true);l.Margin=new Thickness(8,3,8,3);legend.Children.Add(l);}chart.Children.Add(legend);knowledgeContent.Children.Add(KnowledgeTile(chart));
   knowledgeContent.Children.Add(Text("Completed this week",18,Ink,true));foreach(var group in SortedDone(done.Where(t=>KnowledgeRules.Match(t,search))).GroupBy(t=>t.CompletedAt.Value.Date)){var list=new StackPanel();list.Children.Add(Text(group.Key.ToString("ddd, dd MMM",CultureInfo.InvariantCulture),14,Muted,true));foreach(var t in group)list.Children.Add(KnowledgeCard(t,true));knowledgeContent.Children.Add(KnowledgeTile(list));}if(!done.Any())knowledgeContent.Children.Add(Text("No completed items this week.",13,Muted));
  }
  void BuildHistory(){
   knowledgeContent.Children.Add(Text("History",23,Ink,true));var filter=new WrapPanel{Margin=new Thickness(0,8,0,12)};knowledgeContent.Children.Add(filter);
   var categories=new ComboBox{ItemsSource=new[]{"All categories"}.Concat(c.S.KnowledgeCategories).ToArray(),SelectedItem=historyCategory,Width=150,Margin=new Thickness(0,0,8,0)};if(categories.SelectedIndex<0)categories.SelectedIndex=0;filter.Children.Add(categories);categories.SelectionChanged+=(a,b)=>{historyCategory=(string)categories.SelectedItem;historyLimit=100;Refresh();};
   var all=new CheckBox{Content="All dates",IsChecked=historyAllDates,Margin=new Thickness(0,6,8,0)};filter.Children.Add(all);
   var from=new DatePicker{SelectedDate=historyFrom??knowledgeDay.AddDays(-30),IsEnabled=!historyAllDates,Width=115};var to=new DatePicker{SelectedDate=historyTo??knowledgeDay,IsEnabled=!historyAllDates,Width=115};filter.Children.Add(from);filter.Children.Add(to);filter.Children.Add(MakeButton("Apply dates",()=>{if(all.IsChecked!=true&&(!from.SelectedDate.HasValue||!to.SelectedDate.HasValue||from.SelectedDate>to.SelectedDate)){NovaMessage.Show(this,"Choose a valid date range.");return;}historyAllDates=all.IsChecked==true;historyFrom=from.SelectedDate;historyTo=to.SelectedDate;historyLimit=100;Refresh();}));all.Click+=(a,b)=>{from.IsEnabled=to.IsEnabled=all.IsChecked!=true;};
   var matches=SortedDone(c.S.Tasks.Where(t=>t.Done&&(categories.SelectedIndex==0||t.Category==historyCategory)&&KnowledgeRules.Match(t,search)&&(historyAllDates||(t.CompletedAt.HasValue&&t.CompletedAt.Value.Date>=(historyFrom??knowledgeDay.AddDays(-30)).Date&&t.CompletedAt.Value.Date<=(historyTo??knowledgeDay).Date)))).ToArray();
   knowledgeContent.Children.Add(Text(matches.Length+" completed records",13,Muted));foreach(var group in matches.Take(historyLimit).GroupBy(t=>t.CompletedAt?.Date)){var list=new StackPanel();list.Children.Add(Text(group.Key.HasValue?group.Key.Value.ToString("dddd, dd MMM yyyy",CultureInfo.InvariantCulture):"Unknown completion date",14,Muted,true));foreach(var t in group){list.Children.Add(Text(t.Category,11,Muted));list.Children.Add(KnowledgeCard(t,true));}knowledgeContent.Children.Add(KnowledgeTile(list));}if(matches.Length>historyLimit)knowledgeContent.Children.Add(MakeButton("Show more",()=>{historyLimit+=100;Refresh();}));if(matches.Length==0)knowledgeContent.Children.Add(Text("No matching records.",13,Muted));
  }
 }
}
