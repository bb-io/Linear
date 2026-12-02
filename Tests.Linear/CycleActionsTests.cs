using Apps.Linear.Actions;
using Apps.Linear.Constants;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class CycleActionsTests : TestBase
{
    [TestMethod]
    public async Task SearchCycles_UpcomingCyclesOfTeam_ReturnsCycles()
    {
        var actions = new CycleActions(InvocationContext);
        var teamId = await GetTeamId();

        var result = await actions.SearchCycles(new SearchCyclesRequest
        {
            TeamId = teamId,
            Timing = CycleTimings.Upcoming
        });

        PrintJsonResult(result);
        Assert.IsTrue(result.Cycles.Any());
        Assert.IsTrue(result.Cycles.All(x => x.IsFuture && x.TeamId == teamId));
    }

    [TestMethod]
    public async Task SearchCycles_ByNumberAndDateRange_ReturnsMatchingCycle()
    {
        var actions = new CycleActions(InvocationContext);
        var cycle = (await actions.SearchCycles(new SearchCyclesRequest())).Cycles.First();

        var result = await actions.SearchCycles(new SearchCyclesRequest
        {
            Number = cycle.Number,
            StartsAfter = cycle.StartsAt!.Value.AddMinutes(-1),
            EndsBefore = cycle.EndsAt!.Value.AddMinutes(1)
        });

        PrintJsonResult(result);
        Assert.AreEqual(cycle.CycleId, result.Cycles.Single().CycleId);
    }

    [TestMethod]
    public async Task SearchCycles_UnknownTiming_ThrowsMisconfiguration()
    {
        var actions = new CycleActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(
            () => actions.SearchCycles(new SearchCyclesRequest { Timing = "next" }));
    }

    [TestMethod]
    public async Task GetCycle_FirstFoundCycle_ReturnsCycle()
    {
        var actions = new CycleActions(InvocationContext);
        var cycle = (await actions.SearchCycles(new SearchCyclesRequest())).Cycles.First();

        var result = await actions.GetCycle(new CycleIdentifier { CycleId = cycle.CycleId });

        PrintJsonResult(result);
        Assert.AreEqual(cycle.CycleId, result.CycleId);
        Assert.IsNotNull(result.StartsAt);
        Assert.IsNotNull(result.EndsAt);
        Assert.IsFalse(string.IsNullOrEmpty(result.TeamName));
        Assert.IsFalse(string.IsNullOrEmpty(result.Name));
    }

    [TestMethod]
    public async Task FindCycleByDate_DateInsideCycle_ReturnsCycle()
    {
        var actions = new CycleActions(InvocationContext);
        var cycle = (await actions.SearchCycles(new SearchCyclesRequest())).Cycles.First();

        var result = await actions.FindCycleByDate(new FindCycleByDateRequest
        {
            TeamId = cycle.TeamId!,
            Date = cycle.StartsAt!.Value.AddDays(1)
        });

        PrintJsonResult(result);
        Assert.AreEqual(cycle.CycleId, result?.CycleId);
    }

    [TestMethod]
    public async Task FindCycleByDate_DateWithoutCycle_ReturnsNull()
    {
        var actions = new CycleActions(InvocationContext);

        var result = await actions.FindCycleByDate(new FindCycleByDateRequest
        {
            TeamId = await GetTeamId(),
            Date = new DateTime(2000, 1, 1, 0, 0, 0, DateTimeKind.Utc)
        });

        Assert.IsNull(result);
    }

    [TestMethod]
    public async Task AddIssueToCycle_TestIssue_SetsCycle()
    {
        var actions = new CycleActions(InvocationContext);
        var cycle = (await actions.SearchCycles(new SearchCyclesRequest())).Cycles.First();
        var issue = await CreateTestIssue();

        var result = await actions.AddIssueToCycle(new IssueIdentifier { IssueId = issue.IssueId },
            new CycleIdentifier { CycleId = cycle.CycleId });

        PrintJsonResult(result);
        Assert.AreEqual(cycle.CycleId, result.CycleId);
        Assert.AreEqual(cycle.Name, result.CycleName);
    }

    private async Task<string> GetTeamId()
    {
        var teams = await new TeamDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);

        return teams.First().Value;
    }
}
