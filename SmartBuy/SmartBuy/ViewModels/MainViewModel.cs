using CommunityToolkit.Mvvm.ComponentModel;

namespace SmartBuy.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private object _currentView;
    public MainViewModel()
    {
        CurrentView = new PrimaryViewModel(this);
    }
}
