using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class UserDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string UsersQuery = """
        query($filter: UserFilter) {
            result: users(first: 50, filter: $filter) { nodes { id name email } }
        }
        """;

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

        var users = await Client.ExecuteGraphQl<ConnectionDto<UserDto>>(UsersQuery, new { filter });

        return users.Nodes.Select(x => new DataSourceItem(x.Id, x.Email is null ? x.Name : $"{x.Name} ({x.Email})"));
    }
}
