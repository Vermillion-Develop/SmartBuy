using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum CardStatusEnum
{
    [PgName("Активная")]
    ActiveStatus,
    [PgName("Заморожена")]
    ColdStatus,
    [PgName("Просрочена")]
    ExpiredStatus,
    [PgName("Отключена")]
    OffStatus,
}
