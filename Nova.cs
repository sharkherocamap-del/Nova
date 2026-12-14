using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Win32;
using WF = System.Windows.Forms;

namespace Nova {
static class Program {
 [STAThread] public static void Main(string[] args){
  if(args.Length>0&&args[0]=="--apply-nova-update"){GitHubUpdate.Apply(args);return;}
  bool first; using(var mutex=new System.Threading.Mutex(true,"Local\\NOVA.TaskCompanion",out first)){
   if(!first){MessageBox.Show("NOVA is already running. Check the system tray.");return;}
   var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
   Core core=null;try{core=new Core();}catch(Exception ex){MessageBox.Show("NOVA could not start. Your task files have not been intentionally reset. Check your Windows configuration and backups.\n"+ex.Message,"NOVA startup",MessageBoxButton.OK,MessageBoxImage.Error);return;}
   try{app.Run();}finally{core.Dispose();}
  }
 }
}
class Core : IDisposable {
 internal readonly System.Collections.Generic.Dictionary<string,Dashboard.BoardFilter> BoardFilters=new System.Collections.Generic.Dictionary<string,Dashboard.BoardFilter>();
 public State S; public readonly string PathName=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"NOVA","tasks.json");
 readonly StateStore store; bool saveDirty; DateTime retrySaveAt=DateTime.MinValue; public string SaveError {get;private set;}
 public bool SessionSuspended {get;private set;} bool locked, suspended;
 public GitHubUpdate Updates; public Robot Robot; public Dashboard Dash; public readonly WorkClock Work=new WorkClock(); public WorkWindow WorkPanel; readonly System.Diagnostics.Stopwatch workTime=System.Diagnostics.Stopwatch.StartNew(); readonly DateTime workEpoch=DateTime.UtcNow; DateTime WorkNow {get{return workEpoch+workTime.Elapsed;}} WF.NotifyIcon tray; DispatcherTimer timer; DesktopHotkeys hotkeys; bool exiting; DateTime bubbleUntil=DateTime.MaxValue,workNoticeUntil=DateTime.MinValue; Random rng=new Random(); public readonly TaskUndo Undo=new TaskUndo(); DateTime backupCheck=DateTime.MinValue; DateTime lastWallClock=DateTime.Now; DateTime briefingNoticeUntil=DateTime.MinValue; bool startupGreetingPending=true;
 public Core(){ store=new StateStore(PathName); S=store.Load(DateTime.Now);try{string snapshot=Path.Combine(Path.GetDirectoryName(PathName),"before-v"+System.Reflection.Assembly.GetExecutingAssembly().GetName().Version.ToString(3)+".json");if(File.Exists(PathName)&&!File.Exists(snapshot))File.Copy(PathName,snapshot,false);}catch(Exception ex){MessageBox.Show("Upgrade snapshot could not be written. Please create a backup.\n"+ex.Message);} UiText.Vietnamese=S.Language=="vi"; if(store.RecoveryMessage!=null)MessageBox.Show(store.RecoveryMessage,"NOVA recovery",MessageBoxButton.OK,MessageBoxImage.Warning); Robot=new Robot(this); var source=Robot.InitializeDesktop(); Robot.Place(); Robot.ClearBubble(); if(!Robot.ApplyClickThrough())S.ClickThrough=false; Robot.RefreshDesktop(); hotkeys=new DesktopHotkeys(source,Hotkey);hotkeys.Configure(S.GlobalHotkeys);
  tray=new WF.NotifyIcon{Icon=System.Drawing.SystemIcons.Information,Text="NOVA Task Companion",Visible=true};
  var menu=new WF.ContextMenuStrip(); menu.Items.Add("Open dashboard",null,(s,e)=>Open());  menu.Items.Add("Settings",null,(s,e)=>{Open();if(Dash!=null&&Dash.IsEnabled)Dash.Settings();}); menu.Items.Add("Desktop settings",null,(s,e)=>OpenDesktop()); menu.Items.Add("Companion behavior",null,(s,e)=>OpenCompanion()); menu.Items.Add("Wandering settings",null,(s,e)=>OpenWandering()); menu.Items.Add("Feeding Settings",null,(s,e)=>OpenFeedingSettings()); menu.Items.Add("Document Drop Settings",null,(s,e)=>OpenDocumentSettings()); menu.Items.Add("Open next document server",null,(s,e)=>Robot.OpenNextDocumentServer()); menu.Items.Add("Housing settings",null,(s,e)=>OpenHousingSettings());menu.Items.Add("Charge now",null,(s,e)=>Robot.ChargeNow());menu.Items.Add("Leave dock",null,(s,e)=>Robot.LeaveDock()); menu.Items.Add("Return robot home",null,(s,e)=>{if(Robot.CurrentHousing.Enabled)Robot.ChargeNow();else Robot.StopWandering();}); menu.Items.Add("Companion status (debug)",null,(s,e)=>NovaMessage.Show(S,Robot.BehaviorStatus(),"NOVA | Companion status")); menu.Items.Add("Wandering status (debug)",null,(s,e)=>NovaMessage.Show(S,Robot.WanderingStatus(),"NOVA | Wandering status")); menu.Items.Add("Customize robot",null,(s,e)=>OpenAppearance());menu.Items.Add("Advanced robot workshop",null,(s,e)=>OpenWorkshop()); menu.Items.Add(S.Language=="vi"?"Trang trí theo mùa":"Seasonal appearance",null,(s,e)=>OpenSeasonal()); menu.Items.Add("Use cached 3D (safe mode)",null,(s,e)=>{S.RobotRenderer="Cached 3D";Robot.ApplyAppearance();Save();}); menu.Items.Add("Toggle click-through",null,(s,e)=>ToggleClickThrough()); menu.Items.Add("Toggle mini task list",null,(s,e)=>Robot.ToggleMini()); menu.Items.Add("Hide / show robot",null,(s,e)=>Toggle()); menu.Items.Add("Pause / resume reminders",null,(s,e)=>Pause()); menu.Items.Add("Snooze 10 minutes",null,(s,e)=>Snooze(10)); menu.Items.Add("Remind now",null,(s,e)=>Remind(true)); menu.Items.Add("Check for updates",null,(s,e)=>Updates.Check(true)); menu.Items.Add("Exit NOVA",null,(s,e)=>Exit()); tray.ContextMenuStrip=menu; tray.DoubleClick+=(s,e)=>Open(); tray.BalloonTipClicked+=(s,e)=>Open();
  Updates=new GitHubUpdate(this);
  timer=new DispatcherTimer{Interval=TimeSpan.FromSeconds(1)}; timer.Tick+=(s,e)=>Tick(); timer.Start();
  SystemEvents.SessionSwitch+=SessionChanged; SystemEvents.PowerModeChanged+=PowerChanged; Application.Current.SessionEnding+=OnSessionEnding;
 }
 public bool Save(bool background=false,bool force=false){
  saveDirty=true;
  if(background&&!force&&DateTime.UtcNow<retrySaveAt)return false;
  try{store.Save(S);Work.Saved();saveDirty=false;SaveError=null;retrySaveAt=DateTime.MinValue;if(tray!=null)tray.Text="NOVA Task Companion";return true;}
  catch(Exception e){bool first=SaveError==null;SaveError=e.Message;if(tray!=null)tray.Text="NOVA - unsaved changes (retrying)";retrySaveAt=DateTime.UtcNow.AddSeconds(30);if(first&&!background)NovaMessage.Show(S,"NOVA could not save data. Your changes remain in memory and will be retried.\n"+e.Message,"NOVA",MessageBoxButton.OK,MessageBoxImage.Warning);return false;}
 }
 void OnSessionEnding(object sender,SessionEndingCancelEventArgs e){Robot.SaveCompanionEnergy();TickWork(false);Save(true,true);}
 void SessionChanged(object sender,SessionSwitchEventArgs e){if(e.Reason!=SessionSwitchReason.SessionLock&&e.Reason!=SessionSwitchReason.SessionUnlock)return;bool value=e.Reason==SessionSwitchReason.SessionLock;var app=Application.Current;if(app==null)return;app.Dispatcher.BeginInvoke(new Action(()=>{if(exiting)return;locked=value;ApplySessionState();}));}
 void PowerChanged(object sender,PowerModeChangedEventArgs e){if(e.Mode!=PowerModes.Suspend&&e.Mode!=PowerModes.Resume)return;bool value=e.Mode==PowerModes.Suspend;var app=Application.Current;if(app==null)return;app.Dispatcher.BeginInvoke(new Action(()=>{if(exiting)return;suspended=value;ApplySessionState();}));}
 void ApplySessionState(){bool next=locked||suspended;if(next==SessionSuspended)return;SessionSuspended=next;if(next){bubbleUntil=DateTime.MaxValue;workNoticeUntil=briefingNoticeUntil=DateTime.MinValue;Robot.ClearBubble();if(Work.Active&&!Work.Paused){Work.PauseForStandby(S,WorkNow);SyncWork();Save(true);}}else{Work.DiscardGap(WorkNow);}Robot.RefreshDesktop();Update();}
 public string RestoreState(State next){
  TickWork(false);briefingNoticeUntil=DateTime.MinValue;var dir=Path.GetDirectoryName(PathName);Directory.CreateDirectory(dir);string recovery=Path.Combine(dir,"before-restore-"+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"-"+Guid.NewGuid().ToString("N")+".json");BackupData.Write(recovery,S);
  // Commit on disk first. Keep existing in-memory state untouched if the write fails.
  Rules.ResetSchedule(next,DateTime.Now);store.Save(next);saveDirty=false;SaveError=null;retrySaveAt=DateTime.MinValue;if(tray!=null)tray.Text="NOVA Task Companion";backupCheck=DateTime.MinValue;workNoticeUntil=DateTime.MinValue;Work.Cancel();Work.Saved();S=next;Undo.Clear();BoardFilters.Clear();if(Dash!=null)Dash.ResetBoardFilters();UiText.Vietnamese=S.Language=="vi";S.WorkFocus=false;Robot.UpdateWork();bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();Robot.Topmost=S.Top;Robot.ApplyAppearance(false);Robot.Place();ApplyDesktop();Update();return recovery;
 }
 public void OpenTask(string id){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();var task=S.Tasks.FirstOrDefault(t=>t.Id==id);if(task!=null&&Dash!=null){Dash.RevealTask(task);Dash.Edit(task);}}
 public void DismissBubble(){bubbleUntil=DateTime.MaxValue;workNoticeUntil=briefingNoticeUntil=DateTime.MinValue;Robot.ClearBubble(true);}
 public void ToggleDashboard(){if(exiting||(Dash!=null&&(!Dash.IsEnabled||Dash.OwnedWindows.Cast<Window>().Any(w=>w.IsVisible))))return;if(DashboardVisible){Dash.Hide();return;}Open();}
 public void Open(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Robot.StopWandering();briefingNoticeUntil=DateTime.MinValue;workNoticeUntil=DateTime.MinValue;bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();if(Dash==null){Dash=new Dashboard(this);var a=Robot.Area();Dash.Width=Math.Min(Dash.Width,a.Width);Dash.Height=Math.Min(Dash.Height,a.Height);Dash.WindowStartupLocation=WindowStartupLocation.Manual;Dash.Left=a.Left+Math.Max(0,(a.Width-Dash.Width)/2);Dash.Top=a.Top+Math.Max(0,(a.Height-Dash.Height)/2);Dash.Closed+=(s,e)=>Dash=null;}Dash.Refresh();Dash.Show();if(Dash.WindowState==WindowState.Minimized)Dash.WindowState=WindowState.Normal;Dash.Activate();}
 public void ToggleLanguage(){S.Language=S.Language=="vi"?"en":"vi";UiText.Vietnamese=S.Language=="vi";Save();if(Dash!=null){Dash.Close();}Open();}
 
