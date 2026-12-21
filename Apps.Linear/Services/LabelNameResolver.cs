using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Apps.Linear.Services;

public class LabelNameResolver(LinearClient client)
{
    public async Task<List<string>> ResolveLabelIds(IEnumerable<string>? labelIds, IEnumerable<string>? labelNames,
        string? teamId = null)
    {
        var ids = Normalize(labelIds);
        var names = Normalize(labelNames);

        if (names.Count == 0)
            return ids;

        var candidates = await FindLabelsByNames(names);
        var namedIds = MatchLabels(names, candidates, teamId).Select(x => x.Id);

        return ids.Concat(namedIds).Distinct().ToList();
    }

    public async Task<LabelDto?> FindLabel(string labelName, string? teamId = null)
    {
        var name = labelName.Trim();
        var candidates = await FindLabelsByNames([name]);

        return FilterCandidates(name, candidates, teamId) switch
        {
            [] => null,
            [var label] => label,
            _ => throw CreateAmbiguousException(name)
        };
    }

    public static List<LabelDto> MatchLabels(IReadOnlyList<string> names, IReadOnlyList<LabelDto> candidates,
        string? teamId)
    {
        var labels = new List<LabelDto>();

        foreach (var name in names)
        {
            var matches = FilterCandidates(name, candidates, teamId);

            if (matches.Count == 0)
                throw new PluginMisconfigurationException(
                    $"The label '{name}' was not found. Please check 'Label names'.");

            if (matches.Count > 1)
                throw CreateAmbiguousException(name);

            labels.Add(matches[0]);
        }

        return labels;
    }

    public static List<string> Normalize(IEnumerable<string>? values) =>
        values?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList() ?? [];

    public static object CreateNamesFilter(IEnumerable<string> names) => new Dictionary<string, object>
    {
        ["isGroup"] = new { eq = false },
        ["or"] = names.Select(x => new { name = new { eqIgnoreCase = x } }).ToList()
    };

    private static List<LabelDto> FilterCandidates(string name, IEnumerable<LabelDto> candidates, string? teamId) =>
        candidates
            .Where(x => string.Equals(x.Name.Trim(), name, StringComparison.OrdinalIgnoreCase))
            .Where(x => string.IsNullOrWhiteSpace(teamId) || x.Team is null || x.Team.Id == teamId.Trim())
            .ToList();

    private static PluginMisconfigurationException CreateAmbiguousException(string name) =>
        new($"Several labels are named '{name}'. Please select the label in 'Label IDs' instead.");

    private Task<List<LabelDto>> FindLabelsByNames(List<string> names) =>
        client.Paginate<LabelDto>(GraphQlOperations.SearchLabels,
            new Dictionary<string, object?> { ["filter"] = CreateNamesFilter(names) }, LinearClient.MaxPageSize);
}
