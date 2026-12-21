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
  StackPanel knowledgeContent,todoHeaderHost; ScrollViewer knowledgeScroll; Button[] knowledgeTabs;
  string historyCategory="All categories"; bool historyAllDates=true;
  DateTime? historyFrom,historyTo; int historyLimit=100; bool archiveExpanded; readonly HashSet<string> expandedArchiveCategories=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
  void Build(){
   KnowledgeRules.Ensure(c.S);knowledgeDay=DateTime.Today;Theme();Title=c.S.RobotName+" · Workspace";Background=BackgroundColor;Foreground=Ink;
   var root=new DockPanel{Margin=new Thickness(18,9,18,13)};WindowFrame.SetContent(this,root,visual,true);
   var header=new DockPanel{Margin=new Thickness(0,0,0,12)};DockPanel.SetDock(header,Dock.Top);root.Children.Add(header);
   var actions=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Center};DockPanel.SetDock(actions,Dock.Right);header.Children.Add(actions);
   actions.Children.Add(MakeButton("+ Add item",()=>Edit(null),true));actions.Children.Add(MakeButton("Settings",Settings));
   var heading=new StackPanel();header.Children.Add(heading);heading.Children.Add(Text(c.S.RobotName,24,Blue,true));heading.Children.Add(Text(DateTime.Today.ToString("dddd, dd MMMM yyyy",CultureInfo.InvariantCulture),12,Muted));
   var bar=new DockPanel{Margin=new Thickness(0,0,0,14)};DockPanel.SetDock(bar,Dock.Top);root.Children.Add(bar);
   var searchBox=new StackPanel{Orientation=Orientation.Horizontal,VerticalAlignment=VerticalAlignment.Top};DockPanel.SetDock(searchBox,Dock.Right);bar.Children.Add(searchBox);var searchLabel=Text("Search",12,Muted);searchLabel.VerticalAlignment=VerticalAlignment.Center;searchBox.Children.Add(searchLabel);var query=new TextBox{Width=150,Height=34,Text=search,ToolTip="Search titles, notes, links and solutions",Margin=new Thickness(8,0,0,0),VerticalAlignment=VerticalAlignment.Center};searchBox.Children.Add(query);
   var nav=new WrapPanel();bar.Children.Add(nav);knowledgeTabs=new Button[3];string[] names={"To-do List","Overview","History"};
   for(int i=0;i<names.Length;i++){int page=i;knowledgeTabs[i]=MakeButton(names[i],()=>{knowledgePage=page;search="";query.Text="";historyLimit=100;knowledgeScroll.ScrollToTop();Refresh();},i==knowledgePage);nav.Children.Add(knowledgeTabs[i]);}
   var footer=new DockPanel{Margin=new Thickness(0,10,0,0)};DockPanel.SetDock(footer,Dock.Bottom);root.Children.Add(footer);
   status=Text("",12,Muted);footer.Children.Add(status);
   // The board heading is outside the ScrollViewer, so both global labels stay visible.
   todoHeaderHost=new StackPanel{Visibility=Visibility.Collapsed,Margin=new Thickness(0,0,0,8)};DockPanel.SetDock(todoHeaderHost,Dock.Top);root.Children.Add(todoHeaderHost);
   knowledgeContent=new StackPanel();knowledgeScroll=new ScrollViewer{Content=knowledgeContent,CanContentScroll=false,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};root.Children.Add(knowledgeScroll);
   // Match the visible content width when a scrollbar appears/disappears, including DPI changes.
   var currentScroll=knowledgeScroll;var currentHeader=todoHeaderHost;
   Action alignHeader=()=>{if(currentScroll.ViewportWidth<=0||double.IsInfinity(currentScroll.ViewportWidth)||double.IsNaN(currentScroll.ViewportWidth))return;double gutter=Math.Max(0,currentScroll.ActualWidth-currentScroll.ViewportWidth);var margin=new Thickness(0,0,gutter,8);if(currentHeader.Margin!=margin)currentHeader.Margin=margin;};
   currentScroll.ScrollChanged+=(a,b)=>alignHeader();currentScroll.SizeChanged+=(a,b)=>alignHeader();
   query.TextChanged+=(a,b)=>{search=query.Text;historyLimit=100;Refresh();};
   Refresh();
  }
  protected override void OnPreviewKeyDown(KeyEventArgs e){base.OnPreviewKeyDown(e);if((Keyboard.Modifiers&ModifierKeys.Control)==0||e.Handled||Keyboard.FocusedElement is TextBox)return;if(e.Key==Key.Z||e.Key==Key.Y){UndoAction(e.Key==Key.Y);e.Handled=true;}}
  public void Refresh(){
   if(knowledgeContent==null||refreshing)return;if(knowledgeDay!=DateTime.Today){Build();return;}refreshing=true;try{
    knowledgeDay=DateTime.Today;lastChecked=DateTime.Now;nextDeadline=PerformanceRules.NextDeadline(Pending(),lastChecked);
    for(int i=0;i<knowledgeTabs.Length;i++){var b=knowledgeTabs[i];bool selected=i==knowledgePage;b.Background=selected?Blue:White;b.Foreground=selected?AccentInk:Ink;b.BorderBrush=selected?Blue:Line;}
    knowledgeContent.Children.Clear();todoHeaderHost.Children.Clear();todoHeaderHost.Visibility=Visibility.Collapsed;if(knowledgePage==0)BuildTodo();else if(knowledgePage==1)BuildOverview();else BuildHistory();UpdateStatus();
   }finally{refreshing=false;}
  }
  public void UpdateStatus(){if(status==null)return;var now=DateTime.Now;var next=Rules.NextAlert(c.S,now);status.Text=(c.SaveError!=null?"Unsaved changes · ":"")+(!c.S.Enabled?"Reminders paused":Modular.Quiet(c.S,now)?"Quiet hours":next==DateTime.MaxValue?"No upcoming reminders":next<=now?"Reminder ready when NOVA closes":"Next reminder in "+Math.Ceiling((next-now).TotalMinutes)+" min");if(!refreshing&&(knowledgeDay!=now.Date||PerformanceRules.RefreshDue(lastChecked,nextDeadline,now))&&IsEnabled){if(knowledgeDay!=now.Date)Build();else Refresh();}}
  IEnumerable<Mission> Pending(){return c.S.Tasks.Where(t=>KnowledgeRules.ActivePending(c.S,t));}
  IEnumerable<Mission> SortedPending(IEnumerable<Mission> source){return source.OrderByDescending(x=>x.Pinned).ThenBy(x=>x.Due??DateTime.MaxValue).ThenByDescending(x=>x.CreatedAt);}
  static IEnumerable<Mission> SortedDone(IEnumerable<Mission> source){return source.OrderByDescending(x=>x.CompletedAt??DateTime.MinValue).ThenByDescending(x=>x.CreatedAt);}
  Border KnowledgeTile(UIElement child){var tile=visual.Tile(child);tile.Margin=new Thickness(0,0,0,9);return tile;}
  void BuildTodo(){
   var board=KnowledgeRules.TodoBoard(c.S,knowledgeDay,search);
   todoHeaderHost.Visibility=Visibility.Visible;
   var pageTitle=Text("To-do List",22,Ink,true);pageTitle.Margin=new Thickness(0,0,0,8);todoHeaderHost.Children.Add(pageTitle);
   // Same horizontal insets and columns as the category cards below.
   var headers=TodoColumns();
   var pendingHeader=TodoColumnHeader("To-do",board.PendingCount,Blue,visual.Tint);
   var completedHeader=TodoColumnHeader("Completed Today",board.CompletedCount,Green,visual.GoodTint);
   Grid.SetColumn(completedHeader,2);headers.Children.Add(pendingHeader);headers.Children.Add(completedHeader);
   todoHeaderHost.Children.Add(new Border{Padding=new Thickness(11,0,11,0),Child=headers});
   foreach(var row in board.Rows){
    var cat=row.Category;
    var group=new StackPanel();
    var top=new DockPanel{Margin=new Thickness(0,0,0,5)};group.Children.Add(top);
    var add=MakeButton("+",()=>Edit(null,false,null,new Mission{Category=cat,KnowledgeKind=KnowledgeRules.CategoryKind(c.S,cat)}));
    add.ToolTip="Add item to "+cat;add.Width=26;add.Height=26;add.MinHeight=26;add.Padding=new Thickness(0);add.Margin=new Thickness(8,0,0,0);DockPanel.SetDock(add,Dock.Right);top.Children.Add(add);
    int total=row.Pending.Length+row.Completed.Length;var count=Text(total+(total==1?" item":" items"),12,Muted);count.VerticalAlignment=VerticalAlignment.Center;DockPanel.SetDock(count,Dock.Right);top.Children.Add(count);
    var stripe=new Border{Width=3,Height=16,CornerRadius=new CornerRadius(2),Background=CategoryBrush(row.ColorIndex),VerticalAlignment=VerticalAlignment.Center,Margin=new Thickness(0,0,7,0)};DockPanel.SetDock(stripe,Dock.Left);top.Children.Add(stripe);
    var categoryTitle=Text(cat,15,Ink,true);categoryTitle.VerticalAlignment=VerticalAlignment.Center;top.Children.Add(categoryTitle);
    group.Children.Add(new Border{Height=1,Background=Line,Opacity=.65,Margin=new Thickness(0,0,0,6)});
    var cells=TodoColumns();var pending=TodoItems(row.Pending,false);var completed=TodoItems(row.Completed,true);
    var separator=new Border{Width=1,Background=Line,Opacity=.65,Margin=new Thickness(0,0,0,2)};Grid.SetColumn(separator,1);Grid.SetColumn(completed,2);
    cells.Children.Add(pending);cells.Children.Add(separator);cells.Children.Add(completed);group.Children.Add(cells);
    var tile=new Border{Background=White,BorderBrush=Line,BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(10),Padding=new Thickness(10,6,10,6),Margin=new Thickness(0,0,0,6),Child=group};
    knowledgeContent.Children.Add(tile);
   }
   if(c.S.KnowledgeCategories.Count==0)knowledgeContent.Children.Add(Text("No active categories. Create one in Settings or restore an archived category in History.",13,Muted));
   else if(board.Rows.Length==0)knowledgeContent.Children.Add(Text("No matching items.",13,Muted));
  }
  Grid TodoColumns(){
   var grid=new Grid();
   grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
   grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(12)});
   grid.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
   return grid;
  }
  Border TodoColumnHeader(string name,int total,Brush foreground,Brush tint){
   var panel=new DockPanel();
   var count=Text(total.ToString(CultureInfo.InvariantCulture),16,foreground,true);count.Margin=new Thickness(6,0,0,0);count.VerticalAlignment=VerticalAlignment.Center;DockPanel.SetDock(count,Dock.Right);panel.Children.Add(count);
   var label=Text(name,14,foreground,true);label.VerticalAlignment=VerticalAlignment.Center;panel.Children.Add(label);
   return new Border{Background=tint,CornerRadius=new CornerRadius(7),Padding=new Thickness(10,6,10,6),Child=panel};
  }
  StackPanel TodoItems(Mission[] items,bool completed){
   var list=new StackPanel();
   if(items.Length==0){var empty=Text("—",12,Muted);empty.Margin=new Thickness(5,0,0,0);list.Children.Add(empty);}
   else foreach(var t in items){var card=KnowledgeCard(t,completed);card.Padding=new Thickness(7,5,7,5);card.Margin=new Thickness(0,0,0,3);list.Children.Add(card);}
   return list;
  }
  Grid CategoryColumns(string cat,Mission[] pending,Mission[] completed,bool archived){
   var columns=new Grid();
   columns.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
   columns.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(12)});
   columns.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(1,GridUnitType.Star)});
   var left=CategorySection(cat,false,pending,archived);var right=CategorySection(cat,true,completed,archived);
   Grid.SetColumn(left,0);Grid.SetColumn(right,2);columns.Children.Add(left);columns.Children.Add(right);return columns;
  }
  Border CategorySection(string cat,bool completed,Mission[] items,bool archived){
   var list=new StackPanel();
   var heading=new DockPanel{Margin=new Thickness(0,0,0,9)};list.Children.Add(heading);
   var count=Text(items.Length.ToString(),14,completed?Green:Blue,true);count.Margin=new Thickness(6,0,0,0);DockPanel.SetDock(count,Dock.Right);heading.Children.Add(count);
   heading.Children.Add(Text(completed?(archived?"Completed":"Completed today"):(archived?"Unfinished":"To do"),14,completed?Green:Blue,true));
   if(items.Length==0)list.Children.Add(Text(completed?(archived?"No completed items":"Nothing completed today"):(!archived&&KnowledgeRules.CategoryKind(c.S,cat)==KnowledgeRules.Notes?"Notes are saved directly":"Nothing pending"),12,Muted));
   foreach(var t in items)list.Children.Add(KnowledgeCard(t,completed,archived));
   var section=visual.Tile(list,completed?visual.GoodTint:visual.Tint);section.Padding=new Thickness(10);section.BorderBrush=completed?Green:Blue;return section;
  }
  Border KnowledgeCard(Mission t,bool done,bool readOnly=false){
   readOnly=readOnly||KnowledgeRules.IsArchivedCategory(c.S,t.Category);
   var card=Surface(done?visual.GoodTint:visual.Canvas,9);card.Padding=new Thickness(9);card.Margin=new Thickness(0,0,0,6);
   var row=new DockPanel();card.Child=row;
   if(!done&&!readOnly){var check=new CheckBox{VerticalAlignment=VerticalAlignment.Top,Margin=new Thickness(0,3,8,0),ToolTip="Mark complete"};DockPanel.SetDock(check,Dock.Left);row.Children.Add(check);check.Click+=(a,b)=>{Move(t,SimpleRules.Done);if(!t.Done)check.IsChecked=false;};}
   var more=MakeButton("⋯",()=>{if(readOnly)ArchiveDetails(t);else KnowledgeMenu(t);});more.Padding=new Thickness(5,0,5,0);more.MinHeight=25;more.Margin=new Thickness(4,0,0,0);DockPanel.SetDock(more,Dock.Right);row.Children.Add(more);
   var stack=new StackPanel();row.Children.Add(stack);var title=Text((t.Pinned?"★  ":"")+t.Title,14,done?Green:Ink,true);title.Cursor=Cursors.Hand;title.ToolTip=readOnly?"View archived item":"Edit item";title.MouseLeftButtonUp+=(a,b)=>{if(readOnly)ArchiveDetails(t);else Edit(t);};stack.Children.Add(title);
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
  void Move(Mission t,string lane){var active=OwnedWindows.Cast<Window>().FirstOrDefault(x=>x.IsActive&&x.IsEnabled);c.MoveMission(t,lane,active??this);}
  void BuildOverview(){
   DateTime week=selectedWeek??KnowledgeRules.WeekStart(knowledgeDay);var end=week.AddDays(7);
   var top=new DockPanel{Margin=new Thickness(0,0,0,12)};knowledgeContent.Children.Add(top);
   var controls=new StackPanel{Orientation=Orientation.Horizontal};DockPanel.SetDock(controls,Dock.Right);top.Children.Add(controls);
   controls.Children.Add(MakeButton("←",()=>{selectedWeek=week.AddDays(-7);Refresh();}));controls.Children.Add(MakeButton("This week",()=>{selectedWeek=null;Refresh();}));var next=MakeButton("→",()=>{selectedWeek=week.AddDays(7);if(selectedWeek>=KnowledgeRules.WeekStart(knowledgeDay))selectedWeek=null;Refresh();});next.IsEnabled=week<KnowledgeRules.WeekStart(knowledgeDay);controls.Children.Add(next);
   var title=new StackPanel();top.Children.Add(title);title.Children.Add(Text("Weekly Overview",23,Ink,true));title.Children.Add(Text(week.ToString("dd MMM",CultureInfo.InvariantCulture)+" – "+end.AddDays(-1).ToString("dd MMM yyyy",CultureInfo.InvariantCulture),12,Muted));
   var done=c.S.Tasks.Where(t=>KnowledgeRules.CompletedBetween(t,week,end)).ToArray();
   var progress=KnowledgeRules.WeeklyProgress(c.S,week);var colors=progress.Select((x,i)=>CategoryBrush(i)).ToArray();
   var summary=Text(progress.Sum(x=>x.Completed)+" completed this week  ·  "+progress.Sum(x=>x.PendingNow)+" pending now",13,Muted);summary.Margin=new Thickness(0,0,0,12);knowledgeContent.Children.Add(summary);
   var metrics=new System.Windows.Controls.Primitives.UniformGrid{Columns=3,Margin=new Thickness(0,0,0,9)};knowledgeContent.Children.Add(metrics);
   metrics.SizeChanged+=(a,b)=>{int n=Math.Max(1,Math.Min(4,(int)(metrics.ActualWidth/205)));if(metrics.Columns!=n)metrics.Columns=n;};
   for(int i=0;i<progress.Length;i++){
    var stat=progress[i];var body=new StackPanel();body.Children.Add(Text(KnowledgeRules.CategoryLabel(c.S,stat.Category),15,Ink,true));var values=new Grid{Margin=new Thickness(0,9,0,0)};values.ColumnDefinitions.Add(new ColumnDefinition());values.ColumnDefinitions.Add(new ColumnDefinition());body.Children.Add(values);
    var completed=new StackPanel();completed.Children.Add(Text(stat.Completed.ToString(),25,colors[i],true));completed.Children.Add(Text("Completed this week",11,Muted));values.Children.Add(completed);
    var pending=new StackPanel();pending.Children.Add(Text(stat.PendingNow.ToString(),25,Muted,true));pending.Children.Add(Text("Pending now",11,Muted));Grid.SetColumn(pending,1);values.Children.Add(pending);
    var tile=visual.Tile(body);tile.Margin=new Thickness(0,0,7,7);metrics.Children.Add(tile);
   }
   var chart=new StackPanel();chart.Children.Add(Text("Weekly progress",18,Ink,true));chart.Children.Add(Text(progress.Sum(x=>x.Completed)+" items completed across "+progress.Length+" categories",12,Muted));
   var counts=Enumerable.Range(0,7).Select(day=>progress.Select(x=>x.Daily[day]).ToArray()).ToArray();
   int max=counts.Max(x=>x.Sum());
   if(max==0){var empty=Text("No completed items in this week.",13,Muted);empty.Margin=new Thickness(0,22,0,12);chart.Children.Add(empty);}
   else {
    // Same scale for every day, with directly aligned grid lines and a stable bottom baseline.
    int step=Math.Max(1,(int)Math.Ceiling(max/4.0));double scale=step*Math.Ceiling(max/(double)step);
    const double plotHeight=152;
    var plot=new Grid{Height=202,Margin=new Thickness(0,12,0,3)};plot.ColumnDefinitions.Add(new ColumnDefinition{Width=new GridLength(36)});for(int day=0;day<7;day++)plot.ColumnDefinitions.Add(new ColumnDefinition());chart.Children.Add(plot);
    for(int y=0;y<=scale;y+=step){double bottom=25+plotHeight*y/scale;var line=new Border{Height=1,Background=Line,Opacity=.65,VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(0,0,0,bottom)};Grid.SetColumn(line,1);Grid.SetColumnSpan(line,7);plot.Children.Add(line);var tick=Text(y.ToString(),10,Muted);tick.VerticalAlignment=VerticalAlignment.Bottom;tick.Margin=new Thickness(0,0,0,Math.Max(0,bottom-7));plot.Children.Add(tick);}
    for(int day=0;day<7;day++){
     var data=counts[day];int total=data.Sum();var column=new Grid();Grid.SetColumn(column,day+1);plot.Children.Add(column);
     var stack=new StackPanel{Width=32,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Bottom,Margin=new Thickness(0,0,0,25),ToolTip=string.Join("\n",progress.Select((p,index)=>KnowledgeRules.CategoryLabel(c.S,p.Category)+": "+data[index]))};
     for(int j=data.Length-1;j>=0;j--)if(data[j]>0)stack.Children.Add(new Border{Height=plotHeight*data[j]/scale,Background=colors[j]});
     if(total==0)stack.Children.Add(new Border{Height=2,Background=Line});column.Children.Add(stack);
     var value=Text(total.ToString(),12,Ink,true);value.TextAlignment=TextAlignment.Center;value.VerticalAlignment=VerticalAlignment.Bottom;value.Margin=new Thickness(0,0,0,27+plotHeight*total/scale);column.Children.Add(value);
     var label=Text(week.AddDays(day).ToString("ddd",CultureInfo.InvariantCulture),12,Muted,true);label.TextAlignment=TextAlignment.Center;label.VerticalAlignment=VerticalAlignment.Bottom;label.Margin=new Thickness(0,0,0,3);column.Children.Add(label);
    }
   }
   var legend=new WrapPanel{HorizontalAlignment=HorizontalAlignment.Center};for(int i=0;i<progress.Length;i++){var entry=new StackPanel{Orientation=Orientation.Horizontal,Margin=new Thickness(8,3,8,3)};entry.Children.Add(new Border{Width=9,Height=9,CornerRadius=new CornerRadius(3),Background=colors[i],Margin=new Thickness(0,0,5,0),VerticalAlignment=VerticalAlignment.Center});entry.Children.Add(Text(KnowledgeRules.CategoryLabel(c.S,progress[i].Category),12,Ink,true));legend.Children.Add(entry);}chart.Children.Add(legend);knowledgeContent.Children.Add(KnowledgeTile(chart));
   knowledgeContent.Children.Add(Text("Completed this week",18,Ink,true));var matched=SortedDone(done.Where(t=>KnowledgeRules.Match(t,search))).ToArray();foreach(var cat in matched.GroupBy(t=>t.Category)){var list=new StackPanel();list.Children.Add(Text(KnowledgeRules.CategoryLabel(c.S,cat.Key),15,Ink,true));foreach(var t in cat)list.Children.Add(KnowledgeCard(t,true));knowledgeContent.Children.Add(KnowledgeTile(list));}if(matched.Length==0)knowledgeContent.Children.Add(Text(done.Length==0?"No completed items this week.":"No matching completed items.",13,Muted));
  }
  Brush CategoryBrush(int index){
   uint[] light={0x2478BA,0x17856C,0xA85D12,0x835AC5,0xBA4665,0x257E92,0x827018,0x6854AA,0x557A37,0xAC4D24,0x966CA1,0x4785B5};
   uint[] dark={0x46B5F4,0x36C99B,0xF5A858,0xAF92F5,0xF27898,0x68D3E0,0xE1CD6B,0x959AF0,0xA9D76C,0xEF8D72,0xD2A5E0,0x7A9DDA};
   var palette=c.S.DarkTheme?dark:light;if(index<palette.Length)return B(palette[index]);
   // Additional categories use spaced hues rather than disappearing after the fixed palette.
   double hue=(index*137.508)%360, saturation=c.S.DarkTheme?.65:.70,lightness=c.S.DarkTheme?.65:.39;
   double chroma=(1-Math.Abs(2*lightness-1))*saturation, h=hue/60, x=chroma*(1-Math.Abs(h%2-1)),m=lightness-chroma/2;
   double r=0,g=0,b=0;if(h<1){r=chroma;g=x;}else if(h<2){r=x;g=chroma;}else if(h<3){g=chroma;b=x;}else if(h<4){g=x;b=chroma;}else if(h<5){r=x;b=chroma;}else{r=chroma;b=x;}
   return B(((uint)Math.Round((r+m)*255)<<16)|((uint)Math.Round((g+m)*255)<<8)|(uint)Math.Round((b+m)*255));
  }
  void ArchiveDetails(Mission t){
   StackPanel p;var w=Dialog("Archived item",560,out p);
   Label(p,t.Title);Label(p,t.Category+" · Archived · "+(t.Done?"Completed":"Unfinished"));
   if(t.Due.HasValue)Label(p,"Due: "+t.Due.Value.ToString("dd MMM yyyy HH:mm"));
   if(t.CompletedAt.HasValue)Label(p,"Completed: "+t.CompletedAt.Value.ToString("dd MMM yyyy HH:mm"));
   if(!string.IsNullOrWhiteSpace(t.Notes)){Label(p,"Notes / details");Label(p,t.Notes);}
   if(!string.IsNullOrWhiteSpace(t.SolutionKnowledge)){Label(p,"Solution / knowledge gained");Label(p,t.SolutionKnowledge);}
   if(!string.IsNullOrWhiteSpace(t.WebLink))Label(p,t.WebLink);
   if(t.Subtasks.Count>0){Label(p,"Subtasks");foreach(var sub in t.Subtasks)Label(p,(sub.Done?"✓ ":"□ ")+sub.Title);}
   if(t.Attachments.Count>0){Label(p,"Attachments");foreach(var attachment in t.Attachments)Label(p,attachment);}
   Label(p,"Restore the category to edit or complete this item.");Btn(p,"Close",()=>w.Close());w.ShowDialog();
  }
  void BuildCategoryArchive(){
   var cats=c.S.ArchivedKnowledgeCategories.ToArray();if(cats.Length==0)return;
   var folderBody=new StackPanel();
   var archive=new Expander{Header="Archived categories ("+cats.Length+")",Foreground=Ink,FontSize=15,FontWeight=FontWeights.SemiBold,Content=folderBody,IsExpanded=archiveExpanded||!string.IsNullOrWhiteSpace(search)};
   archive.Expanded+=(a,b)=>{if(b.Source==archive)archiveExpanded=true;};archive.Collapsed+=(a,b)=>{if(b.Source==archive)archiveExpanded=false;};
   knowledgeContent.Children.Add(KnowledgeTile(archive));
   foreach(var cat in cats){
    var items=c.S.Tasks.Where(t=>string.Equals(t.Category,cat,StringComparison.OrdinalIgnoreCase)&&KnowledgeRules.Match(t,search)).ToArray();
    var templates=c.S.Templates.Where(t=>string.Equals(t.Category,cat,StringComparison.OrdinalIgnoreCase)&&KnowledgeRules.Match(t,search)).ToArray();
    if(items.Length==0&&templates.Length==0&&!string.IsNullOrWhiteSpace(search)&&cat.IndexOf(search,StringComparison.OrdinalIgnoreCase)<0)continue;
    var detail=new StackPanel{Margin=new Thickness(0,9,0,0)};var action=new DockPanel{Margin=new Thickness(0,0,0,8)};detail.Children.Add(action);
    var restore=MakeButton("Restore category",()=>{c.Undo.Record(c.S);if(KnowledgeRules.RestoreCategory(c.S,cat)){c.Save();Refresh();}});DockPanel.SetDock(restore,Dock.Right);action.Children.Add(restore);action.Children.Add(Text("All dates · Read-only until restored",12,Muted));
    detail.Children.Add(CategoryColumns(cat,SortedPending(items.Where(t=>!t.Done)).ToArray(),SortedDone(items.Where(t=>t.Done)).ToArray(),true));
    if(templates.Length>0){detail.Children.Add(Text("Templates",14,Ink,true));foreach(var t in templates)detail.Children.Add(KnowledgeCard(t,false,true));}
    var entry=new Expander{Header=cat+" · "+items.Length+" items"+(templates.Length>0?" · "+templates.Length+" templates":""),Content=detail,IsExpanded=expandedArchiveCategories.Contains(cat)||!string.IsNullOrWhiteSpace(search),Foreground=Ink,Margin=new Thickness(0,8,0,0)};
    entry.Expanded+=(a,b)=>{if(b.Source==entry)expandedArchiveCategories.Add(cat);};entry.Collapsed+=(a,b)=>{if(b.Source==entry)expandedArchiveCategories.Remove(cat);};folderBody.Children.Add(entry);
   }
  }
  void BuildHistory(){
   knowledgeContent.Children.Add(Text("History",23,Ink,true));BuildCategoryArchive();var filter=new WrapPanel{Margin=new Thickness(0,8,0,12)};knowledgeContent.Children.Add(filter);
   var categories=new ComboBox{ItemsSource=new[]{"All categories"}.Concat(KnowledgeRules.AllCategories(c.S)).ToArray(),SelectedItem=historyCategory,Width=150,Margin=new Thickness(0,0,8,0)};if(categories.SelectedIndex<0)categories.SelectedIndex=0;filter.Children.Add(categories);categories.SelectionChanged+=(a,b)=>{historyCategory=(string)categories.SelectedItem;historyLimit=100;Refresh();};
   var all=new CheckBox{Content="All dates",IsChecked=historyAllDates,Margin=new Thickness(0,6,8,0)};filter.Children.Add(all);
   var from=new DatePicker{SelectedDate=historyFrom??knowledgeDay.AddDays(-30),IsEnabled=!historyAllDates,Width=115};var to=new DatePicker{SelectedDate=historyTo??knowledgeDay,IsEnabled=!historyAllDates,Width=115};filter.Children.Add(from);filter.Children.Add(to);filter.Children.Add(MakeButton("Apply dates",()=>{if(all.IsChecked!=true&&(!from.SelectedDate.HasValue||!to.SelectedDate.HasValue||from.SelectedDate>to.SelectedDate)){NovaMessage.Show(this,"Choose a valid date range.");return;}historyAllDates=all.IsChecked==true;historyFrom=from.SelectedDate;historyTo=to.SelectedDate;historyLimit=100;Refresh();}));all.Click+=(a,b)=>{from.IsEnabled=to.IsEnabled=all.IsChecked!=true;};
   var matches=SortedDone(c.S.Tasks.Where(t=>t.Done&&(categories.SelectedIndex==0||t.Category==historyCategory)&&KnowledgeRules.Match(t,search)&&(historyAllDates||(t.CompletedAt.HasValue&&t.CompletedAt.Value.Date>=(historyFrom??knowledgeDay.AddDays(-30)).Date&&t.CompletedAt.Value.Date<=(historyTo??knowledgeDay).Date)))).ToArray();
   knowledgeContent.Children.Add(Text(matches.Length+" completed records",13,Muted));foreach(var group in matches.Take(historyLimit).GroupBy(t=>t.CompletedAt?.Date)){var list=new StackPanel();list.Children.Add(Text(group.Key.HasValue?group.Key.Value.ToString("dddd, dd MMM yyyy",CultureInfo.InvariantCulture):"Unknown completion date",14,Muted,true));foreach(var t in group){list.Children.Add(Text(KnowledgeRules.CategoryLabel(c.S,t.Category),11,Muted));list.Children.Add(KnowledgeCard(t,true));}knowledgeContent.Children.Add(KnowledgeTile(list));}if(matches.Length>historyLimit)knowledgeContent.Children.Add(MakeButton("Show more",()=>{historyLimit+=100;Refresh();}));if(matches.Length==0)knowledgeContent.Children.Add(Text("No matching records.",13,Muted));
  }
 }
}
