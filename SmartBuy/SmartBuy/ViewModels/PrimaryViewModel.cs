using System.Collections.ObjectModel;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using MsBox.Avalonia;
using SmartBuy.Services.Api;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Models;

namespace SmartBuy.ViewModels;

public partial class PrimaryViewModel : ViewModelBase
{
    private MainViewModel _mainView;
    private IProductApi _productApi;
    public ObservableCollection<Category> GettedCategories {get;} = new ObservableCollection<Category>();

    public PrimaryViewModel(MainViewModel mainView)
    {
        _mainView = mainView;
        _productApi = new ProductApi();
        _ = GetCategoriesAsync();
    }

    public async Task GetCategoriesAsync()
    {
        var result = await _productApi.GetCategoriesAsync();
        if(result == null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", "Массив категорий был пуст", 
            MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
            return;
        }
        GettedCategories.Clear();
        foreach(var cat in result)
        {
            GettedCategories.Add(cat);
        }
    }
}
