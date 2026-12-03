using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class IssueDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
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

        var issues = await Client.Paginate<IssueReferenceDto>(GraphQlOperations.SearchIssueReferences,
            new Dictionary<string, object?> { ["filter"] = filter }, LinearClient.MaxPageSize);

        return issues.Select(x => new DataSourceItem(x.Id, $"{x.Identifier} {x.Title}"));
    }
}
