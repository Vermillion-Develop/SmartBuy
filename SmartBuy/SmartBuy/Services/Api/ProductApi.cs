using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;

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
            var response = await _httpClient.GetFromJsonAsync<List<Category>>("api/Product/getCategories");
            if(response == null)
            {
                return null;
            }
            return response;
        }
        catch(Exception ex)
        {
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
}
