using System;
using CommunityToolkit.Mvvm.ComponentModel;
using SmartBuyShared.ModelsDTO;

namespace SmartBuy.ViewModels;

public partial class ProductFormViewModel : ViewModelBase
{
    [ObservableProperty]
    private ProductUI _selectedProduct;

    [ObservableProperty]
    private string? _name;
    private MainViewModel _mainView;
    public ProductFormViewModel(MainViewModel currentPage, ProductUI prod)
    {
        _mainView = currentPage;
        SelectedProduct = prod;
    }
    
}
