using System;
using System.Globalization;
using Avalonia.Data.Converters;
using System.Reflection;
using NpgsqlTypes;

namespace SmartBuy.Services.HelpMethods;

public class PgNameConverter : IValueConverter
{
    public object? Convert(object? value, Type targetType, object? parameter, CultureInfo culture)
    {
        if (value is Enum enumValue)
        {
            var field = enumValue.GetType().GetField(enumValue.ToString());
            var attr = field?.GetCustomAttribute<PgNameAttribute>();
            return attr?.PgName ?? enumValue.ToString();
        }
        return value?.ToString();
    }

    public object? ConvertBack(object? value, Type targetType, object? parameter, CultureInfo culture)
        => throw new NotSupportedException();
}
