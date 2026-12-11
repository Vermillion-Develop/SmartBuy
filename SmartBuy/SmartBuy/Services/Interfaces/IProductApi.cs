using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartBuyShared.Models;
using SmartBuyShared.ModelsDTO;

namespace SmartBuy.Services.Interfaces;

public interface IProductApi
{
    Task<List<Category>?> GetCategoriesAsync();
    Task<List<SecondCategoryDTO>?> GetSecondCategoriesAsync();
    Task<List<ProductDTO>?> GetAllProducts();
}
