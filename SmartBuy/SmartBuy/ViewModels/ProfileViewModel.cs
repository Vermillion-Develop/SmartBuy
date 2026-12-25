using System;
using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using SmartBuy.Services.Api;
using SmartBuy.Services.Interfaces;
using SmartBuy.Services.StaticClasses;
using SmartBuyShared.Models;
namespace SmartBuy.ViewModels;

public partial class ProfileViewModel : ViewModelBase
{

    private MainViewModel _mainView;
    private IUserApi _userApi;
    
    [ObservableProperty]
    private UserDTO? _usr;
    public ProfileViewModel(MainViewModel main)
    {
        _mainView = main;
        _userApi = new UserApi();
        _usr = LoginedUser.Instance.CurrentUser;
    }

    public ObservableCollection<Order> GettedOrders {get;} = new()
    {
        new Order()
        {
            DateOrdered = DateTime.UtcNow,
            DateStatusChanged  =  DateTime.UtcNow,
            Home = "Ебанешься"
        },
        new Order()
        {
            DateOrdered = DateTime.UtcNow,
            DateStatusChanged  =  DateTime.UtcNow,
            Home = "Ебанешься2"
        },
        new Order()
        {
            DateOrdered = DateTime.UtcNow,
            DateStatusChanged  =  DateTime.UtcNow,
            Home = "Ебанешься3"
        },
        new Order()
        {
            DateOrdered = DateTime.UtcNow,
            DateStatusChanged  =  DateTime.UtcNow,
            Home = "Ебанешься4"
        },
    };




}
