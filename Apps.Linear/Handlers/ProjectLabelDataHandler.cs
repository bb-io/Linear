using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class ProjectLabelDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = string.IsNullOrWhiteSpace(context.SearchString)
            ? null
            : new { name = new { containsIgnoreCase = context.SearchString } };

        var labels = await Client.Paginate<ProjectLabelDto>(GraphQlOperations.SearchProjectLabels,
            new Dictionary<string, object?> { ["filter"] = filter }, LinearClient.MaxPageSize);

        return labels
            .OrderBy(x => x.Name)
            .Select(x => new DataSourceItem(x.Id, x.Name));
    }
}
