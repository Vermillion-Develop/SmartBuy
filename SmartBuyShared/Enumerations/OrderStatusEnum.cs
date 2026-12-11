using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum OrderStatusEnum
{
    [PgName("В пути")]
    InWay,
    [PgName("Получен")]
    Accepted,
    [PgName("Отменен")]
    Denied,
    [PgName("На сборке")]
    Mading,
    [PgName("Прошел сортировку")]
    Sorted,
    [PgName("Прибыл")]
    Delivered,
    [PgName("Готов к получению")]
    Ready,
    [PgName("Возвращен")]
    Returned
}
