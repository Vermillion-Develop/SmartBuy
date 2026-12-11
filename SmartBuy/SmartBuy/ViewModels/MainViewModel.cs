using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SmartBuy.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private object _currentView;
    public MainViewModel()
    {
        CurrentView = new PrimaryViewModel(this);
    }

    [RelayCommand]
    public async Task OpenCatalogView()
    {
        CurrentView = new PrimaryViewModel(this);
    }
}
