using System.Collections.Generic;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartBuyShared.Enumerations;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;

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

    public async Task OpenProductForm(ProductUI product)
    {
        CurrentView = new ProductFormViewModel(this, product);
    }

   

}
