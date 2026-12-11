using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum AccountStatusEnum
{
    [PgName("Активный")]
    AccountActive,
    [PgName("Заблокирован")]
    AccountBlocked,
    [PgName("Удален")]
    AccountDeleted
    
}
