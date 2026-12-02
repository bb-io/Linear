using Apps.Linear.Actions;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class UserActionsTests : TestBase
{
    [TestMethod]
    public async Task SearchUsers_WithoutFilters_ReturnsUsers()
    {
        var actions = new UserActions(InvocationContext);

        var result = await actions.SearchUsers(new SearchUsersRequest());

        PrintJsonResult(result);
        Assert.IsTrue(result.Users.Any());
        Assert.AreEqual(result.Users.Count, result.TotalCount);
    }

    [TestMethod]
    public async Task SearchUsers_ActiveTeamMembersByEmail_ReturnsMatchingUsers()
    {
        var actions = new UserActions(InvocationContext);
        var teams = await new TeamDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var user = (await actions.SearchUsers(new SearchUsersRequest { TeamId = teams.First().Value })).Users.First();
        var emailDomain = user.Email.Split('@').Last().ToUpperInvariant();

        var result = await actions.SearchUsers(new SearchUsersRequest
        {
            TeamId = teams.First().Value,
            EmailContains = emailDomain,
            NameContains = user.Name,
            DisplayNameContains = user.DisplayName,
            Active = true
        });

        PrintJsonResult(result);
        Assert.IsTrue(result.Users.Any(x => x.UserId == user.UserId));
        Assert.IsTrue(result.Users.All(x => x.Active));
    }

    [TestMethod]
    public async Task SearchUsers_Deactivated_ReturnsOnlyDeactivatedUsers()
    {
        var actions = new UserActions(InvocationContext);

        var result = await actions.SearchUsers(new SearchUsersRequest { Active = false });

        PrintJsonResult(result);
        Assert.IsTrue(result.Users.All(x => !x.Active));
    }

    [TestMethod]
    public async Task GetUser_FirstFoundUser_ReturnsUser()
    {
        var actions = new UserActions(InvocationContext);
        var user = (await actions.SearchUsers(new SearchUsersRequest())).Users.First();

        var result = await actions.GetUser(new UserIdentifier { UserId = user.UserId });

        PrintJsonResult(result);
        Assert.AreEqual(user.UserId, result.UserId);
        Assert.AreEqual(user.Email, result.Email);
    }

    [TestMethod]
    public async Task FindUser_ByEmailAndByName_ReturnsUser()
    {
        var actions = new UserActions(InvocationContext);
        var user = (await actions.SearchUsers(new SearchUsersRequest { Active = true })).Users.First();

        var byEmail = await actions.FindUser(new FindUserRequest { Email = user.Email.ToUpperInvariant() });
        var byName = await actions.FindUser(new FindUserRequest { Name = user.DisplayName.ToLowerInvariant() });

        PrintJsonResult(byEmail);
        Assert.AreEqual(user.UserId, byEmail?.UserId);
        Assert.AreEqual(user.UserId, byName?.UserId);
    }

    [TestMethod]
    public async Task FindUser_UnknownEmail_ReturnsNull()
    {
        var actions = new UserActions(InvocationContext);

        var result = await actions.FindUser(new FindUserRequest { Email = $"{Guid.NewGuid()}@example.com" });

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task FindUser_WithoutEmailAndName_ThrowsMisconfiguration()
    {
        var actions = new UserActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(
            () => actions.FindUser(new FindUserRequest()));
    }
}
