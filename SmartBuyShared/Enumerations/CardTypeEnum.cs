using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum CardTypeEnum
{
    [PgName("Дебетовая")]
    Debet,
    [PgName("Кредитная")]
    Credit
}
