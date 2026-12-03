using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class LabelGroupDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = new Dictionary<string, object> { ["isGroup"] = new { eq = true } };

        if (!string.IsNullOrWhiteSpace(context.SearchString))
            filter["name"] = new { containsIgnoreCase = context.SearchString };

        var groups = await Client.Paginate<LabelDto>(GraphQlOperations.SearchLabels,
            new Dictionary<string, object?> { ["filter"] = filter }, LinearClient.MaxPageSize);

        return groups
            .OrderBy(x => x.Name)
            .Select(x => new DataSourceItem(x.Id, x.Team is null ? x.Name : $"{x.Name} ({x.Team.Name})"));
    }
}
