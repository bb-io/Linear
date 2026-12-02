using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class ProjectStatusDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string ProjectStatusesQuery = """
        query {
            result: projectStatuses(first: 100) { nodes { id name type } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var statuses = await Client.ExecuteGraphQl<ConnectionDto<ProjectStatusDto>>(ProjectStatusesQuery);

        return statuses.Nodes
            .Where(x => string.IsNullOrWhiteSpace(context.SearchString)
                        || x.Name.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase))
            .Select(x => new DataSourceItem(x.Id, x.Name));
    }
}
