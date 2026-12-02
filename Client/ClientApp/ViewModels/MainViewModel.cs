using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using ClientApp.Services;
namespace ClientApp.ViewModels;
public class MainViewModel : INotifyPropertyChanged {
 readonly ApiService api=new(); string email="librarian@example.com",password="",message="",status="Книги";
 public string Email {get=>email;set{email=value;Changed();}} public string Password {get=>password;set{password=value;Changed();}} public string Message {get=>message;set{message=value;Changed();}} public string Status {get=>status;set{status=value;Changed();}} public ObservableCollection<Book> Books {get;}=new(); public Book? SelectedBook {get;set;}
 public ICommand LoginCommand {get;} public ICommand ReloadCommand {get;} public ICommand SelectCommand {get;} public ICommand RequestCommand {get;}
 public MainViewModel(){LoginCommand=new Command(async()=>await Login());ReloadCommand=new Command(async()=>await Load());SelectCommand=new Command<Book>(async b=>{SelectedBook=b;Message="";await Application.Current!.MainPage!.Navigation.PushAsync(new Views.ActionPage(this));});RequestCommand=new Command(async()=>await Request());}
 async Task Login(){try{await api.Login(Email,Password);Password="";Message="";await Load();await Application.Current!.MainPage!.Navigation.PushAsync(new Views.ItemsPage(this));}catch(Exception){Message="Помилка входу або з'єднання з сервером";}}
 async Task Load(){try{var books=await api.Books();Books.Clear();foreach(var b in books)Books.Add(b);Status="Книги";}catch(Exception){Message="Не вдалося завантажити книги";}}
 async Task Request(){try{if(SelectedBook==null)return;await api.Request(SelectedBook.Id);Message="Запит створено";}catch(Exception){Message="Не вдалося створити запит";}}
 public event PropertyChangedEventHandler? PropertyChanged; void Changed([CallerMemberName]string name="")=>PropertyChanged?.Invoke(this,new(name));
}
