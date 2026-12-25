using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MsBox.Avalonia;
using SmartBuy.Services.StaticClasses;
using SmartBuyShared.ModelsDTO;

namespace SmartBuy.ViewModels;

public partial class ProductFormViewModel : ViewModelBase
{
    [ObservableProperty]
    private ProductUI _selectedProduct;

    [ObservableProperty]
    private string? _name;
    private MainViewModel _mainView;
    public ProductFormViewModel(MainViewModel currentPage, ProductUI prod)
    {
        _mainView = currentPage;
        SelectedProduct = prod;
    }

    [RelayCommand]
    public async Task AddToCartAsync()
    {
        if (!LoginedUser.Instance.IsLogined)
        {
            await _mainView.ChangeVisibilityViewLoginAsync();
        }
    }
    
}
