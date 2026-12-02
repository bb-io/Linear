using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class LabelGroupDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string LabelGroupsQuery = """
        query($filter: IssueLabelFilter) {
            result: issueLabels(first: 100, filter: $filter) { nodes { id name team { id key name } } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = new Dictionary<string, object> { ["isGroup"] = new { eq = true } };

        if (!string.IsNullOrWhiteSpace(context.SearchString))
            filter["name"] = new { containsIgnoreCase = context.SearchString };

        var groups = await Client.ExecuteGraphQl<ConnectionDto<LabelDto>>(LabelGroupsQuery, new { filter });

        return groups.Nodes
            .OrderBy(x => x.Name)
            .Select(x => new DataSourceItem(x.Id, x.Team is null ? x.Name : $"{x.Name} ({x.Team.Name})"));
    }
}
