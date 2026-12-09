using System;
using System.Windows;
using System.Windows.Controls;
namespace Nova {
 partial class Dashboard {
  public void ShowToday(){today=true;archived=false;search="";categoryFilter="All categories";RememberBoardFilters();Build();}
  public void AddFromCompanion(){if(IsEnabled)Edit(null);}
  public void CompanionSettings(){if(!IsEnabled)return;StackPanel p;var w=Dialog(L("Companion behavior","Hành vi robot"),570,out p);var greet=Check(p,L("Daily startup greeting","Chào mỗi ngày khi khởi động"),c.S.GreetingEnabled);var name=Field(p,L("Your nickname (optional)","Tên gọi của bạn (không bắt buộc)"),c.S.GreetingName);name.MaxLength=40;var summary=Check(p,L("Include today's task summary","Kèm tóm tắt việc hôm nay"),c.S.GreetingSummary);var radial=Check(p,L("Radial quick-action menu on right-click","Menu vòng tròn khi nhấp phải"),c.S.RadialMenu);Label(p,L("One greeting per local calendar day. Deferred during quiet hours, focus, lock, fullscreen or open task windows. A summary replaces the daily briefing for that day if enabled.","Chào một lần mỗi ngày. Hoãn khi giờ yên lặng, tập trung, khóa máy, toàn màn hình hoặc mở bảng. Tóm tắt thay cho bản tin ngày nếu bật."));Btn(p,L("Preview greeting","Xem thử lời chào"),()=>{var sample=new State{Language=c.S.Language,GreetingName=name.Text,BirthdayMonth=c.S.BirthdayMonth,BirthdayDay=c.S.BirthdayDay,Tasks=c.S.Tasks};NovaMessage.Show(w,GreetingRules.Text(sample,DateTime.Now,0,summary.IsChecked==true),L("Daily greeting","Lời chào ngày mới"));});Btn(p,L("Save","Lưu"),()=>{c.S.GreetingEnabled=greet.IsChecked==true;c.S.GreetingName=GreetingRules.CleanName(name.Text);c.S.GreetingSummary=summary.IsChecked==true;c.S.RadialMenu=radial.IsChecked==true;c.Save();w.Close();});Btn(p,L("Cancel","Hủy"),()=>w.Close());w.ShowDialog();}
 }
}
