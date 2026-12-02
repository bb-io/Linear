using System.Globalization;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Linear.Utils;

public static class InputValidator
{
    private const int LowestPriority = 4;

    public static void ValidateRequired(string? value, string inputName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new PluginMisconfigurationException($"Please fill in '{inputName}'.");
    }

    public static void ValidateDateRange(DateTime? from, DateTime? to, string fromInputName, string toInputName)
    {
        if (from.HasValue && to.HasValue && from.Value > to.Value)
            throw new PluginMisconfigurationException(
                $"'{fromInputName}' must be earlier than '{toInputName}'. Please check the dates.");
    }

    public static void ValidatePositive(int? value, string inputName)
    {
        if (value is <= 0)
            throw new PluginMisconfigurationException($"'{inputName}' must be greater than zero.");
    }

    public static int? ParsePriority(string? priority)
    {
        if (string.IsNullOrWhiteSpace(priority))
            return null;

        if (int.TryParse(priority, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value)
            && value is >= 0 and <= LowestPriority)
            return value;

        throw new PluginMisconfigurationException(
            "'Priority' must be one of: 0 (No priority), 1 (Urgent), 2 (High), 3 (Medium), 4 (Low).");
    }
}
