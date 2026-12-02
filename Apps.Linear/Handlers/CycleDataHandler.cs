using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class CycleDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string CyclesQuery = """
        query {
            result: cycles(first: 100, orderBy: updatedAt) { nodes { id number name startsAt team { id key name } } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var cycles = await Client.ExecuteGraphQl<ConnectionDto<CycleDto>>(CyclesQuery);

        return cycles.Nodes
            .OrderByDescending(x => x.StartsAt)
            .Select(x => new DataSourceItem(x.Id, x.Team is null ? x.DisplayName : $"{x.DisplayName} ({x.Team.Name})"))
            .Where(x => string.IsNullOrWhiteSpace(context.SearchString)
                        || x.DisplayName.Contains(context.SearchString, StringComparison.OrdinalIgnoreCase));
    }
}
