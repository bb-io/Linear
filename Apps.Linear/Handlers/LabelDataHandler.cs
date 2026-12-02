using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class LabelDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string LabelsQuery = """
        query($filter: IssueLabelFilter) {
            result: issueLabels(first: 100, filter: $filter) { nodes { id name team { id key name } } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = string.IsNullOrWhiteSpace(context.SearchString)
            ? null
            : new { name = new { containsIgnoreCase = context.SearchString } };

        var labels = await Client.ExecuteGraphQl<ConnectionDto<LabelDto>>(LabelsQuery, new { filter });

        return labels.Nodes
            .OrderBy(x => x.Name)
            .Select(x => new DataSourceItem(x.Id, x.Team is null ? x.Name : $"{x.Name} ({x.Team.Name})"));
    }
}
