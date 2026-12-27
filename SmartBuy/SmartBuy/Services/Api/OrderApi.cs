using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using MsBox.Avalonia;
using SmartBuy.Services.Interfaces;
using SmartBuyShared.Enumerations;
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
    public async Task<ApiResult<bool>> DeleteProductFromCartAsync(int idCart, int idProd)
    {
        try
        {
            RequestChangeQuantity request = new(){IdCart = idCart, IdProduct = idProd};
            var response = await _httpClient.PostAsJsonAsync("api/Order/deleteProdFromCart", request);
            if (response.IsSuccessStatusCode)
            {
                return new ApiResult<bool>(){IsSuccess = true};
            }
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage = "Ошибка при удалении из корзины"};
        }
        catch (Exception ex)
        {
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage  =  ex.Message};
        }
    }

    public async Task<ApiResult<bool>> MakeOrderAsync(TypeDeliveryEnum selectedDelivery, int buyer, int? seller, 
    TypePaymentEnum selectedPayment, int quantityProd, decimal totalCost, string home, int idStreet, List<int> prods)
    {
        try
        {
            RequestMakeOrderDTO request = new(){Delivery = selectedDelivery, IdBuyer = buyer, IdSeller = seller, 
            Payment = selectedPayment, ProductQuantity = quantityProd, TotalCost = totalCost, Home = home, IdStreet = idStreet, Products = prods};
            var response = await _httpClient.PostAsJsonAsync("api/Order/makeOrder", request);
            if (response.IsSuccessStatusCode)
            {
                return new ApiResult<bool>(){IsSuccess = true};
            }
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage = "Ошибка при создании заказа"};
        }
        catch (Exception ex)
        {
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage  =  ex.Message};
        }
    }

    public async Task<ApiResult<List<OrderDTO>>> GetOrdersAsync(int userId)
    {
        try
        {
            var options = new JsonSerializerOptions
            {
                PropertyNameCaseInsensitive = true,
                Converters = { new JsonStringEnumConverter() }
            };

            var response = await _httpClient.GetFromJsonAsync<ApiResult<List<OrderDTO>>>($"api/Order/getOrders?userId={userId}", options);
            return response?? ApiResult<List<OrderDTO>>.Fail("Ответ от сервера был пуст");
        }
        catch (Exception ex)
        {
            return ApiResult<List<OrderDTO>>.Fail(ex.Message);
        }
    }

    public async Task<ApiResult<bool>> ChangeStatusOrder(int orderId, OrderStatusEnum selectedOrderStatus)
    {
       try
        {
            RequestChangeStatusOrder request = new(){OrderId = orderId, NewStatus = selectedOrderStatus};
            var response = await _httpClient.PostAsJsonAsync("api/Order/changeStatusOrder", request);
            if (response.IsSuccessStatusCode)
            {
                return new ApiResult<bool>(){IsSuccess = true};
            }
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage = "Ошибка при создании заказа"};
        }
        catch (Exception ex)
        {
            return new ApiResult<bool>(){IsSuccess = false, ErrorMessage  =  ex.Message};
        }
    }

}
