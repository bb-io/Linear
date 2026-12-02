using System.Globalization;

namespace Apps.Linear.Extensions;

public static class DateTimeExtensions
{
    public static DateTime ToUtc(this DateTime value)
    {
        return value.Kind == DateTimeKind.Unspecified
            ? DateTime.SpecifyKind(value, DateTimeKind.Utc)
            : value.ToUniversalTime();
    }

    public static string ToLinearDateTime(this DateTime value)
    {
        return value.ToUtc().ToString("yyyy-MM-ddTHH:mm:ss.fffZ", CultureInfo.InvariantCulture);
    }

    public static string ToLinearDate(this DateTime value)
    {
        return value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }
}
