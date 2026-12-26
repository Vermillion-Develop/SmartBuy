using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MsBox.Avalonia;
using SmartBuy.Services.Api;
using SmartBuy.Services.HelpMethods;
using SmartBuy.Services.Interfaces;
using SmartBuy.Services.StaticClasses;
using SmartBuyShared.Enumerations;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;

namespace SmartBuy.ViewModels;

public partial class CartViewModel : ViewModelBase
{
    private MainViewModel _mainView;
    private IProductApi _productApi;
    private IOrderApi _orderApi;
    public ObservableCollection<ProductInCartUI> GettedProductsInCart {get;} = new()
    {
        new ProductInCartUI()
        {
            Description = "123",
            ProductName =  "Название ебать"
        },
        new ProductInCartUI()
        {
            Description = "123",
            ProductName =  "Название ебать1"
        },
        new ProductInCartUI()
        {
            Description = "123",
            ProductName =  "Название ебать2"
        },
        new ProductInCartUI()
        {
            Description = "123",
            ProductName =  "Название ебать3"
        },
        new ProductInCartUI()
        {
            Description = "123",
            ProductName =  "Название ебать4"
        },
    };

    public ObservableCollection<AdressDTO> GettedAdresses {get;} = new();
    public TypePaymentEnum[] GettedTypePayments {get;} = [TypePaymentEnum.PaymentLater, TypePaymentEnum.PaymentRight];

    [ObservableProperty]
    private string? _error;

    [ObservableProperty]
    private decimal? _totalCost;

    [ObservableProperty]
    private ObservableCollection<ProductDTO>? _products;

    [ObservableProperty]
    private UserDTO? _usr = LoginedUser.Instance.CurrentUser;

    public CartViewModel(MainViewModel main)
    {
        _mainView = main;
        _productApi = new ProductApi();
        _orderApi = new OrderApi();
        _ = GetCartAsync();  
    }

    public async Task GetAdressesAsync()
    {
        try
        {
            var result = await _orderApi.GetAdressesAsync();
            if (!result.IsSuccess || result.Data == null)
            {
                Error = result.ErrorMessage;
                await MessageBoxManager.GetMessageBoxStandard("Ошибка", Error, MsBox.Avalonia.Enums.ButtonEnum.Ok).ShowAsync();
                return;
            }
            GettedAdresses.Clear();
            foreach(var item in result.Data)
            {
                GettedAdresses.Add(item);
            }
        }
        catch (Exception ex)
        {
            Error = ex.Message;
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", Error, MsBox.Avalonia.Enums.ButtonEnum.Ok).ShowAsync();
            return;
        }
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
                GettedProductsInCart.Add(new ProductInCartUI()
                {
                    Id = prod.Id,
                    BytedImage = prod.BytedImage,
                    Description =  prod.Description,
                    IdUser = prod.IdUser,
                    IdOrder = prod.IdOrder,
                    IsAvailable = prod.IsAvailable,
                    IdProduct = prod.IdProduct,
                    Quantity =  prod.Quantity,
                    ProductCost =  prod.ProductCost,
                    ProductName = prod.ProductName,
                    IsSelected = prod.IsSelected,
                    SellerName = prod.SellerName,
                    SecondCategoryName = prod.SecondCategoryName,
                    ReadyImage = DecodeImage.BytesToBitmap(prod.BytedImage)
                });
            }
            TotalCost = 0;
            foreach(var item in GettedProductsInCart)
            {
                TotalCost += item.TotalCost;
            }
        }
        catch(Exception ex)
        {
            Error = ex.Message;
        }
        _ = GetAdressesAsync();
    }

    [RelayCommand]
    public async Task ConfirmTheOrderAsync()
    {
        //Оформление заказа
    }

    [RelayCommand]
    public async Task AddQuantity(ProductInCartUI selected)
    {
        if(selected.Quantity == 99)
        {
            return;
        }
        selected.Quantity++;
        var res = await _orderApi.IncrementProductAsync(selected.Id, selected.IdProduct);
        TotalCost = 0;
        foreach(var item in GettedProductsInCart)
        {
            TotalCost += item.TotalCost;
        }
    }

    [RelayCommand]
    public async Task MinusQuantity(ProductInCartUI selected)
    {
        if(selected.Quantity == 1)
        {
            return;
        }
        selected.Quantity--;
        var res = await _orderApi.DicrementProductAsync(selected.Id, selected.IdProduct);
        TotalCost = 0;
        foreach(var item in GettedProductsInCart)
        {
            TotalCost += item.TotalCost;
        }
    }
}
