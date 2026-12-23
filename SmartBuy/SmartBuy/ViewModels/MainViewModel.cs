using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SmartBuy.Services.StaticClasses;
using SmartBuy.Views;
using SmartBuyShared.Enumerations;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;

namespace SmartBuy.ViewModels;

public partial class MainViewModel : ViewModelBase
{
    [ObservableProperty]
    private object _currentView;

    [ObservableProperty]
    private bool _loginView = false;

    [ObservableProperty]
    private bool _registerView = false;

    public RoleEnum[] GettedRoles { get; } = [RoleEnum.Buyer, RoleEnum.Seller];

    public MainViewModel()
    {
        CurrentView = new PrimaryViewModel(this);
    }

    [RelayCommand]
    public async Task OpenCatalogView()
    {
        CurrentView = new PrimaryViewModel(this);
    }

    [RelayCommand]
    public async Task GoToLoginAsync()
    {
        LoginView = true;
        RegisterView = false;
    }
    [RelayCommand]
    public async Task GoToRegisterAsync()
    {
        LoginView = false;
        RegisterView = true;
    }

    public async Task OpenProductForm(ProductUI product)
    {
        LoginView = true;
        CurrentView = new ProductFormViewModel(this, product);
    }

    [RelayCommand]
    public async Task CloseLoginRegisterView()
    {
        LoginView = false;
        RegisterView = false;
    }
    
}
