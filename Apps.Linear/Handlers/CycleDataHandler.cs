using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class CycleDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var cycles = await Client.Paginate<CycleDto>(GraphQlOperations.SearchCycles,
            new Dictionary<string, object?>(), LinearClient.MaxPageSize);

        return cycles
            .OrderByDescending(x => x.StartsAt)
            .Select(x => new DataSourceItem(x.Id, x.Team is null ? x.DisplayName : $"{x.DisplayName} ({x.Team.Name})"))
            .Where(x => string.IsNullOrWhiteSpace(context.SearchString)
                        || x.DisplayName.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase));
    }
}
