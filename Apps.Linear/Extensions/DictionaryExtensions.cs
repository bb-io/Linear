namespace Apps.Linear.Extensions;

public static class DictionaryExtensions
{
    public static Dictionary<string, object?> AddIfNotEmpty(this Dictionary<string, object?> dictionary,
        string key, string? value)
    {
        if (!string.IsNullOrWhiteSpace(value))
            dictionary[key] = value.Trim();

        return dictionary;
    }

    public static Dictionary<string, object?> AddIfNotEmpty(this Dictionary<string, object?> dictionary,
        string key, IEnumerable<string>? values)
    {
        var nonEmptyValues = values?
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .ToList();

        if (nonEmptyValues is { Count: > 0 })
            dictionary[key] = nonEmptyValues;

        return dictionary;
    }

    public static Dictionary<string, object?> AddIfNotNull(this Dictionary<string, object?> dictionary,
        string key, object? value)
    {
        if (value is not null)
            dictionary[key] = value;

        return dictionary;
    }

    public static Dictionary<string, object?> AddIdFilter(this Dictionary<string, object?> filter,
        string key, string? id)
    {
        if (!string.IsNullOrWhiteSpace(id))
            filter[key] = new { id = new { eq = id.Trim() } };

        return filter;
    }

    public static Dictionary<string, object?> AddDateRangeFilter(this Dictionary<string, object?> filter,
        string key, DateTime? from, DateTime? to)
    {
        if (from is null && to is null)
            return filter;

        var comparator = new Dictionary<string, object?>()
            .AddIfNotNull("gte", from?.ToLinearDateTime())
            .AddIfNotNull("lte", to?.ToLinearDateTime());

        filter[key] = comparator;

        return filter;
    }

    public static Dictionary<string, object?> AddIssueCommentsFilter(this Dictionary<string, object?> filter,
        string? issueId)
    {
        if (string.IsNullOrWhiteSpace(issueId))
            return filter;

        var issueFilter = new { id = new { eq = issueId.Trim() } };
        filter["or"] = new object[]
        {
            new { issue = issueFilter },
            new { documentContent = new { issue = issueFilter } }
        };

        return filter;
    }
}
