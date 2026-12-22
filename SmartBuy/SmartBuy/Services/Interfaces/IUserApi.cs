using System;
using System.Threading.Tasks;
using SmartBuyShared.Models;
using SmartBuyShared.RequestsDTO;

namespace SmartBuy.Services.Interfaces;

public interface IUserApi
{
    Task<ApiResult<UserDTO>?> LoginInAsync(string login, string password);
}
