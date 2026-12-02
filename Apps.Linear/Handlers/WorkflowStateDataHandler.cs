using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class WorkflowStateDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string WorkflowStatesQuery = """
        query($filter: WorkflowStateFilter) {
            result: workflowStates(first: 100, filter: $filter) { nodes { id name team { id key name } } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = string.IsNullOrWhiteSpace(context.SearchString)
            ? null
            : new { name = new { containsIgnoreCase = context.SearchString } };

        var states = await Client.ExecuteGraphQl<ConnectionDto<WorkflowStateDto>>(WorkflowStatesQuery, new { filter });

        return states.Nodes
            .OrderBy(x => x.Team?.Name)
            .Select(x => new DataSourceItem(x.Id, x.Team is null ? x.Name : $"{x.Name} ({x.Team.Name})"));
    }
}
