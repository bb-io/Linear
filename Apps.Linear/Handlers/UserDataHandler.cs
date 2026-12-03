using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class UserDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = string.IsNullOrWhiteSpace(context.SearchString)
            ? null
            : new
            {
                or = new object[]
                {
                    new { name = new { containsIgnoreCase = context.SearchString } },
                    new { email = new { containsIgnoreCase = context.SearchString } }
                }
            };

        var users = await Client.Paginate<UserDetailsDto>(GraphQlOperations.SearchUsers,
            new Dictionary<string, object?> { ["filter"] = filter }, LinearClient.MaxPageSize);

        return users.Select(x =>
            new DataSourceItem(x.Id, string.IsNullOrEmpty(x.Email) ? x.Name : $"{x.Name} ({x.Email})"));
    }
}
