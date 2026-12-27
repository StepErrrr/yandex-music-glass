using System.Windows;
namespace Glass;
sealed class Widget:Window {
 readonly Media media;
 public Widget(){
  Width=360;Height=150;Title="Yandex Music Glass";
  media=new(Dispatcher,()=>Content=media!.Title,()=>{});
  Loaded+=async (_,_)=>await media.Start();
  Closed+=(_,_)=>media.Dispose();
 }
}
