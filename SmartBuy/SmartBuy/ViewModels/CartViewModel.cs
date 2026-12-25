using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using SmartBuy.Services.Api;
using SmartBuy.Services.Interfaces;
using SmartBuy.Services.StaticClasses;
using SmartBuyShared.Models;

namespace SmartBuy.ViewModels;

public partial class CartViewModel : ViewModelBase
{
    private MainViewModel _mainView;
    private IProductApi _productApi;
    public ObservableCollection<ProductInCartDTO> GettedProductsInCart {get;} = new()
    {
        new ProductInCartDTO()
        {
            Description = "123",
            ProductName =  "Название ебать"
        },
        new ProductInCartDTO()
        {
            Description = "123",
            ProductName =  "Название ебать1"
        },
        new ProductInCartDTO()
        {
            Description = "123",
            ProductName =  "Название ебать2"
        },
        new ProductInCartDTO()
        {
            Description = "123",
            ProductName =  "Название ебать3"
        },
        new ProductInCartDTO()
        {
            Description = "123",
            ProductName =  "Название ебать4"
        },
    };

    [ObservableProperty]
    private string? _error;

    public CartViewModel(MainViewModel main)
    {
        _mainView = main;
        _productApi = new ProductApi();
        // _ = GetCartAsync();
    }

    public async Task GetCartAsync()
    {
        try
        {
            var result = await _productApi.GetUserCartAsync(LoginedUser.Instance.CurrentUser.Id);
            if (!result.IsSuccess ||  result.Data == null)
            {
                Error = result.ErrorMessage;
                return;
            }
            GettedProductsInCart.Clear();
            foreach(var prod in result.Data)
            {
                GettedProductsInCart.Add(prod);
            }
        }
        catch(Exception ex)
        {
            Error = ex.Message;
        }
    }
}
