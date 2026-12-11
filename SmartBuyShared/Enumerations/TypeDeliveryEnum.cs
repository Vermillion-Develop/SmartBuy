using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum TypeDeliveryEnum
{
    [PgName("Доставка")]
    Deliver,
    
    [PgName("Самовывоз")]
    Yourself
}
