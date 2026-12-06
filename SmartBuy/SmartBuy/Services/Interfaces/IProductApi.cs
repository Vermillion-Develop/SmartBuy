using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SmartBuyShared.Models;

namespace SmartBuy.Services.Interfaces;

public interface IProductApi
{
    Task<List<Category>?> GetCategoriesAsync();
}
