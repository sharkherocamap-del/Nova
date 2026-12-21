using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Runtime.Serialization;
using System.Windows.Media;

namespace Nova {
partial class Robot {
 string[] documentServers=new string[0];string documentConfigError;
 bool documentHover,documentClosed; // While an accepted external drag is active, keep the HWND bounds and target fixed.
 bool documentDragSession;int documentDragGeneration;double feedTouchGuardUntil;
 int acceptedFeeds,completedFeeds,cancelledFeeds;string lastFeedEvent="None";
 public bool FeedingInProgress {get{return DocumentVisual;}}
 bool FeedTouchGuard {get{return DocumentInteraction||wanderClock.Elapsed.TotalSeconds<feedTouchGuardUntil;}}double documentFeedbackUntil,documentLastFrame;readonly DocumentEatSequence documentEat=new DocumentEatSequence();
 string documentResultMood="";DocumentNavigation documentNavigation;bool documentLaunching;
 Border documentNotice;
 FeedingSettings feedingSettings=new FeedingSettings();string feedingConfigError;
 FeedSelectionWindow feedSelection;string pendingFeed;FeedKind pendingKind;
 FeedingSettingsStore FeedStore {get{return new FeedingSettingsStore(Path.GetDirectoryName(c.PathName));}}
 public FeedingSettings CurrentFeedingSettings {get{return feedingSettings.Copy();}}
 public string FeedingSettingsError {get{return feedingConfigError;}}
 bool FeedingPending {get{return feedSelection!=null;}}
 static bool IsFeedingSettingsError(Exception ex){return IsDocumentSettingsError(ex)||ex is SerializationException||ex is System.Xml.XmlException;}
 void ReadFeedingSettings(){try{feedingSettings=FeedStore.Load();feedingConfigError=null;}catch(Exception ex) when(IsFeedingSettingsError(ex)){feedingSettings=new FeedingSettings{Enabled=false,WebSearch=false};feedingConfigError=L("Feeding settings unreadable. Save new settings to repair.","Không đọc được cấu hình. Lưu lại để sửa.");}}
 public bool SaveFeedingSettings(FeedingSettings next,out string error){
  error=null;if(DocumentBusy){error=L("Finish the current feeding interaction first.","Hoàn tất thao tác hiện tại trước.");return false;}
  next=next.Copy();if(next.Provider!=feedingSettings.Provider||next.CustomTemplate!=feedingSettings.CustomTemplate||!next.WebSearch)next.SearchConsent=false;
  try{FeedStore.Save(next);}catch(Exception ex) when(IsFeedingSettingsError(ex)){error=L("Could not save feeding settings.","Không lưu được cấu hình.");return false;}
  ResetDocumentDrop(true);documentNavigation=null;feedingSettings=next;feedingConfigError=null;RefreshFeedingDrop();return true;
 }
 void RefreshFeedingDrop(){AllowDrop=Head.AllowDrop=feedingSettings.Enabled;Head.ToolTip=L("Click: tasks · Double-click: reaction · Drag: move · Right-click: menu","Nhấp: bảng việc · Nhấp đúp: biểu cảm · Kéo: di chuyển · Nhấp phải: menu")+(Head.AllowDrop?"\n"+L("Feed text or document. Shift + Drop: choose action.","Thả văn bản hoặc tài liệu. Shift + thả: chọn thao tác."):"");}
 void CloseFeedSelection(){var w=feedSelection;feedSelection=null;if(w!=null)w.Dismiss();}
 void ShowFeedSelection(string value,bool consent){
  CloseFeedSelection();if(!DocumentAvailable)return;lastFeedEvent=consent?"Waiting for search consent":"Waiting for Text / Document choice";
  var a=Area();string providerLabel=consent&&feedingSettings.Provider=="Custom"?new Uri(feedingSettings.CustomTemplate.Replace("{Query}","NOVAQUERY")).Host:feedingSettings.Provider;var w=new FeedSelectionWindow(c.S,value,consent,providerLabel,kind=>{if(!DocumentAvailable)return;if(consent){if(!feedingSettings.WebSearch)return;var next=feedingSettings.Copy();next.SearchConsent=true;try{FeedStore.Save(next);feedingSettings=next;}catch(Exception ex) when(IsFeedingSettingsError(ex)){DocumentFeedback(L("Could not save search consent. Nothing opened.","Không lưu được lựa chọn. Chưa mở trình duyệt."),4,"Confused");return;} }ExecuteFeed(value,kind);});
  w.Owner=this;var pos=DesktopRules.Panel(a.Left,a.Top,a.Width,a.Height,ax,ay,hw,hh,w.Width,w.Height,c.S.PanelSide);
  if(pos.W<w.Width||pos.H<w.Height){w.Left=Clamp(ax+hw/2-w.Width/2,a.Left,a.Right-w.Width);w.Top=Clamp(ay-w.Height-6,a.Top,a.Bottom-w.Height);}else{w.Left=pos.X;w.Top=pos.Y;}
  feedSelection=w;w.Closed+=(s,e)=>{if(feedSelection==w)feedSelection=null;documentResultMood="";Touch();};
  try{w.Show();}catch(InvalidOperationException){CloseFeedSelection();DocumentFeedback(L("Could not show choices. Nothing opened.","Không hiện được lựa chọn."),4,"Confused");}
 }
 void ExecuteFeed(string value,FeedKind kind){
  if(!DocumentAvailable||!feedingSettings.Enabled)return;
  if(kind==FeedKind.Ask){ShowFeedSelection(value,false);return;}
  if(kind==FeedKind.Document){
   string number;if(!DocumentLookup.TryNumber(value,out number)){DocumentFeedback(L("Invalid document identifier. Nothing opened.","Mã tài liệu không hợp lệ."),4,"Confused");return;}
   if(documentServers.Length==0){DocumentFeedback(L("Document servers not configured or disabled. Open Document Drop Settings.","Chưa cấu hình hoặc đã tắt máy chủ. Mở Cài đặt thả tài liệu."),6,"Confused");return;}
   documentNavigation=new DocumentNavigation(documentServers,number);OpenDocumentCandidate();return;
  }
  if(kind!=FeedKind.Text)return;
  if(!feedingSettings.WebSearch){DocumentFeedback(L("Web search is disabled in Feeding Settings.","Tìm kiếm web đã tắt trong cài đặt."),4,"Confused");return;}
  if(!feedingSettings.SearchConsent){ShowFeedSelection(value,true);return;}
  documentLaunching=true;lastFeedEvent="Launching web search";
  try{var uri=FeedingRules.SearchUri(value,feedingSettings.Provider,feedingSettings.CustomTemplate);Process.Start(new ProcessStartInfo(uri.AbsoluteUri){UseShellExecute=true});lastFeedEvent="Search browser launch requested";if(DocumentAvailable)DocumentFeedback(L("Searching · ","Tìm kiếm · ")+feedingSettings.Provider,4,"Happy");}
  catch(Exception ex) when(ex is ArgumentException||ex is UriFormatException||ex is System.ComponentModel.Win32Exception||ex is InvalidOperationException||ex is System.Security.SecurityException||ex is NotSupportedException){lastFeedEvent="Search browser launch failed";if(DocumentAvailable)DocumentFeedback(L("Browser could not open.","Không mở được trình duyệt."),4,"Confused");}
  finally{documentLaunching=false;}
 }

