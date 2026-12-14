using System;
using System.Windows;
using System.Windows.Controls;
namespace Nova {
 partial class Dashboard {
  public void FeedingSettingsDialog(Window parent=null){
   StackPanel p;var w=Dialog(L("Feeding Settings","Cài đặt cho ăn"),650,out p);if(parent!=null)w.Owner=parent;
   var settings=c.Robot.CurrentFeedingSettings;if(c.Robot.FeedingSettingsError!=null)Label(p,c.Robot.FeedingSettingsError);
   var enabled=Check(p,L("Enable Universal Feeding","Bật cho ăn đa năng"),settings.Enabled);
   var recognize=Check(p,L("Automatically recognize document identifiers","Tự nhận dạng mã tài liệu"),settings.RecognizeDocuments);
   var web=Check(p,L("Enable web search","Bật tìm kiếm web"),settings.WebSearch);
   var shift=Check(p,L("Shift + Drop forces Text / Document choices","Shift + thả: luôn chọn văn bản hoặc tài liệu"),settings.ShiftOverride);
   var provider=Choice(p,L("Search provider","Công cụ tìm kiếm"),FeedingRules.Providers,settings.Provider);
   var custom=Field(p,L("Custom HTTPS search URL with {Query}","URL HTTPS tùy chỉnh có {Query}"),settings.CustomTemplate);custom.MaxLength=2048;
   custom.IsEnabled=settings.Provider=="Custom";provider.SelectionChanged+=(s,e)=>custom.IsEnabled=(string)provider.SelectedItem=="Custom";
   Label(p,L("Text searches send the dropped text to the selected provider. Do not search confidential data. First search asks for consent; changing provider resets consent. No NOVA feeding history is saved.","Tìm kiếm gửi văn bản đến công cụ đã chọn. Không tìm dữ liệu mật. Lần đầu hỏi xác nhận; đổi công cụ sẽ hỏi lại. NOVA không lưu lịch sử cho ăn."));
   var reset=Check(p,L("Ask for search consent again","Hỏi lại xác nhận tìm kiếm"),false);
   Label(p,L("A-B: 2–4 letters/digits before the hyphen; digits in the suffix open a document; letters only ask. Shift + Drop can override. Configure private document servers separately.","A-B: A có 2–4 chữ/số; B có số mở tài liệu, chỉ chữ sẽ hỏi. Shift + thả để chọn. Cấu hình máy chủ tài liệu riêng."));
   Btn(p,L("Document Drop Settings","Cài đặt thả tài liệu"),()=>DocumentDropSettings(w));
   Btn(p,L("Save","Lưu"),()=>{var next=new FeedingSettings{Enabled=enabled.IsChecked==true,RecognizeDocuments=recognize.IsChecked==true,WebSearch=web.IsChecked==true,ShiftOverride=shift.IsChecked==true,Provider=provider.SelectedItem as string,CustomTemplate=custom.Text.Trim(),SearchConsent=settings.SearchConsent&&reset.IsChecked!=true};try{next.Validate();}catch(ArgumentException){NovaMessage.Show(w,L("Choose a provider or enter a valid HTTPS search URL containing {Query} in its query string.","Chọn công cụ hoặc URL HTTPS hợp lệ có {Query} trong chuỗi truy vấn."));return;}string error;if(!c.Robot.SaveFeedingSettings(next,out error)){NovaMessage.Show(w,error);return;}w.Close();});
   Btn(p,L("Cancel","Hủy"),()=>w.Close());w.ShowDialog();
  }
 }
}
