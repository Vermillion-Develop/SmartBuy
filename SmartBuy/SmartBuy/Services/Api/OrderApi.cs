using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading.Tasks;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Models;
using SmartBuyShared.RequestsDTO;

namespace SmartBuy.Services.Api;

public class OrderApi : IOrderApi
{
    private readonly HttpClient _httpClient;

    public OrderApi()
    {
        _httpClient = new HttpClient { BaseAddress = new Uri("http://100.65.4.111:5000") };
    }

    public async Task<ApiResult<List<AdressDTO>>> GetAdressesAsync()
    {
        try
        {
            var response = await  _httpClient.GetFromJsonAsync<ApiResult<List<AdressDTO>>>("api/Order/getAdresses");
            return response ?? ApiResult<List<AdressDTO>>.Fail("Пустой ответ от сервера");
        }
        catch (Exception ex)
        {
            return ApiResult<List<AdressDTO>>.Fail(ex.Message);
        }
    }

    public async Task<ApiResult<bool>> AddProductToCartAsync(int idProd, int idUser, int quantity, decimal totalCost)
    {
        try
        {
            RequestAddProductToCartDTO request = new (){IdProduct = idProd, IdUser = idUser, Quantity = quantity, TotalCost = totalCost};
            var response = await _httpClient.PostAsJsonAsync("api/Order/addProdToCart", request);
            if (response.IsSuccessStatusCode)
            {
                return new ApiResult<bool>(){IsSuccess = true};
            }

            return new ApiResult<bool>(){IsSuccess = false,  ErrorMessage="Ошибка при добавлении"};
        }
        catch (Exception ex)
        {
            return new ApiResult<bool>(){IsSuccess = false,  ErrorMessage=ex.Message};
        }
    }

    public async Task<ApiResult<bool>> IncrementProductAsync(int idCart, int idProd)
    {
        try
        {
            RequestChangeQuantity request = new(){IdCart = idCart, IdProduct = idProd};
            var response = await _httpClient.PostAsJsonAsync("api/Order/incrementProd", request);
            if (response.IsSuccessStatusCode)
            {
                return new ApiResult<bool>(){IsSuccess = true};
            }
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage = "Ошибка при изменении количества"};
        }
        catch (Exception ex)
        {
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage  =  ex.Message};
        }
    }

    public async Task<ApiResult<bool>> DicrementProductAsync(int idCart, int idProd)
    {
        try
        {
            RequestChangeQuantity request = new(){IdCart = idCart, IdProduct = idProd};
            var response = await _httpClient.PostAsJsonAsync("api/Order/dicrementProd", request);
            if (response.IsSuccessStatusCode)
            {
                return new ApiResult<bool>(){IsSuccess = true};
            }
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage = "Ошибка при изменении количества"};
        }
        catch (Exception ex)
        {
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage  =  ex.Message};
        }
    }

}
