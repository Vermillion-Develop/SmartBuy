using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MsBox.Avalonia;
using SmartBuy.Services.Api;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;

namespace SmartBuy.ViewModels;

public partial class PrimaryViewModel : ViewModelBase
{
    private MainViewModel _mainView;
    private IProductApi _productApi;
    public ObservableCollection<Category> GettedCategories {get;} = new ObservableCollection<Category>();
    public ObservableCollection<SecondCategoryDTO> GettedSecondCategories {get;} = new ObservableCollection<SecondCategoryDTO>();
    public ObservableCollection<SecondCategoryDTO> FilteredSecondCategories { get; } = new();
    private CancellationTokenSource? _closeTimer;

    [ObservableProperty]
    private Category? _hoveredCategory;

    [ObservableProperty]
    private bool _isPopupOpen;

    public PrimaryViewModel(MainViewModel mainView)
    {
        _mainView = mainView;
        _productApi = new ProductApi();
        _ = GetCategoriesAsync();
    }

    [RelayCommand]
    private void OpenPopup(Category category)
    {
        _closeTimer?.Cancel();
        HoveredCategory = category;

        FilteredSecondCategories.Clear();
        foreach (var item in GettedSecondCategories.Where(x => x.IdCategory == category.Id))
            FilteredSecondCategories.Add(item);

        IsPopupOpen = FilteredSecondCategories.Count > 0;
    }

    [RelayCommand]
    private async Task StartCloseTimer()
    {
        _closeTimer?.Cancel();
        _closeTimer = new CancellationTokenSource();
        try
        {
            await Task.Delay(150, _closeTimer.Token);
            IsPopupOpen = false;
        }
        catch { }
    }

    [RelayCommand]
    private void CancelCloseTimer() => _closeTimer?.Cancel();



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
        await GetSecondCategories();
    }

    public async Task GetSecondCategories()
    {
        var result = await _productApi.GetSecondCategoriesAsync();
        if(result == null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", "Массив категорий был пуст", 
            MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
            return;
        }
        GettedSecondCategories.Clear();
        foreach(var cat in result)
        {
            GettedSecondCategories.Add(cat);
        }

    }

    
}
