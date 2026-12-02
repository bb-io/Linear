using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class ProjectDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string ProjectsQuery = """
        query($filter: ProjectFilter) {
            result: projects(first: 50, filter: $filter, orderBy: updatedAt) { nodes { id name } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = string.IsNullOrWhiteSpace(context.SearchString)
            ? null
            : new { name = new { containsIgnoreCase = context.SearchString } };

        var projects = await Client.ExecuteGraphQl<ConnectionDto<ProjectDto>>(ProjectsQuery, new { filter });

        return projects.Nodes.Select(x => new DataSourceItem(x.Id, x.Name));
    }
}
