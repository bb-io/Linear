using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class LabelDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = new Dictionary<string, object> { ["isGroup"] = new { eq = false } };

        if (!string.IsNullOrWhiteSpace(context.SearchString))
            filter["name"] = new { containsIgnoreCase = context.SearchString };

        var labels = await Client.Paginate<LabelDto>(GraphQlOperations.SearchLabels,
            new Dictionary<string, object?> { ["filter"] = filter }, LinearClient.MaxPageSize);

        return labels
            .Select(x => new DataSourceItem(x.Id, CreateDisplayName(x)))
            .OrderBy(x => x.DisplayName);
    }

    private static string CreateDisplayName(LabelDto label)
    {
        var name = label.Parent is null ? label.Name : $"{label.Parent.Name}/{label.Name}";

        return label.Team is null ? name : $"{name} ({label.Team.Name})";
    }
}