 public void OpenCompanion(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.CompanionSettings();}
 public void OpenToday(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.ShowToday();}
 public void OpenAdd(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.AddFromCompanion();}
 public void OpenHousingSettings(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.HousingSettingsDialog();}
 public void OpenFeedingSettings(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.FeedingSettingsDialog();}
 public void OpenDocumentSettings(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.DocumentDropSettings();}
 public void OpenSettings(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.Settings();}
 public void OpenWork(){if(!S.FocusModule)return;if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();if(Dash!=null)Dash.Advanced();}
 public void SyncWork(){bool was=S.WorkFocus;S.WorkFocus=S.FocusModule&&S.WorkQuiet&&Work.Focus;if(!was&&S.WorkFocus){bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();}Robot.UpdateWork();if(WorkPanel!=null)WorkPanel.UpdateClock();}
 public bool StartWork(string kind,Mission task){if(!S.FocusModule||SessionSuspended||!Work.Start(S,kind,task,WorkNow))return false;Robot.StopWandering();if(S.WorkQuiet&&Work.Focus){bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();}SyncWork();Modular.Log(S,task,"Started "+kind);Save();Update();return true;}
 public void ToggleWorkPause(){TickWork(false);if(!Work.Active)return;if(Work.Paused)Work.Resume(WorkNow);else Work.Pause(S,WorkNow);if(S.WorkQuiet&&Work.Focus){bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();}SyncWork();Save();Update();}
 public void StopWork(){TickWork(false);Work.Cancel();SyncWork();Save();Update();}
 public void StopWorkFor(Mission task){if(Work.Active&&Work.TaskId==task.Id)StopWork();}
 bool TickWork(bool notify=true){bool was=Work.Active;var workNow=WorkNow;bool gap=Work.PauseAfterGap(workNow);string finished=Work.Tick(S,workNow);SyncWork();if(gap||finished!=null||(was&&!Work.Active)||Work.NeedsCheckpoint)Save(true);if(gap||(was&&!Work.Active))Update();if(finished!=null&&notify&&!SessionSuspended&&!Rules.Suppressed(S,DateTime.Now)&&!Robot.FullscreenHidden){string msg=finished=="Focus"?"Focus session complete!\nTime for a "+(WorkRules.LongBreakDue(S)?"long":"short")+" break.":"Break complete!\nReady for your next mission?";if(!DashboardVisible&&!Robot.HasReminder){int seconds=S.Duration==0?15:S.Duration;PresentNotice(msg,"Reminder",DateTime.Now,seconds);workNoticeUntil=DateTime.Now.AddSeconds(Math.Max(5,seconds));}}return finished!=null;}
 public void OpenSeasonal(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();if(Dash!=null)Dash.SeasonalAppearance();}
 public void OpenWorkshop(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.WorkshopDialog();}
 public void OpenAppearance(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();if(Dash!=null)Dash.Appearance();}
 public void OpenPet(){if(!S.PetModule)return;if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();if(Dash!=null)Dash.PetWindow();}
 public void Toggle(){S.Hidden=!S.Hidden;bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();if(!S.Hidden)Robot.Place();Robot.RefreshDesktop();Save();Update();}
 public void Pause(){S.Enabled=!S.Enabled;S.SnoozeUntil=null;ResetSchedule();}
 public void Snooze(int minutes){if(!S.Enabled)return;S.SnoozeUntil=DateTime.Now.AddMinutes(minutes);bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();Save();Update();}
 public void Focus(int minutes){if(!S.FocusModule)return;S.FocusUntil=DateTime.Now.AddMinutes(minutes);bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();Save();Update();}
 public void EndFocus(){S.FocusUntil=null;ResetSchedule();}
 public void ResetSchedule(){Rules.ResetSchedule(S,DateTime.Now);workNoticeUntil=briefingNoticeUntil=DateTime.MinValue;bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();Save();Update();}
 public void Update(){if(Dash!=null)Dash.Refresh();}
 public void Celebrate(){bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();Robot.Celebrate();}
 bool DashboardVisible {get{return Dash!=null&&Dash.IsVisible&&Dash.WindowState!=WindowState.Minimized;}}
 void Tick(){if(exiting)return;if(saveDirty&&DateTime.UtcNow>=retrySaveAt)Save(true);if(SessionSuspended)return;Updates.Tick();var now=DateTime.Now;if(ReleaseRules.RebaseClock(S,lastWallClock,now)){backupCheck=DateTime.MinValue;workNoticeUntil=briefingNoticeUntil=DateTime.MinValue;bubbleUntil=DateTime.MaxValue;Robot.ClearBubble();Save(true);}lastWallClock=now;Robot.RefreshDesktop();if(Rules.Suppressed(S,now)||Robot.FullscreenHidden){Robot.ClearBubble();bubbleUntil=DateTime.MaxValue;workNoticeUntil=briefingNoticeUntil=DateTime.MinValue;}else if(!Robot.HasReminder)bubbleUntil=DateTime.MaxValue;bool workFinished=S.FocusModule&&TickWork();DailyBackup(now);if(bubbleUntil!=DateTime.MaxValue && now>=bubbleUntil){bubbleUntil=DateTime.MaxValue;Robot.ClearBubble(true);}bool greeted=!workFinished&&!Robot.FeedingInProgress&&TryStartupGreeting(now);bool briefed=!greeted&&!workFinished&&!Robot.FeedingInProgress&&!Robot.MenuOpen&&!Robot.HasReminder&&AssistantRules.CanBrief(S,now,Robot.FullscreenHidden,DashboardVisible,now<workNoticeUntil||now<briefingNoticeUntil);if(briefed)DeliverBriefing(now);if(!greeted&&!briefed&&!workFinished&&!Robot.MenuOpen&&!Robot.HasReminder&&now>=workNoticeUntil&&now>=briefingNoticeUntil&&!Robot.FullscreenHidden&&!DashboardVisible&&!Rules.Suppressed(S,now)&&now>=Rules.NextAlert(S,now))Remind(false);if(DashboardVisible)Dash.UpdateStatus();Robot.UpdateMini(!DashboardVisible&&!Robot.HasReminder&&!Rules.Suppressed(S,now));}
 bool TryStartupGreeting(DateTime now){if(!startupGreetingPending)return false;if(!GreetingRules.Due(S,now)){startupGreetingPending=false;return false;}bool blocked=DashboardVisible||Robot.MenuOpen||Robot.HasReminder||Robot.HasUpdate||Robot.FullscreenHidden||SessionSuspended||Work.Active||Robot.Celebrating||now<workNoticeUntil||now<briefingNoticeUntil||S.Hidden||!S.CompanionModule||!Robot.IsVisible||Rules.NextAlert(S,now)<=now;
  if(!GreetingRules.CanGreet(S,now,blocked))return false;bool summary=S.GreetingSummary||(S.SmartModule&&S.BriefingEnabled&&AssistantRules.BriefingDue(S,now));if(S.LastBriefing.HasValue&&S.LastBriefing.Value.Date>=now.Date)summary=false;string text=GreetingRules.Text(S,now,rng.Next(3),summary);PresentNotice(text,"Greeting",now,12);S.LastGreeting=now.Date;if(summary&&S.SmartModule&&S.BriefingEnabled)S.LastBriefing=now.Date;startupGreetingPending=false;briefingNoticeUntil=now.AddSeconds(12);Save(true);return true;}
 void DeliverBriefing(DateTime now){string msg=AssistantRules.Briefing(S,now);int seconds=S.Duration==0?15:S.Duration;PresentNotice(msg,"Reminder",now,seconds);S.LastBriefing=now.Date;briefingNoticeUntil=now.AddSeconds(Math.Max(5,seconds));Save(true);}
 void PresentNotice(string msg,string mood,DateTime now,int seconds){bubbleUntil=DateTime.MaxValue;if(!S.Hidden&&S.CompanionModule){Robot.ShowBubble(msg,mood);if(Robot.PanelFits){bubbleUntil=seconds==0?DateTime.MaxValue:now.AddSeconds(seconds);Robot.PlayReminderSound(mood=="Overdue");return;}Robot.ClearBubble();}tray.ShowBalloonTip(5000,S.RobotName,msg.Length>250?msg.Substring(0,247)+"...":msg,WF.ToolTipIcon.Info);if(workNoticeUntil<now.AddSeconds(5))workNoticeUntil=now.AddSeconds(5);}
 public void OpenAssistant(){if(!S.SmartModule)return;if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.AssistantSettings();}
 public void OpenBriefing(){if(!S.SmartModule)return;if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.BriefingWindow();}
 public void Remind(bool manual){if(exiting||SessionSuspended||DashboardVisible)return;if(manual)Robot.RefreshDesktop();var now=DateTime.Now;if(Rules.Suppressed(S,now)||Robot.FullscreenHidden)return;
 var pending=S.Tasks.Where(t=>!t.Done).OrderBy(t=>Modular.PersonalAt(t,now)<=now?0:1).ThenBy(t=>Modular.PersonalAt(t,now)<=now?Modular.PersonalAt(t,now):DateTime.MaxValue).ThenByDescending(t=>t.Pinned).ThenBy(t=>t.Due??DateTime.MaxValue).ThenByDescending(Rules.Priority).ToList();if(pending.Count==0){Robot.ClearBubble();return;}
 int late=pending.Count(t=>t.Due.HasValue&&t.Due.Value<=now);int soon=pending.Count(t=>t.Due.HasValue&&t.Due.Value>now&&t.Due.Value<=now.AddHours(1));var first=pending[0];
 int personalCount=pending.Count(t=>Modular.PersonalAt(t,now)<=now);bool personal=personalCount>0;
 string title=AssistantRules.ShortTitle(first.Title);string fallback=personal?"Task reminder!":late>0?"Deadline alert!":soon>0?"A mission is due soon!":Personality.Greeting(S.PersonalityMode,rng.Next(100));string msg=(S.SmartModule?AssistantRules.Phrase(S,pending.Count,late,soon,title,fallback):fallback)+"\n"+pending.Count+" pending · "+late+" overdue · "+soon+" soon\nNext: "+title+(personalCount>1?"\n"+personalCount+" individual reminders due; open board to review.":"");
 PresentNotice(msg,late>0?"Overdue":"Reminder",now,S.Duration);ReleaseRules.AcknowledgeDisplayed(S,now,personal?first.Id:null);Save(true);}
 void Hotkey(int id){if(exiting)return;switch(id){case 0:Open();break;case 1:break;case 2:Toggle();break;case 3:ToggleClickThrough();break;}}
 public void OpenWandering(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.WanderingSettings();}
 public void OpenDesktop(){if(exiting||(Dash!=null&&!Dash.IsEnabled))return;Open();Dash.DesktopSettings();}
 public string HotkeyStatus {get{return hotkeys.Status(S.GlobalHotkeys);}}
 public void ApplyDesktop(){hotkeys.Configure(S.GlobalHotkeys);if(!Robot.ApplyClickThrough()){S.ClickThrough=Robot.ClickThroughActive;NovaMessage.Show(S,"Windows could not change NOVA click-through mode. Use the tray to retry.");}Robot.RefreshDesktop();}
 public void ToggleClickThrough(){S.ClickThrough=!S.ClickThrough;ApplyDesktop();Save();Update();}
 public bool Startup {get{try{using(var k=Registry.CurrentUser.OpenSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run"))return k!=null&&k.GetValue("NOVA")!=null;}catch{return false;}}}
 public void SetStartup(bool on){try{using(var k=Registry.CurrentUser.CreateSubKey(@"Software\Microsoft\Windows\CurrentVersion\Run")){if(on)k.SetValue("NOVA","\""+System.Reflection.Assembly.GetExecutingAssembly().Location+"\"");else k.DeleteValue("NOVA",false);}}catch(Exception e){NovaMessage.Show(S,e.Message);}}
 public void DailyBackup(DateTime now){if(!S.DailyBackup||now<backupCheck)return;backupCheck=now.AddMinutes(5);try{var dir=Path.Combine(Path.GetDirectoryName(PathName),"DailyBackups");Directory.CreateDirectory(dir);var path=Path.Combine(dir,"NOVA-"+now.ToString("yyyyMMdd",System.Globalization.CultureInfo.InvariantCulture)+".json");if(File.Exists(path)){try{BackupData.Read(path,now);}catch(Exception){File.Copy(path,path+".invalid-"+Guid.NewGuid().ToString("N"),false);BackupData.Write(path,S);}}else BackupData.Write(path,S);S.LastDailyBackup=now.Date;Save(true);foreach(var f in Directory.GetFiles(dir,"NOVA-????????.json").Where(x=>ReleaseRules.IsDailyBackupName(Path.GetFileName(x))).OrderByDescending(x=>x,StringComparer.Ordinal).Skip(14))File.Delete(f);backupCheck=now.Date.AddDays(1);}catch(Exception e){System.Diagnostics.Trace.WriteLine("Daily backup failed: "+e.GetType().Name);}}
 public bool CanInstallUpdate {get{return !exiting&&!SessionSuspended&&(Dash==null||(Dash.IsEnabled&&!Dash.OwnedWindows.Cast<Window>().Any(w=>w.IsVisible)));}}
 public bool PrepareUpdate(){if(!CanInstallUpdate)return false;Robot.SaveCompanionEnergy();TickWork(false);if(Work.Active){Work.Cancel();SyncWork();}return Save(true,true);}
 public void ExitForUpdate(){exiting=true;timer.Stop();hotkeys.Dispose();tray.Visible=false;Application.Current.Shutdown();}
 public void Exit(){if(exiting)return;Robot.SaveCompanionEnergy();TickWork(false);if(!Save(true,true)&&NovaMessage.Show(S,"Unsaved changes remain. Exit anyway?\n"+SaveError,"NOVA",MessageBoxButton.YesNo,MessageBoxImage.Warning)!=MessageBoxResult.Yes)return;exiting=true;Work.Cancel();S.WorkFocus=false;timer.Stop();hotkeys.Dispose();tray.Visible=false;Application.Current.Shutdown();}
 public void Dispose(){if(Updates!=null)Updates.Dispose();if(Application.Current!=null)Application.Current.SessionEnding-=OnSessionEnding;SystemEvents.SessionSwitch-=SessionChanged;SystemEvents.PowerModeChanged-=PowerChanged;timer.Stop();if(!exiting)hotkeys.Dispose();tray.Dispose();}
}
}
