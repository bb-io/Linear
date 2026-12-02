using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class ProjectLabelDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string ProjectLabelsQuery = """
        query($filter: ProjectLabelFilter) {
            result: projectLabels(first: 100, filter: $filter) { nodes { id name } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = string.IsNullOrWhiteSpace(context.SearchString)
            ? null
            : new { name = new { containsIgnoreCase = context.SearchString } };

        var labels = await Client.ExecuteGraphQl<ConnectionDto<ProjectLabelDto>>(ProjectLabelsQuery, new { filter });

        return labels.Nodes
            .OrderBy(x => x.Name)
            .Select(x => new DataSourceItem(x.Id, x.Name));
    }
}
