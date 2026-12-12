using System;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Nova {
partial class Robot {
 string[] documentServers=new string[0];string documentConfigError;
 bool documentHover,documentClosed;double documentFeedbackUntil,documentLastFrame;readonly DocumentEatSequence documentEat=new DocumentEatSequence();
 string documentResultMood="";DocumentNavigation documentNavigation;bool documentLaunching;
 Border documentNotice;
 DocumentSettingsStore DocumentStore {get{return new DocumentSettingsStore(Path.GetDirectoryName(c.PathName));}}
 DocumentSettings documentSettings=new DocumentSettings(false,new string[0]);
 public DocumentSettings CurrentDocumentSettings {get{return documentSettings;}}
 public string DocumentSettingsError {get{return documentConfigError;}}
 bool DocumentBusy {get{return documentLaunching||documentEat.Active;}}
 bool DocumentSmiling {get{return documentEat.Smiling;}}
 bool DocumentInteraction {get{return documentHover||DocumentBusy;}}
 bool DocumentVisual {get{return DocumentInteraction||Head.DocumentMouth>.01||documentResultMood!="";}}
 bool DocumentAnimating {get{return (documentHover&&Head.DocumentMouth<.99)||(!documentHover&&Head.DocumentMouth>.01)||documentEat.Active;}}
 bool DocumentAvailable {get{return !documentClosed&&IsVisible&&!fadingOut&&!ClickThroughActive&&!c.SessionSuspended&&!FullscreenHidden&&!c.S.Hidden&&c.S.CompanionModule;}}
 void InitDocumentDrop(){
  documentNotice=new Border{Background=VisualTheme.B(0x142337),BorderBrush=PanelAccent(),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(13),Padding=new Thickness(8,4,8,4),Child=new TextBlock{Foreground=Brushes.White,FontSize=12,TextAlignment=TextAlignment.Center,TextWrapping=TextWrapping.Wrap,VerticalAlignment=VerticalAlignment.Center},Visibility=Visibility.Collapsed,IsHitTestVisible=false};canvas.Children.Add(documentNotice);
  ReadDocumentConfiguration();Head.PreviewDragEnter+=DocumentDragOver;Head.PreviewDragOver+=DocumentDragOver;Head.PreviewDragLeave+=DocumentDragLeave;Head.PreviewDrop+=DocumentDrop;
 }
 void ReadDocumentConfiguration(){
  try{ApplyDocumentSettings(DocumentStore.Load());documentConfigError=null;}
  catch(Exception ex) when(IsDocumentSettingsError(ex)){ApplyDocumentSettings(new DocumentSettings(false,new string[0]));documentConfigError=L("Document settings could not be read or decrypted. Re-enter or import your URLs and save.","Không đọc hoặc giải mã được cấu hình tài liệu. Nhập hoặc nhập khẩu URL rồi lưu.");}
 }
 static bool IsDocumentSettingsError(Exception ex){return ex is IOException||ex is InvalidDataException||ex is UnauthorizedAccessException||ex is ArgumentException||ex is System.Security.SecurityException||ex is System.Security.Cryptography.CryptographicException;}
 void ApplyDocumentSettings(DocumentSettings settings){
  documentSettings=settings;documentServers=settings.Enabled?settings.Templates:new string[0];
  Head.AllowDrop=documentServers.Length>0;
  Head.ToolTip=L("Click: tasks · Double-click: reaction · Drag: move · Right-click: menu","Nhấp: bảng việc · Nhấp đúp: biểu cảm · Kéo: di chuyển · Nhấp phải: menu")+(Head.AllowDrop?"\n"+L("Drop a document number to open the first server.","Thả mã tài liệu để mở máy chủ đầu tiên."):"");
 }
 public bool SaveDocumentSettings(DocumentSettings settings,out string error){
  error=null;if(DocumentBusy){error=L("A document interaction is running. Try again shortly.","Đang xử lý tài liệu. Vui lòng thử lại sau.");return false;}
  try{DocumentStore.Save(settings);}catch(Exception ex) when(IsDocumentSettingsError(ex)){error=L("Could not save encrypted settings. Previous settings are unchanged.","Không thể lưu cấu hình mã hóa. Giữ nguyên cấu hình trước.");return false;}
  ResetDocumentDrop(false);documentNavigation=null;ApplyDocumentSettings(settings);documentConfigError=null;return true;
 }
 bool TryDroppedNumber(DragEventArgs e,out string number){
  number=null;if(!DocumentAvailable||!Head.AllowDrop||DocumentBusy||dragging||wander.Active||MenuOpen||(e.AllowedEffects&DragDropEffects.Copy)==0)return false;
  try{if(e.Data.GetDataPresent(DataFormats.FileDrop,false))return false;string text=e.Data.GetData(DataFormats.UnicodeText,true) as string;if(text==null)text=e.Data.GetData(DataFormats.Text,true) as string;return DocumentLookup.TryNumber(text,out number);}
  catch(Exception ex) when(ex is COMException||ex is InvalidOperationException||ex is ArgumentException||ex is NotSupportedException||ex is System.Security.SecurityException){return false;}
 }
 void DocumentDragOver(object sender,DragEventArgs e){
  string number;bool valid=TryDroppedNumber(e,out number);e.Effects=valid?DragDropEffects.Copy:DragDropEffects.None;e.Handled=true;
  if(valid){if(!documentHover){documentLastFrame=wanderClock.Elapsed.TotalSeconds;documentHover=true;documentResultMood="";documentFeedbackUntil=0;if(documentNotice.Visibility==Visibility.Visible){documentNotice.Visibility=Visibility.Collapsed;LayoutRobot();}taps.Reset();petHover.Reset();ClearTouch();Touch();Animate();}}
  else if(documentHover){documentHover=false;Animate();}
 }
 void DocumentDragLeave(object sender,DragEventArgs e){e.Handled=true;if(documentHover){documentHover=false;Animate();}}
 void DocumentDrop(object sender,DragEventArgs e){
  string number;bool valid=TryDroppedNumber(e,out number);e.Handled=true;e.Effects=valid?DragDropEffects.Copy:DragDropEffects.None;documentHover=false;if(!valid){Animate();return;}
  documentNavigation=new DocumentNavigation(documentServers,number);
  documentLastFrame=wanderClock.Elapsed.TotalSeconds;documentResultMood="";documentFeedbackUntil=0;
  if(documentNotice.Visibility==Visibility.Visible){documentNotice.Visibility=Visibility.Collapsed;LayoutRobot();}
  documentEat.Start();Head.DocumentMouth=1;taps.Reset();petHover.Reset();ClearTouch();Touch();
  Head.Refresh();if(!documentClosed&&IsVisible)Animate();
 }
 public void OpenNextDocumentServer(){
  if(DocumentBusy)return;
  if(documentNavigation==null||!documentNavigation.HasNext){NovaMessage.Show(c.S,L("No next server. Drop a document number to start again.","Không còn máy chủ tiếp theo. Thả mã tài liệu để bắt đầu lại."),L("NOVA | Document drop","NOVA | Tài liệu"));return;}
  OpenDocumentCandidate();
 }
 void OpenDocumentCandidate(){
  if(DocumentBusy||documentNavigation==null||!documentNavigation.HasNext||documentClosed)return;
  documentLaunching=true;
  try{
   string server=documentNavigation.NextLabel;
   documentNavigation.OpenNext(uri=>{Process.Start(new ProcessStartInfo(uri.AbsoluteUri){UseShellExecute=true});});
   string message=L("Opening document · ","Mở tài liệu · ")+server;
   if(DocumentAvailable)DocumentFeedback(message,4,"Happy");
  }catch(Exception ex) when(ex is System.ComponentModel.Win32Exception||ex is InvalidOperationException||ex is System.Security.SecurityException||ex is NotSupportedException){
   string message=L("Browser could not open. Retry from tray menu.","Không mở được trình duyệt. Thử lại từ menu khay.");
   if(DocumentAvailable)DocumentFeedback(message,4,"Confused");else NovaMessage.Show(c.S,message);
  }finally{documentLaunching=false;}
 }
 void DocumentFeedback(string message,double seconds,string mood){documentResultMood=mood;documentFeedbackUntil=wanderClock.Elapsed.TotalSeconds+seconds;((TextBlock)documentNotice.Child).Text=message;documentNotice.BorderBrush=PanelAccent();documentNotice.Visibility=Visibility.Visible;LayoutRobot();Touch();}
 void ResetDocumentDrop(bool cancel){
  if(cancel&&documentEat.Active)documentNavigation=null;
  documentEat.Cancel();documentHover=false;documentResultMood="";documentFeedbackUntil=0;Head.DocumentMouth=0;
  if(documentNotice!=null&&documentNotice.Visibility==Visibility.Visible){documentNotice.Visibility=Visibility.Collapsed;if(!documentClosed)LayoutRobot();}if(!documentClosed)Head.Refresh();
 }
 bool TickDocumentDrop(){
  double clock=wanderClock.Elapsed.TotalSeconds,dt=Math.Max(0,Math.Min(.12,clock-documentLastFrame));documentLastFrame=clock;
  if(!DocumentAvailable){if(documentHover||DocumentBusy||Head.DocumentMouth>.01||documentNotice.Visibility==Visibility.Visible)ResetDocumentDrop(true);return false;}
  // Reuse the animation tick. A pending drop is cancelled on hide/standby/click-through, never launched later.
  if(!DocumentBusy&&clock>=documentFeedbackUntil&&documentNotice.Visibility==Visibility.Visible){documentResultMood="";documentNotice.Visibility=Visibility.Collapsed;LayoutRobot();}
  double old=Head.DocumentMouth;
  bool eating=documentEat.Active;
  bool finished=eating&&documentEat.Advance(dt);
  double goal=documentHover?1:documentEat.Mouth;
  // Explicit drop animation is independent of idle personality/animation settings.
  double next=eating?goal:c.S.AnimateRobot&&c.S.PersonalityMode!="Minimal"?old+(goal-old)*(1-Math.Exp(-23*dt)):goal;
  if(Math.Abs(next-goal)<.018)next=goal;
  Head.DocumentMouth=next;
  // The final smile has already been rendered over several ticks before launching.
  if(finished){if(DocumentAvailable)OpenDocumentCandidate();else documentNavigation=null;}
  return eating||Math.Abs(next-old)>.00001;
 }
}
}