 DocumentSettingsStore DocumentStore {get{return new DocumentSettingsStore(Path.GetDirectoryName(c.PathName));}}
 DocumentSettings documentSettings=new DocumentSettings(false,new string[0]);
 public DocumentSettings CurrentDocumentSettings {get{return documentSettings;}}
 public string DocumentSettingsError {get{return documentConfigError;}}
 bool DocumentBusy {get{return documentLaunching||documentEat.Active||FeedingPending;}}
 bool DocumentSmiling {get{return documentEat.Smiling;}}
 bool DocumentInteraction {get{return documentDragSession||documentHover||DocumentBusy;}}
 bool DocumentVisual {get{return DocumentInteraction||Head.DocumentMouth>.01||documentResultMood!="";}}
 bool DocumentAnimating {get{return (documentHover&&Head.DocumentMouth<.99)||(!documentHover&&Head.DocumentMouth>.01)||documentEat.Active;}}
 bool DocumentAvailable {get{return BehaviorAvailable&&!ClickThroughActive&&!HasReminder;}}
 void InitDocumentDrop(){
  documentNotice=new Border{Background=VisualTheme.B(0x142337),BorderBrush=PanelAccent(),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(13),Padding=new Thickness(8,4,8,4),Child=new TextBlock{Foreground=Brushes.White,FontSize=12,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center},Visibility=Visibility.Collapsed,IsHitTestVisible=false};canvas.Children.Add(documentNotice);
  ReadFeedingSettings();ReadDocumentConfiguration();PreviewDragEnter+=DocumentDragOver;PreviewDragOver+=DocumentDragOver;PreviewDragLeave+=DocumentDragLeave;PreviewDrop+=DocumentDrop;
 }
 void ReadDocumentConfiguration(){
  try{ApplyDocumentSettings(DocumentStore.Load());documentConfigError=null;}
  catch(Exception ex) when(IsDocumentSettingsError(ex)){ApplyDocumentSettings(new DocumentSettings(false,new string[0]));documentConfigError=L("Document settings could not be read or decrypted. Re-enter or import your URLs and save.","Không đọc hoặc giải mã được cấu hình tài liệu. Nhập hoặc nhập khẩu URL rồi lưu.");}
 }
 static bool IsDocumentSettingsError(Exception ex){return ex is IOException||ex is InvalidDataException||ex is UnauthorizedAccessException||ex is ArgumentException||ex is System.Security.SecurityException||ex is System.Security.Cryptography.CryptographicException;}
 void ApplyDocumentSettings(DocumentSettings settings){
  documentSettings=settings;documentServers=settings.Enabled?settings.Templates:new string[0];
  RefreshFeedingDrop();
 }
 public bool SaveDocumentSettings(DocumentSettings settings,out string error){
  error=null;if(DocumentBusy){error=L("A document interaction is running. Try again shortly.","Đang xử lý tài liệu. Vui lòng thử lại sau.");return false;}
  try{DocumentStore.Save(settings);}catch(Exception ex) when(IsDocumentSettingsError(ex)){error=L("Could not save encrypted settings. Previous settings are unchanged.","Không thể lưu cấu hình mã hóa. Giữ nguyên cấu hình trước.");return false;}
  ResetDocumentDrop(false);documentNavigation=null;ApplyDocumentSettings(settings);documentConfigError=null;return true;
 }
 bool TryDroppedNumber(DragEventArgs e,out string number,out FeedKind kind){
  number=null;kind=FeedKind.Empty;if(!DocumentAvailable||!Head.AllowDrop||documentLaunching||documentEat.Active||dragging||dockDragging||MenuOpen||(e.AllowedEffects&DragDropEffects.Copy)==0)return false;
  try{if(e.Data.GetDataPresent(DataFormats.FileDrop,false))return false;string text=e.Data.GetData(DataFormats.UnicodeText,true) as string;if(text==null)text=e.Data.GetData(DataFormats.Text,true) as string;
   bool force=feedingSettings.ShiftOverride&&(e.KeyStates&DragDropKeyStates.ShiftKey)!=0;
   kind=FeedingRules.Classify(text,force,out number);if(kind==FeedKind.Document&&!feedingSettings.RecognizeDocuments)kind=FeedKind.Ask;
   return kind!=FeedKind.Empty&&kind!=FeedKind.Invalid;
  }catch(Exception ex) when(ex is COMException||ex is InvalidOperationException||ex is ArgumentException||ex is NotSupportedException||ex is System.Security.SecurityException){return false;}
 }
 // Window-level preview handlers avoid losing the target when native 3D/face children change.
 bool OverFeedHead(DragEventArgs e){var pos=e.GetPosition(Head);return pos.X>=0&&pos.Y>=0&&pos.X<Head.ActualWidth&&pos.Y<Head.ActualHeight;}
 void EndFeedDrag(){if(documentDragSession||documentHover)feedTouchGuardUntil=wanderClock.Elapsed.TotalSeconds+.8;documentDragGeneration++;documentHover=false;documentDragSession=false;}
 void DocumentDragOver(object sender,DragEventArgs e){
  documentDragGeneration++;string number;FeedKind kind;bool valid=OverFeedHead(e)&&TryDroppedNumber(e,out number,out kind);
  e.Effects=valid?DragDropEffects.Copy:DragDropEffects.None;e.Handled=true;
  if(valid){
   if(!documentDragSession){documentDragSession=true;documentHover=true;CloseFeedSelection();PrepareFeeding();documentLastFrame=wanderClock.Elapsed.TotalSeconds;documentResultMood="";documentFeedbackUntil=0;documentNotice.Visibility=Visibility.Collapsed;Touch();}
   documentHover=true;Animate();
  }else if(documentHover){documentHover=false;Animate();}
 }
 void DocumentDragLeave(object sender,DragEventArgs e){
  e.Handled=true;if(!documentDragSession)return;
  // WPF can raise leave/enter when changing descendants; allow the next routed over to cancel cleanup.
  int generation=++documentDragGeneration;
  Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Background,new Action(()=>{
   if(generation!=documentDragGeneration||!documentDragSession)return;
   lastFeedEvent="Drag left or cancelled before drop";EndFeedDrag();LayoutRobot();Animate();
  }));
 }
 void DocumentDrop(object sender,DragEventArgs e){
  string number=null;FeedKind kind=FeedKind.Empty;bool valid=OverFeedHead(e)&&TryDroppedNumber(e,out number,out kind);
  e.Handled=true;e.Effects=valid?DragDropEffects.Copy:DragDropEffects.None;EndFeedDrag();
  if(!valid){lastFeedEvent="Drop rejected (target, input, copy effect or availability)";LayoutRobot();Animate();return;}
  // Commit the accepted drop before any animation or layout update.
  acceptedFeeds++;lastFeedEvent="Drop accepted; eating";pendingFeed=number;pendingKind=kind;documentEat.Start();documentNavigation=null;
  CloseFeedSelection();PrepareFeeding();documentLastFrame=wanderClock.Elapsed.TotalSeconds;documentResultMood="";documentFeedbackUntil=0;
  FeedEnergy();Head.DocumentMouth=1;taps.Reset();petHover.Reset();ClearTouch();
  string comment=Say(DialogueEvent.Feeding,true);if(!string.IsNullOrEmpty(comment))DocumentFeedback(comment,DocumentEatSequence.Duration,"");else{documentNotice.Visibility=Visibility.Collapsed;LayoutRobot();}
  Head.Refresh();if(!documentClosed&&IsVisible)Animate();
 }
 public void OpenNextDocumentServer(){
  if(DocumentInteraction||HasReminder||c.SessionSuspended)return;
  if(documentNavigation==null||!documentNavigation.HasNext){NovaMessage.Show(c.S,L("No next server. Drop a document number to start again.","Không còn máy chủ tiếp theo. Thả mã tài liệu để bắt đầu lại."),L("NOVA | Document drop","NOVA | Tài liệu"));return;}
  OpenDocumentCandidate();
 }
 void OpenDocumentCandidate(){
  if(DocumentBusy||HasReminder||c.SessionSuspended||documentNavigation==null||!documentNavigation.HasNext||documentClosed)return;
  PrepareFeeding();documentLaunching=true;
  try{
   string server=documentNavigation.NextLabel;lastFeedEvent="Launching document browser";
   documentNavigation.OpenNext(uri=>{Process.Start(new ProcessStartInfo(uri.AbsoluteUri){UseShellExecute=true});});
   lastFeedEvent="Document browser launch requested";string message=L("Opening document · ","Mở tài liệu · ")+server;
   if(DocumentAvailable)DocumentFeedback(message,4,"Happy");
  }catch(Exception ex) when(ex is System.ComponentModel.Win32Exception||ex is InvalidOperationException||ex is System.Security.SecurityException||ex is NotSupportedException){
   lastFeedEvent="Document browser launch failed";string message=L("Browser could not open. Retry from tray menu.","Không mở được trình duyệt. Thử lại từ menu khay.");
   if(DocumentAvailable)DocumentFeedback(message,4,"Confused");else NovaMessage.Show(c.S,message);
  }finally{documentLaunching=false;}
 }
 void DocumentFeedback(string message,double seconds,string mood){documentResultMood=mood;documentFeedbackUntil=wanderClock.Elapsed.TotalSeconds+seconds;((TextBlock)documentNotice.Child).Text=message;documentNotice.BorderBrush=PanelAccent();documentNotice.Visibility=Visibility.Visible;LayoutRobot();Touch();}
 void ResetDocumentDrop(bool cancel){
  bool wasDragging=documentDragSession;
  if(cancel&&(documentEat.Active||FeedingPending)){cancelledFeeds++;lastFeedEvent="Unfinished feed cancelled by reminder, hide or settings";documentNavigation=null;}else if(wasDragging)lastFeedEvent="Drag cancelled by availability or settings";
  CloseFeedSelection();pendingFeed=null;pendingKind=FeedKind.Empty;documentEat.Cancel();EndFeedDrag();documentResultMood="";documentFeedbackUntil=0;Head.DocumentMouth=0;
  bool hadNotice=documentNotice!=null&&documentNotice.Visibility==Visibility.Visible;if(hadNotice)documentNotice.Visibility=Visibility.Collapsed;if(!documentClosed){if(hadNotice||wasDragging)LayoutRobot();Head.Refresh();}
 }
 bool TickDocumentDrop(){
  double clock=wanderClock.Elapsed.TotalSeconds,dt=Math.Max(0,Math.Min(.12,clock-documentLastFrame));documentLastFrame=clock;
  if(!DocumentAvailable){if(documentDragSession||documentHover||DocumentBusy||Head.DocumentMouth>.01||documentNotice.Visibility==Visibility.Visible)ResetDocumentDrop(true);return false;}
  // Reuse the animation tick. A pending drop is cancelled on hide/standby/click-through, never launched later.
  if(!documentDragSession&&!DocumentBusy&&clock>=documentFeedbackUntil&&documentNotice.Visibility==Visibility.Visible){documentResultMood="";documentNotice.Visibility=Visibility.Collapsed;LayoutRobot();}
  double old=Head.DocumentMouth;
  bool eating=documentEat.Active;
  bool finished=eating&&documentEat.Advance(dt);
  double goal=documentHover?1:documentEat.Mouth;
  // Explicit drop animation is independent of idle personality/animation settings.
  double next=eating?goal:c.S.AnimateRobot&&c.S.PersonalityMode!="Minimal"?old+(goal-old)*(1-Math.Exp(-23*dt)):goal;
  if(Math.Abs(next-goal)<.018)next=goal;
  Head.DocumentMouth=next;
  // The final smile has already been rendered over several ticks before launching.
  if(finished){completedFeeds++;lastFeedEvent="Eating complete; dispatching selected action";string value=pendingFeed;FeedKind kind=pendingKind;pendingFeed=null;pendingKind=FeedKind.Empty;documentNotice.Visibility=Visibility.Collapsed;documentFeedbackUntil=0;LayoutRobot();if(DocumentAvailable&&value!=null)ExecuteFeed(value,kind);else documentNavigation=null;}
  return eating||Math.Abs(next-old)>.00001;
 }
}
}
