using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MsBox.Avalonia;
using SmartBuy.Services.Api;
using SmartBuy.Services.Interfaces;
using SmartBuy.Services.StaticClasses;
using SmartBuyShared.ModelsDTO;

namespace SmartBuy.ViewModels;

public partial class ProductFormViewModel : ViewModelBase
{
    [ObservableProperty]
    private ProductUI _selectedProduct;

    [ObservableProperty]
    private string? _error;
    private MainViewModel _mainView;

    private IOrderApi _orderApi;
    public ProductFormViewModel(MainViewModel currentPage, ProductUI prod)
    {
        _mainView = currentPage;
        SelectedProduct = prod;
        _orderApi = new OrderApi();
    }

    [RelayCommand]
    public async Task AddToCartAsync()
    {
        if (!LoginedUser.Instance.IsLogined)
        {
            await _mainView.ChangeVisibilityViewLoginAsync();
        }
        else
        {
            var result = await _orderApi.AddProductToCartAsync(SelectedProduct.Id, LoginedUser.Instance.CurrentUser.Id, 1, (decimal)SelectedProduct.Cost);
            if (!result.IsSuccess)
            {
                Error = result.ErrorMessage;
                return;
            }
            await _mainView.OpenCartAsync();
        }
    }


    
}
