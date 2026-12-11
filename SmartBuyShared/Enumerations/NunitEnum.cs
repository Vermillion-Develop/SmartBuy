using NpgsqlTypes;

namespace SmartBuyShared.Enumerations;

public enum NunitEnum
{
    [PgName("дюймы")]
    Inch,
    [PgName("см")]
    Cm,
    [PgName("кг")]
    Kg,
    [PgName("гр")]
    Gr
}
