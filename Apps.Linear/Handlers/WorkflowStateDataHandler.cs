using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class WorkflowStateDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = string.IsNullOrWhiteSpace(context.SearchString)
            ? null
            : new { name = new { containsIgnoreCase = context.SearchString } };

        var states = await Client.Paginate<WorkflowStateDto>(GraphQlOperations.SearchWorkflowStates,
            new Dictionary<string, object?> { ["filter"] = filter }, LinearClient.MaxPageSize);

        return states
            .OrderBy(x => x.Team?.Name)
            .Select(x => new DataSourceItem(x.Id, x.Team is null ? x.Name : $"{x.Name} ({x.Team.Name})"));
    }
}
