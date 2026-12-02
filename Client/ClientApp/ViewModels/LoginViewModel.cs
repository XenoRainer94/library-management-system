using System.Windows.Input;
using ClientApp.Services;
using ClientApp.Views;
namespace ClientApp.ViewModels;
public class LoginViewModel : ViewModelBase {
 readonly ApiService api=new(); string email="librarian@example.com", password="", message="";
 public string Email {get=>email;set{email=value;Changed();}} public string Password {get=>password;set{password=value;Changed();}} public string Message {get=>message;set{message=value;Changed();}}
 public ICommand LoginCommand {get;}
 public LoginViewModel(){LoginCommand=new Command(async()=>await Login());}
 async Task Login(){try{await api.Login(Email,Password);Password="";Message="";var vm=new ItemsViewModel(api);await vm.Load();await Application.Current!.MainPage!.Navigation.PushAsync(new ItemsPage(vm));}catch(Exception){Message="Помилка входу або з'єднання з сервером";}}
}
