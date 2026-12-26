using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;
using SmartBuyShared.RequestsDTO;

namespace SmartBuy.Services.Interfaces;

public interface IProductApi
{
    Task<List<Category>?> GetCategoriesAsync();
    Task<List<SecondCategoryDTO>?> GetSecondCategoriesAsync();
    Task<List<ProductDTO>?> GetAllProducts();
    Task<ApiResult<List<ProductInCartDTO>>> GetUserCartAsync(int userId);
    Task<ApiResult<List<ProductInCartDTO>>> GetCartOrderAsync(int userId);
    
}
