using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum PaymentSystemEnum
{
    [PgName("МИР")]
    MIR,
    [PgName("Visa")]
    Visa,
    [PgName("Mastercard")]
    Mastercard
}
