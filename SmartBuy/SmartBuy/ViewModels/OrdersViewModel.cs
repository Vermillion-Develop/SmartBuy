using System;
using System.Collections.ObjectModel;
using System.Linq;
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

public partial class OrdersViewModel : ViewModelBase
{
   
    private IOrderApi _orderApi;
    private IProductApi _productApi;
    private MainViewModel _mainView;
    public ObservableCollection<OrderDTO> GettedOrders {get;} = new();
    public ObservableCollection<ProductInCartUI> GettedProductsUI {get;} = new();
    public ObservableCollection<ProductInCartUI> ProductInOrder {get;  set;} = new();

    [ObservableProperty]
    private string? _error;

    [ObservableProperty]
    private OrderDTO? _selectedOrder;
    
    public OrdersViewModel(MainViewModel main)
    {
        _mainView = main;
        _orderApi = new OrderApi();
        _productApi = new ProductApi();
        _ = GetOrdersAsync();
    }

    private async Task GetOrdersAsync()
    {
        try
        {
            var result = await _orderApi.GetOrdersAsync(LoginedUser.Instance.CurrentUser.Id);
            if (!result.IsSuccess || result.Data == null)
            {
                Error = result.ErrorMessage;
                return; 
            }
            GettedOrders.Clear();
            foreach(var item in result.Data)
            {
                GettedOrders.Add(item);
            }
        }
        catch (Exception ex)
        {
            return;
        }
        await GetProductsInCart();
    }

    private async Task GetProductsInCart()
    {
        try
        {
            var result = await _productApi.GetCartOrderAsync(LoginedUser.Instance.CurrentUser.Id);
            if(!result.IsSuccess || result.Data == null)
            {
                return;
            }
            GettedProductsUI.Clear();
            ProductInOrder.Clear();
            foreach(var item in result.Data)
            {
                GettedProductsUI.Add(new ProductInCartUI()
                {
                    Id = item.Id,
                    Description = item.Description,
                    IdOrder = item.IdOrder,
                    IdUser = item.IdUser,
                    IsAvailable = item.IsAvailable,
                    IdProduct = item.IdProduct,
                    ProductCost = item.ProductCost,
                    BytedImage = item.BytedImage,
                    IsSelected = item.IsSelected,
                    ProductName = item.ProductName,
                    Quantity = item.Quantity,
                    SecondCategoryName = item.SecondCategoryName,
                    SellerName =  item.SellerName,
                    ReadyImage = DecodeImage.BytesToBitmap(item.BytedImage)
                });
            }
        }
        catch (Exception ex)
        {
            return;
        }
    }

    [RelayCommand]
    public async Task ChangeStatusOrderAsync()
    {
        if(SelectedOrder == null)
        {
            Error = "Выберите заказ для отмены";
            return;
        }
        var result = await _orderApi.ChangeStatusOrder(SelectedOrder.Id, OrderStatusEnum.Denied);
        if (result.IsSuccess)
        {
            await GetOrdersAsync();
        }
    }
    async partial void OnSelectedOrderChanged(OrderDTO? value)
    {
        if (value.Status ==  OrderStatusEnum.Denied)
        {
            value.OrderDenied = false;
        }
        ProductInOrder.Clear();
        foreach (var item in GettedProductsUI.Where(x => x.IdOrder == value.Id))
        {
            ProductInOrder.Add(item);
        }
    }


}
