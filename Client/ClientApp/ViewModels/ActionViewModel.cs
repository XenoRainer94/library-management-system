using System.Windows.Input;
using ClientApp.Services;
namespace ClientApp.ViewModels;
public class ActionViewModel : ViewModelBase {
 readonly ApiService api; string message="";
 public Book SelectedBook {get;} public string Message {get=>message;set{message=value;Changed();}} public ICommand RequestCommand {get;}
 public ActionViewModel(ApiService api,Book book){this.api=api;SelectedBook=book;RequestCommand=new Command(async()=>await Request());}
 async Task Request(){try{await api.Request(SelectedBook.Id);Message="Запит створено";}catch(Exception){Message="Не вдалося створити запит";}}
}
