using System.Collections.ObjectModel;
using System.Windows.Input;
using ClientApp.Services;
using ClientApp.Views;
namespace ClientApp.ViewModels;
public class ItemsViewModel : ViewModelBase {
 readonly ApiService api; string message="";
 public string Message {get=>message;set{message=value;Changed();}} public ObservableCollection<Book> Books {get;}=new();
 public ICommand ReloadCommand {get;} public ICommand SelectCommand {get;}
 public ItemsViewModel(ApiService api){this.api=api;ReloadCommand=new Command(async()=>await Load());SelectCommand=new Command<Book>(async b=>await Application.Current!.MainPage!.Navigation.PushAsync(new ActionPage(new ActionViewModel(api,b))));}
 public async Task Load(){try{var books=await api.Books();Books.Clear();foreach(var b in books)Books.Add(b);}catch(Exception){Message="Не вдалося завантажити книги";}}
}
