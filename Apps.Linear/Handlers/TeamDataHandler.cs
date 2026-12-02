using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class TeamDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string TeamsQuery = """
        query($filter: TeamFilter) {
            result: teams(first: 50, filter: $filter) { nodes { id key name } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = string.IsNullOrWhiteSpace(context.SearchString)
            ? null
            : new { name = new { containsIgnoreCase = context.SearchString } };

        var teams = await Client.ExecuteGraphQl<ConnectionDto<TeamDto>>(TeamsQuery, new { filter });

        return teams.Nodes.Select(x => new DataSourceItem(x.Id, x.Name));
    }
}
