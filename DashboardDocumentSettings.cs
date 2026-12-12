using System;
using System.Windows;
using System.Windows.Controls;
namespace Nova {
 partial class Dashboard {
  public void DocumentDropSettings(Window parent=null){
   StackPanel p;var w=Dialog(L("Document Drop Settings","Cài đặt thả tài liệu"),650,out p);if(parent!=null)w.Owner=parent;
   w.Width=Math.Min(580,SystemParameters.WorkArea.Width-20);
   var settings=c.Robot.CurrentDocumentSettings;var values=settings.Templates;
   Label(p,L("Private to this Windows account. No server URLs are built into NOVA.","Riêng tư cho tài khoản Windows này. NOVA không chứa sẵn URL máy chủ."));
   if(c.Robot.DocumentSettingsError!=null)Label(p,c.Robot.DocumentSettingsError);
   var enabled=Check(p,L("Enable document drop","Bật thả tài liệu"),settings.Enabled);
   var show=Check(p,L("Show server URLs","Hiện URL máy chủ"),false);
   var masked=new PasswordBox[3];var visible=new TextBox[3];
   for(int i=0;i<3;i++){
    Label(p,L("Priority ","Ưu tiên ")+(i+1)+" · "+L("Suggested: ","Gợi ý: ")+new[]{"AP","EU","AM"}[i]);
    var initial=i<values.Length?values[i]:"";
    masked[i]=new PasswordBox{Password=initial,MaxLength=2048,FontSize=13,Padding=new Thickness(8),Background=BackgroundColor,Foreground=Ink,BorderBrush=Line,BorderThickness=new Thickness(1)};
    visible[i]=new TextBox{Text="",MaxLength=2048,FontSize=13,Padding=new Thickness(8),Background=BackgroundColor,Foreground=Ink,BorderBrush=Line,BorderThickness=new Thickness(1),TextWrapping=TextWrapping.Wrap,Visibility=Visibility.Collapsed};
    p.Children.Add(masked[i]);p.Children.Add(visible[i]);
   }
   Action<bool> reveal=on=>{for(int i=0;i<3;i++){if(on){visible[i].Text=masked[i].Password;masked[i].Visibility=Visibility.Collapsed;visible[i].Visibility=Visibility.Visible;}else{masked[i].Password=visible[i].Text;visible[i].Clear();visible[i].Visibility=Visibility.Collapsed;masked[i].Visibility=Visibility.Visible;}}};
   show.Checked+=(s,e)=>reveal(true);show.Unchecked+=(s,e)=>reveal(false);
   Label(p,L("Enter HTTP(S) templates ending in /{DocumentNumber}. Blank fields are skipped; order is top to bottom. NOVA opens one link and uses manual next-server fallback. No automatic HTTP check.","Nhập mẫu HTTP(S) kết thúc bằng /{DocumentNumber}. Bỏ qua ô trống; thứ tự từ trên xuống. NOVA mở một liên kết, chuyển máy chủ thủ công, không tự kiểm tra HTTP."));
   Label(p,L("Saved using Windows encryption (DPAPI). Import only URLs you trust. HTTP is not encrypted in transit. Legacy TXT is retained for rollback; after verifying settings you can delete it.","Lưu bằng mã hóa Windows (DPAPI). Chỉ nhập URL tin cậy. HTTP không mã hóa khi truyền. Giữ tệp TXT cũ để khôi phục; có thể xóa sau khi kiểm tra."));
   var row=new WrapPanel{Margin=new Thickness(0,12,0,0)};p.Children.Add(row);
   Btn(row,L("Import TXT…","Nhập TXT…"),()=>{
    var dialog=new Microsoft.Win32.OpenFileDialog{Filter="Text files (*.txt)|*.txt|All files (*.*)|*.*",CheckFileExists=true,Multiselect=false};
    if(dialog.ShowDialog(w)!=true)return;
    try{var imported=DocumentLookup.LoadTemplates(dialog.FileName);if(imported.Length==0){NovaMessage.Show(w,L("No server templates found.","Không tìm thấy mẫu máy chủ."));return;}new DocumentSettings(true,imported);for(int i=0;i<3;i++){string value=i<imported.Length?imported[i]:"";masked[i].Password=value;visible[i].Text=show.IsChecked==true?value:"";}enabled.IsChecked=true;}
    catch(Exception ex) when(ex is System.IO.IOException||ex is System.IO.InvalidDataException||ex is UnauthorizedAccessException||ex is ArgumentException||ex is System.Security.SecurityException){NovaMessage.Show(w,L("Invalid or unreadable TXT. Use up to three valid, unique templates.","TXT không hợp lệ hoặc không đọc được. Dùng tối đa ba mẫu hợp lệ, không trùng."));}
   });
   Btn(row,L("Save","Lưu"),()=>{
    string[] entries=new string[3];for(int i=0;i<3;i++)entries[i]=show.IsChecked==true?visible[i].Text:masked[i].Password;
    DocumentSettings next;try{next=new DocumentSettings(enabled.IsChecked==true,entries);}catch(ArgumentException){NovaMessage.Show(w,L("Enter valid, unique HTTP(S) templates ending in /{DocumentNumber}. Enable requires at least one URL.","Nhập mẫu HTTP(S) hợp lệ, không trùng, kết thúc bằng /{DocumentNumber}. Cần ít nhất một URL để bật."));return;}
    string error;if(!c.Robot.SaveDocumentSettings(next,out error)){NovaMessage.Show(w,error);return;}w.Close();
   });Btn(row,L("Cancel","Hủy"),()=>w.Close());
   w.Closed+=(s,e)=>{foreach(var field in visible)field.Clear();foreach(var field in masked)field.Password="";};w.ShowDialog();
  }
 }
}
