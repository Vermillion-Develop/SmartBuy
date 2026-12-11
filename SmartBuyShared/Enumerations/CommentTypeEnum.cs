namespace SmartBuyShared.Enumerations;
using NpgsqlTypes;

public enum CommentTypeEnum
{
    [PgName("Ответ на отзыв")]
    ReplyToReview,
    [PgName("Отзыв")]
    Review
}
