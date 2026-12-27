using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartBuy.Services.Api;
using SmartBuy.Services.Interfaces;
using SmartBuy.Services.StaticClasses;
using SmartBuyShared.Models;
namespace SmartBuy.ViewModels;

public partial class ProfileViewModel : ViewModelBase
{

    private MainViewModel _mainView;
    private IUserApi _userApi;
    private IOrderApi _orderApi;
    
    [ObservableProperty]
    private UserDTO? _usr;

    [ObservableProperty]
    private string? _error;
    public ProfileViewModel(MainViewModel main)
    {
        _mainView = main;
        _userApi = new UserApi();
        _orderApi = new OrderApi();
        _usr = LoginedUser.Instance.CurrentUser;
        _ = GetOrdersAsync();
    }

    public ObservableCollection<OrderDTO> GettedOrders {get;} = new();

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
    }

    [RelayCommand]
    public async Task OpenOrderAsync()
    {
        await _mainView.OpenOrderView();
    }

    [RelayCommand]
    public async Task QuitFromAccount()
    {
        LoginedUser.Instance.LogOut();
        await _mainView.OpenCatalogView();
    }




}
