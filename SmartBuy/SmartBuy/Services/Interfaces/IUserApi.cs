using System;
using System.Threading.Tasks;
using SmartBuyShared.Enumerations;
using SmartBuyShared.Models;
using SmartBuyShared.RequestsDTO;

namespace SmartBuy.Services.Interfaces;

public interface IUserApi
{
    Task<ApiResult<UserDTO>?> LoginInAsync(string login, string password);
    Task<ApiResult<bool>> RegisterAsync(string family, string name, string father, 
    RoleEnum selectedRole, string phone, string email, string password);
}
