using System;

namespace SmartBuy.ViewModels;

public partial class CartViewModel : ViewModelBase
{
    private MainViewModel _mainView;

    public CartViewModel(MainViewModel main)
    {
        _mainView = main;
    }
}
