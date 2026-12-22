using System;
using System.Threading.Tasks;
using SmartBuyShared.Models;

namespace SmartBuy.Services.StaticClasses;

public static class LoginedUser
{
    public static UserDTO? CurrentUser { get; set; }

    public static bool IsLogined => CurrentUser != null;

    public static bool IsBuyer => CurrentUser?.Role == SmartBuyShared.Enumerations.RoleEnum.Buyer;
    public static bool IsSeller => CurrentUser?.Role == SmartBuyShared.Enumerations.RoleEnum.Seller;
    public static bool IsSupport => CurrentUser?.Role == SmartBuyShared.Enumerations.RoleEnum.Supporter;
    public static bool IsAdmin => CurrentUser?.Role == SmartBuyShared.Enumerations.RoleEnum.Administrator;

    public static async Task Login(UserDTO? user) => CurrentUser = user;
    public static async Task LogOut() => CurrentUser = null;
}
