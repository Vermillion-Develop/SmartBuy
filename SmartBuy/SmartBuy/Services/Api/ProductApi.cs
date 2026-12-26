using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using MsBox.Avalonia;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;
using SmartBuyShared.RequestsDTO;

namespace SmartBuy.Services.Api;

public class ProductApi : IProductApi
{
    private readonly HttpClient _httpClient;

    public ProductApi()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("http://100.65.4.111:5000") };
    }

    public async Task<List<Category>?> GetCategoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetAsync("api/Product/getCategories");
            
            if (!response.IsSuccessStatusCode)
            {
                var serverError = await response.Content.ReadAsStringAsync();
                await MessageBoxManager.GetMessageBoxStandard(
                    "Ошибка сервера", 
                    $"Код {(int)response.StatusCode}: {serverError}",
                    MsBox.Avalonia.Enums.ButtonEnum.Ok, 
                    MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
                return null;
            }

            return await response.Content.ReadFromJsonAsync<List<Category>>();
        }
        catch (Exception ex)
        {
            await MessageBoxManager.GetMessageBoxStandard(
                "Ошибка", 
                ex.Message,
                MsBox.Avalonia.Enums.ButtonEnum.Ok, 
                MsBox.Avalonia.Enums.Icon.Error).ShowAsync();
            return null;
        }
    }

    public async Task<List<SecondCategoryDTO>?> GetSecondCategoriesAsync()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<SecondCategoryDTO>>("api/Product/getSecondCategories");
            if(response == null)
            {
                return null;
            }
            return response;
        }
        catch (Exception ex)
        {
            return null;
        }
    }

    public async Task<List<ProductDTO>?> GetAllProducts()
    {
        try
        {
            var response = await _httpClient.GetFromJsonAsync<List<ProductDTO>>("api/Product/getProducts");
            if(response == null)
            {
                return null;
            }
            return response;
        }
        catch (Exception )
        {
            return null;
        }
    }

    public async Task<ApiResult<List<ProductInCartDTO>>> GetUserCartAsync(int userId)
    {
        try
        {
           var response = await _httpClient.GetFromJsonAsync<ApiResult<List<ProductInCartDTO>>>($"api/Product/getCart?userId={userId}");
           return response ?? ApiResult<List<ProductInCartDTO>>.Fail("Пустой ответ от сервера");
        }
        catch (Exception ex)
        {
            return ApiResult<List<ProductInCartDTO>>.Fail(ex.Message);
        }
    }
    public async Task<ApiResult<List<ProductInCartDTO>>> GetCartOrderAsync(int userId)
    {
        try
        {
           var response = await _httpClient.GetFromJsonAsync<ApiResult<List<ProductInCartDTO>>>($"api/Product/getCartOrder?userId={userId}");
           return response ?? ApiResult<List<ProductInCartDTO>>.Fail("Пустой ответ от сервера");
        }
        catch (Exception ex)
        {
            return ApiResult<List<ProductInCartDTO>>.Fail(ex.Message);
        }
    }
}
