using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class IssueDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string IssuesQuery = """
        query($filter: IssueFilter) {
            result: issues(first: 50, filter: $filter, orderBy: updatedAt) { nodes { id identifier title } }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var searchString = context.SearchString?.Trim();
        var filter = string.IsNullOrWhiteSpace(searchString)
            ? null
            : new
            {
                or = new object[]
                {
                    new { title = new { containsIgnoreCase = searchString } },
                    new { id = new { eq = searchString } }
                }
            };

        var issues = await Client.ExecuteGraphQl<ConnectionDto<IssueReferenceDto>>(IssuesQuery, new { filter });

        return issues.Nodes.Select(x => new DataSourceItem(x.Id, $"{x.Identifier} {x.Title}"));
    }
}
