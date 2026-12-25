using System;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using SmartBuyShared.Enumerations;
using SmartBuyShared.Models;

namespace SmartBuy.Services.StaticClasses;

public partial class LoginedUser : ObservableObject
{
    // Единая точка доступа вместо static-свойств
    public static LoginedUser Instance { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsLogined))]
    [NotifyPropertyChangedFor(nameof(IsBuyer))]
    [NotifyPropertyChangedFor(nameof(IsSeller))]
    [NotifyPropertyChangedFor(nameof(IsSupport))]
    [NotifyPropertyChangedFor(nameof(IsAdmin))]
    private UserDTO? _currentUser;

    public bool IsLogined => CurrentUser != null;
    public bool IsBuyer => CurrentUser?.Role == RoleEnum.Buyer;
    public bool IsSeller => CurrentUser?.Role == RoleEnum.Seller;
    public bool IsSupport => CurrentUser?.Role == RoleEnum.Supporter;
    public bool IsAdmin => CurrentUser?.Role == RoleEnum.Administrator;

    public void Login(UserDTO? user) => CurrentUser = user;
    public void LogOut() => CurrentUser = null;
}