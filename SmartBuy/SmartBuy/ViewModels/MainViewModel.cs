using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MsBox.Avalonia;
using SmartBuy.Services.Api;
using SmartBuy.Services.Interfaces;
using SmartBuy.Services.StaticClasses;
using SmartBuy.Views;
using SmartBuyShared.Enumerations;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;
using Tmds.DBus.Protocol;

namespace SmartBuy.ViewModels;

public partial class MainViewModel : ViewModelBase
{

    private IUserApi _userApi;

    [ObservableProperty]
    private bool _searchActive = true;

    #region Views

        [ObservableProperty]
        private object _currentView;

        [ObservableProperty]
        private bool _loginView = false;

        [ObservableProperty]
        private bool _registerView = false;

    #endregion

    public RoleEnum[] GettedRoles { get; } = [RoleEnum.Buyer, RoleEnum.Seller];

    #region RegLogParams 

        [ObservableProperty]
        private string? _password;

        [ObservableProperty]
        private string? _name;

        [ObservableProperty]
        private string? _family;

        [ObservableProperty]
        private string? _father;

        [ObservableProperty]
        private string? _email;

        [ObservableProperty]
        private RoleEnum _selectedRole;

        [ObservableProperty]
        private string? _phone;

        [ObservableProperty]
        private string? _passwordConfirm;
    #endregion

    #region System SMS
        [ObservableProperty]
        private string? _error;
    #endregion

    public MainViewModel()
    {
        CurrentView = new PrimaryViewModel(this);
        _userApi = new UserApi();
    }

    [RelayCommand]
    public async Task OpenCatalogView()
    {
        SearchActive = true;
        CurrentView = new PrimaryViewModel(this);
    }

    [RelayCommand]
    public async Task OpenProfileViewAsync()
    {
        if (LoginedUser.Instance.CurrentUser == null)
        {
            await ChangeVisibilityViewLoginAsync();
            if (LoginedUser.Instance.CurrentUser != null)
            {
                SearchActive = false;
                CurrentView = new ProfileViewModel(this);
            }
        }
        else if (LoginedUser.Instance.CurrentUser != null)
        {
            SearchActive = false;
            CurrentView = new ProfileViewModel(this);
        }
    }
    [RelayCommand]
    public async Task OpenCartAsync()
    {
        if (LoginedUser.Instance.CurrentUser == null)
        {
            await ChangeVisibilityViewLoginAsync();
            if (LoginedUser.Instance.CurrentUser != null)
            {
                SearchActive = false;
                CurrentView = new CartViewModel(this);
            }
        }
        else if (LoginedUser.Instance.CurrentUser != null)
        {
            SearchActive = false;
            CurrentView = new CartViewModel(this);
        }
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

    public async Task CloseAuthViews()
    {
        LoginView = false;
        RegisterView = false;
    }

    public async Task ChangeVisibilityViewLoginAsync()
    {
        LoginView = true;
    }

    public async Task OpenProductForm(ProductUI product)
    {
        SearchActive = false;
        CurrentView = new ProductFormViewModel(this, product);
    }

    [RelayCommand]
    public async Task CloseLoginRegisterView()
    {
        await CloseAuthViews();
    }


    [RelayCommand]
    public async Task SignUpAsync() //Метод регистрации
    {   
        Error = "";
        if(string.IsNullOrWhiteSpace(Family) || string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(Father) || string.IsNullOrWhiteSpace(Phone) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            Error = "Заполните обязательные поля";
            return;
        }
        if(Password != PasswordConfirm)
        {
            Error = "Пароли не совпадают";
            return;
        }
        var result = await _userApi.RegisterAsync(Family, Name, Father, SelectedRole, Phone, Email, Password);
        if (result.IsSuccess)
        {
           var newUser = await _userApi.LoginInAsync(Email, Password);
           if(newUser  != null)
            {
                LoginedUser.Instance.Login(newUser.Data);
                await CloseAuthViews();
            }
        }
    }

    [RelayCommand]
    public async Task SignInAsync()//Метод авторизации
    {
        if(string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            Error = "Неверный логин или пароль";
            return; 
        }
        var newUser = await _userApi.LoginInAsync(Email, Password);
        if(newUser.Data != null)
        {
            LoginedUser.Instance.Login(newUser.Data);
            await CloseAuthViews();
        }
        else
        {
            Error = "Неверный логин или пароль";
            return; 
        }
    }

    [RelayCommand]
    public async Task OpenOrderView()
    {
         if (LoginedUser.Instance.CurrentUser == null)
        {
            await ChangeVisibilityViewLoginAsync();
            if (LoginedUser.Instance.CurrentUser != null)
            {
                SearchActive = false;
                CurrentView = new OrdersViewModel(this);
            }
        }
        else if (LoginedUser.Instance.CurrentUser != null)
        {
            SearchActive = false;
            CurrentView = new OrdersViewModel(this);
        }
    }
    
}
