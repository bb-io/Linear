using System.Globalization;

namespace Apps.Linear.Extensions;

public static class DateTimeExtensions
{
    public static string ToLinearDateTime(this DateTime value)
    {
        var dateTime = value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value;

        return dateTime.ToUniversalTime().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
    }

    public static string ToLinearDate(this DateTime value)
    {
        return value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
