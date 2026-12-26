using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartBuyShared.Models;
using SmartBuyShared.RequestsDTO;

namespace SmartBuy.Services.Interfaces;

public interface IOrderApi
{
    Task<ApiResult<List<AdressDTO>>> GetAdressesAsync();
    Task<ApiResult<bool>> AddProductToCartAsync(int idProd, int idUser, int quantity, decimal totalCost);
    Task<ApiResult<bool>> DicrementProductAsync(int idCart, int idProd);
    Task<ApiResult<bool>> IncrementProductAsync(int idCart, int idProd);
}
