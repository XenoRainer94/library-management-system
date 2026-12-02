using System.ComponentModel;
using System.Runtime.CompilerServices;
namespace ClientApp.ViewModels;
public abstract class ViewModelBase : INotifyPropertyChanged {
 public event PropertyChangedEventHandler? PropertyChanged;
 protected void Changed([CallerMemberName]string name="")=>PropertyChanged?.Invoke(this,new(name));
}
