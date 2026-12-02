using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Apps.Linear.Models.Responses;
using Apps.Linear.Utils;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Actions;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Actions;

[ActionList("Users")]
public class UserActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private const string GetUserQuery = $$"""
        query($id: String!) {
            result: user(id: $id) { {{GraphQlFields.User}} }
        }
        """;

    private const string SearchUsersQuery = $$"""
        query($filter: UserFilter, $includeDisabled: Boolean, $first: Int, $after: String) {
            result: users(filter: $filter, includeDisabled: $includeDisabled, first: $first, after: $after) {
                nodes { {{GraphQlFields.User}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    private const string SearchTeamMembersQuery = $$"""
        query($teamId: String!, $filter: UserFilter, $includeDisabled: Boolean, $first: Int, $after: String) {
            result: team(id: $teamId) {
                connection: members(filter: $filter, includeDisabled: $includeDisabled, first: $first, after: $after) {
                    nodes { {{GraphQlFields.User}} }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    [Action("Get user", Description = "Get a user with their name, display name, email and whether they are active.")]
    public async Task<UserResponse> GetUser([ActionParameter] UserIdentifier input)
    {
        InputValidator.ValidateRequired(input.UserId, "User ID");

        var user = await Client.ExecuteGraphQl<UserDetailsDto>(GetUserQuery, new { id = input.UserId.Trim() });

        return new UserResponse(user);
    }

    [Action("Find user", Description = "Find a user by exact email, or by exact full name or display name, ignoring capitalization. Returns nothing when no user matches.")]
    public async Task<UserResponse?> FindUser([ActionParameter] FindUserRequest input)
    {
        if (string.IsNullOrWhiteSpace(input.Email) && string.IsNullOrWhiteSpace(input.Name))
            throw new PluginMisconfigurationException("Please fill in 'Email' or 'Name'.");

        var filter = new Dictionary<string, object?>();

        if (!string.IsNullOrWhiteSpace(input.Email))
            filter["email"] = new { eqIgnoreCase = input.Email.Trim() };

        if (!string.IsNullOrWhiteSpace(input.Name))
        {
            var name = input.Name.Trim();
            filter["or"] = new object[]
            {
                new { name = new { eqIgnoreCase = name } },
                new { displayName = new { eqIgnoreCase = name } }
            };
        }

        var users = await SearchUsers(null, filter, true);
        var user = users.OrderByDescending(x => x.Active).FirstOrDefault();

        return user is null ? null : new UserResponse(user);
    }

    [Action("Search users", Description = "Search users by name, display name, email, team and whether they are active.")]
    public async Task<SearchUsersResponse> SearchUsers([ActionParameter] SearchUsersRequest input)
    {
        var filter = new Dictionary<string, object?>();

        if (!string.IsNullOrWhiteSpace(input.NameContains))
            filter["name"] = new { containsIgnoreCase = input.NameContains.Trim() };

        if (!string.IsNullOrWhiteSpace(input.DisplayNameContains))
            filter["displayName"] = new { containsIgnoreCase = input.DisplayNameContains.Trim() };

        if (!string.IsNullOrWhiteSpace(input.EmailContains))
            filter["email"] = new { containsIgnoreCase = input.EmailContains.Trim() };

        if (input.Active.HasValue)
            filter["active"] = new { eq = input.Active.Value };

        var users = await SearchUsers(input.TeamId, filter, input.Active != true);

        return new()
        {
            Users = users.Select(x => new UserResponse(x)).ToList(),
            TotalCount = users.Count
        };
    }

    private Task<List<UserDetailsDto>> SearchUsers(string? teamId, Dictionary<string, object?> filter,
        bool includeDisabled)
    {
        var variables = new Dictionary<string, object?>
        {
            ["filter"] = filter,
            ["includeDisabled"] = includeDisabled
        };

        if (string.IsNullOrWhiteSpace(teamId))
            return Client.Paginate<UserDetailsDto>(SearchUsersQuery, variables);

        variables["teamId"] = teamId.Trim();

        return Client.Paginate<NestedConnectionDto<UserDetailsDto>, UserDetailsDto>(SearchTeamMembersQuery,
            variables, x => x.Connection);
    }
}
