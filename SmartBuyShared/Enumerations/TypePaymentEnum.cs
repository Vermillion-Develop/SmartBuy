using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum TypePaymentEnum
{
    [PgName("Оплата при получении")]
    PaymentLater,
    [PgName("Оплата сразу")]
    PaymentRight
}
