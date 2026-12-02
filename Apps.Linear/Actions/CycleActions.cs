using Apps.Linear.Constants;
using Apps.Linear.Extensions;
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

[ActionList("Cycles")]
public class CycleActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private const string GetCycleQuery = $$"""
        query($id: String!) {
            result: cycle(id: $id) { {{GraphQlFields.Cycle}} }
        }
        """;

    private const string SearchCyclesQuery = $$"""
        query($filter: CycleFilter, $first: Int, $after: String) {
            result: cycles(filter: $filter, first: $first, after: $after) {
                nodes { {{GraphQlFields.Cycle}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    private static readonly Dictionary<string, string> TimingFilters = new()
    {
        [CycleTimings.Past] = "isPast",
        [CycleTimings.Current] = "isActive",
        [CycleTimings.Upcoming] = "isFuture"
    };

    [Action("Get cycle", Description = "Get a cycle with its number, name, team, start and end dates and completion date.")]
    public async Task<CycleResponse> GetCycle([ActionParameter] CycleIdentifier input)
    {
        InputValidator.ValidateRequired(input.CycleId, "Cycle ID");

        var cycle = await Client.ExecuteGraphQl<CycleDto>(GetCycleQuery, new { id = input.CycleId.Trim() });

        return new CycleResponse(cycle);
    }

    [Action("Search cycles", Description = "Search cycles by team, name, number, date range and whether they are past, current or upcoming.")]
    public async Task<SearchCyclesResponse> SearchCycles([ActionParameter] SearchCyclesRequest input)
    {
        InputValidator.ValidateDateRange(input.StartsAfter, input.EndsBefore, "Starts after", "Ends before");
        InputValidator.ValidatePositive(input.Number, "Number");

        var filter = new Dictionary<string, object?>().AddIdFilter("team", input.TeamId);

        if (!string.IsNullOrWhiteSpace(input.NameContains))
            filter["name"] = new { containsIgnoreCase = input.NameContains.Trim() };

        if (input.Number.HasValue)
            filter["number"] = new { eq = input.Number.Value };

        if (input.StartsAfter.HasValue)
            filter["startsAt"] = new { gte = input.StartsAfter.Value.ToLinearDateTime() };

        if (input.EndsBefore.HasValue)
            filter["endsAt"] = new { lte = input.EndsBefore.Value.ToLinearDateTime() };

        if (!string.IsNullOrWhiteSpace(input.Timing))
        {
            if (!TimingFilters.TryGetValue(input.Timing.Trim(), out var timingFilter))
                throw new PluginMisconfigurationException("'Timing' must be one of: past, current or upcoming.");

            filter[timingFilter] = new { eq = true };
        }

        var cycles = await SearchCycles(filter);

        return new()
        {
            Cycles = cycles.Select(x => new CycleResponse(x)).ToList(),
            TotalCount = cycles.Count
        };
    }

    [Action("Find cycle by date", Description = "Find the cycle of a team that covers a date. Returns nothing when no cycle covers it.")]
    public async Task<CycleResponse?> FindCycleByDate([ActionParameter] FindCycleByDateRequest input)
    {
        InputValidator.ValidateRequired(input.TeamId, "Team ID");

        if (input.Date == default)
            throw new PluginMisconfigurationException("Please fill in 'Date'.");

        var date = input.Date.ToLinearDateTime();
        var filter = new Dictionary<string, object?>()
            .AddIdFilter("team", input.TeamId);
        filter["startsAt"] = new { lte = date };
        filter["endsAt"] = new { gte = date };

        var cycle = (await SearchCycles(filter)).FirstOrDefault();

        return cycle is null ? null : new CycleResponse(cycle);
    }

    [Action("Add issue to cycle", Description = "Move an issue into a cycle.")]
    public async Task<IssueResponse> AddIssueToCycle([ActionParameter] IssueIdentifier issue,
        [ActionParameter] CycleIdentifier cycle)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");
        InputValidator.ValidateRequired(cycle.CycleId, "Cycle ID");

        var variables = new
        {
            id = issue.IssueId.Trim(),
            input = new { cycleId = cycle.CycleId.Trim() }
        };

        var payload = await Client.ExecuteMutation<IssuePayloadDto>(GraphQlOperations.UpdateIssue, variables,
            "add the issue to the cycle");

        return new IssueResponse(payload.Issue);
    }

    private async Task<List<CycleDto>> SearchCycles(Dictionary<string, object?> filter)
    {
        var variables = new Dictionary<string, object?> { ["filter"] = filter };
        var cycles = await Client.Paginate<CycleDto>(SearchCyclesQuery, variables);

        return cycles
            .OrderBy(x => x.StartsAt)
            .ToList();
    }
}
