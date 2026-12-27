using System;
using System.Collections;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Avalonia.Controls;
using Avalonia.Media.Imaging;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MsBox.Avalonia;
using SmartBuy.Services.Api;
using SmartBuy.Services.HelpMethods;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;

namespace SmartBuy.ViewModels;

public partial class PrimaryViewModel : ViewModelBase
{
    private MainViewModel _mainView;

    //Интерфейс с методами  контролера Product
    private IProductApi _productApi;
    
    //Полученные категории
    public ObservableCollection<Category> GettedCategories {get;} = new ();

    //Массив подкатегорий
    public ObservableCollection<SecondCategoryDTO> GettedSecondCategories {get;} = new ();

    //Отсортированные подкатегории массив
    public ObservableCollection<SecondCategoryDTO> FilteredSecondCategories { get; } = new ();

    //Отсортированный массив
    public ObservableCollection<ProductUI> FilteredProducts { get; set; } = new ();

    //Стоковый массив продуктов
    public ObservableCollection<ProductDTO>  GettedProducts {get; } = new ();

    //Таймер
    private CancellationTokenSource? _closeTimer;

    [ObservableProperty]
    private string? _searchText;


    //Булево загрузки(анимация)
    [ObservableProperty]
    private bool? _isLoaded = false;

    //Наведенная категория

    [ObservableProperty]
    private Category? _hoveredCategory;

    //Открытое меню попуп

    [ObservableProperty]
    private bool _isPopupOpen;
    public PrimaryViewModel(MainViewModel mainView)
    {
        _mainView = mainView;
        _productApi = new ProductApi();
        _ = GetCategoriesAsync();
    }

//Открытие попупа с кнопками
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

//Старт таймера попупа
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
//Отмена таймера если навелся обратно
    [RelayCommand]
    private void CancelCloseTimer() => _closeTimer?.Cancel();

//Получение категорий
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

//Получение покдкатегорий
    public async Task GetSecondCategories()
    {
        var result = await _productApi.GetSecondCategoriesAsync();
        if(result == null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", "Массив подкатегорий был пуст", 
            MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
            return;
        }
        GettedSecondCategories.Clear();
        foreach(var cat in result)
        {
            GettedSecondCategories.Add(cat);
        }
        await GetProductsAsync();
    }

//Получение продукции
    public async Task GetProductsAsync()
    {
        var result = await _productApi.GetAllProducts();
        if(result == null)
        {
            await MessageBoxManager.GetMessageBoxStandard("Ошибка", "Массив продуктов был пуст", 
            MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
            return;
        }
        GettedProducts.Clear();
        FilteredProducts.Clear();
        await IsLoadingAsync();
        foreach(var prod in result)
        {
            GettedProducts.Add(prod);
            await AddingUIProduct(prod);
        }
    }

//Фильтр по категориям
    [RelayCommand]
    public async Task GetFiltredCategoryProductsAsync(Category SelectedCategory)
    {
        if(SelectedCategory == null)
        {
            return;
        }
        FilteredProducts.Clear();
        await IsLoadingAsync();
        foreach(var item in GettedProducts.Where(x => x.CategoryId == SelectedCategory.Id))
        {
            await AddingUIProduct(item);
        }
    }

//Фильтр по подкатегориям
    [RelayCommand]
    public async Task GetFiltredSecondCategoryProductsAsync(SecondCategoryDTO SelectedSecondCategory)
    {
        if(SelectedSecondCategory == null)
        {
            return;
        }
        FilteredProducts.Clear();
        await IsLoadingAsync();
        foreach(var item in GettedProducts.Where(x => x.SecondCategory == SelectedSecondCategory.Id))
        {
            await AddingUIProduct(item);
        }
    }

//Имитация задержки бд
    private async Task IsLoadingAsync()
    {
        IsLoaded = true;
        await Task.Delay(2000);
        IsLoaded = false;
    }

//Метод для UI продукции с массив картинок битмапа и стоковых байтовых
    private async Task AddingUIProduct(ProductDTO prod)
    {
        List<Bitmap> MakedImageGreatAgain = new();//Массив всех картинок
        Bitmap PrimaryImg = null;//Основная для каталога
        foreach(var img in prod.ImagesProd)
        {
            if (img.IsPrimary)//Тут в целом проверка на основную и прочие котоорые будет в слайдер
            {
                PrimaryImg = DecodeImage.BytesToBitmap(img.CodedImage);
            }
            {
                MakedImageGreatAgain.Add(DecodeImage.BytesToBitmap(img.CodedImage));
            }
        }
        FilteredProducts.Add(new ProductUI()//Создание экземпляра UI продукта
        {
            Id = prod.Id,
            Name = prod.Name,
            Cost = prod.Cost,
            Seller = prod.Seller,
            IsAdult = prod.IsAdult,
            IsAvailable = prod.IsAdult,
            SellerName = prod.SellerName,
            CategoryId = prod.CategoryId,
            ImagesProd = prod.ImagesProd,
            Description = prod.Description,
            CategoryName = prod.CategoryName,
            SecondCategory = prod.SecondCategory,
            SecondCategoryName = prod.SecondCategoryName,
            ReadyImages = MakedImageGreatAgain,
            PrimaryImage = PrimaryImg
        });
    }

    [RelayCommand]
    public async Task OpenFormProductAsync(ProductUI selectedProduct)
    {
        await _mainView.OpenProductForm(selectedProduct);
    }

    async partial void OnSearchTextChanging(string? value)
    {
        FilteredProducts.Clear();

        var filtered = string.IsNullOrWhiteSpace(value) ? GettedProducts: GettedProducts.Where(x => x.Name != null && x.Name.StartsWith(value.Trim(), StringComparison.OrdinalIgnoreCase));

        foreach (var item in filtered)
        {
            await AddingUIProduct(item);
        }
    }

}
