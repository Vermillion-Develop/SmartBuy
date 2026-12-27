using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartBuyShared.Enumerations;
using SmartBuyShared.Models;
using SmartBuyShared.RequestsDTO;

namespace SmartBuy.Services.Interfaces;

public interface IOrderApi
{
    Task<ApiResult<List<AdressDTO>>> GetAdressesAsync();
    Task<ApiResult<bool>> AddProductToCartAsync(int idProd, int idUser, int quantity, decimal totalCost);
    Task<ApiResult<bool>> DicrementProductAsync(int idCart, int idProd);
    Task<ApiResult<bool>> IncrementProductAsync(int idCart, int idProd);
    Task<ApiResult<bool>> DeleteProductFromCartAsync(int idCart, int idProd);
    Task<ApiResult<bool>> MakeOrderAsync(TypeDeliveryEnum selectedDelivery, int buyer, int? seller, 
    TypePaymentEnum selectedPayment, int quantityProd, decimal totalCost, string home, int idStreet, List<int> prods);
    Task<ApiResult<List<OrderDTO>>> GetOrdersAsync(int userId);
    Task<ApiResult<bool>> ChangeStatusOrder(int orderId, OrderStatusEnum selectedOrderStatus);
}
