using System;
using System.Collections.ObjectModel;
using SmartBuy.Services.Api;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Models;
namespace SmartBuy.ViewModels;

public partial class ProfileViewModel : ViewModelBase
{

    private MainViewModel _mainView;
    private IUserApi _userApi;
    public ProfileViewModel(MainViewModel main)
    {
        _mainView = main;
        _userApi = new UserApi();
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
