using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum CommentStatusEnum
{
    [PgName("Добавлен")]
    Added,
    [PgName("Удален")]
    Deleted,
    [PgName("Скрыт")]
    Hidden
}
