using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum RoleEnum
{
    [PgName("Покупатель")]
    Buyer,
    [PgName("Продавец")]
    Seller,
    [PgName("Тех-поддержка")]
    Supporter,
    [PgName("Администратор")]
    Administrator
}
