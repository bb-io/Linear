using Apps.Linear.Constants;
using Apps.Linear.Extensions;
using Apps.Linear.Handlers.Static;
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

[ActionList("Issues")]
public class IssueActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private const string GetIssueQuery = $$"""
        query($id: String!) {
            result: issue(id: $id) { {{GraphQlFields.Issue}} }
        }
        """;

    private const string SearchIssuesQuery = $$"""
        query($filter: IssueFilter, $first: Int, $after: String) {
            result: issues(filter: $filter, first: $first, after: $after) {
                nodes { {{GraphQlFields.Issue}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    private const string CreateIssueMutation = $$"""
        mutation($input: IssueCreateInput!) {
            result: issueCreate(input: $input) { success issue { {{GraphQlFields.Issue}} } }
        }
        """;

    private const string UpdateIssueMutation = $$"""
        mutation($id: String!, $input: IssueUpdateInput!) {
            result: issueUpdate(id: $id, input: $input) { success issue { {{GraphQlFields.Issue}} } }
        }
        """;

    private const int NoPriority = 0;

    [Action("Get issue", Description = "Get an issue with its status, labels, parent, project, cycle, priority, due date, assignee and creator.")]
    public async Task<IssueResponse> GetIssue([ActionParameter] IssueIdentifier input)
    {
        InputValidator.ValidateRequired(input.IssueId, "Issue ID");

        var issue = await Client.ExecuteGraphQl<IssueDto>(GetIssueQuery, new { id = input.IssueId.Trim() });

        return new IssueResponse(issue);
    }

    [Action("Search issues", Description = "Search issues by team, project, parent, status, labels, assignee, priority, title and creation or update dates.")]
    public async Task<SearchIssuesResponse> SearchIssues([ActionParameter] SearchIssuesRequest input)
    {
        var filter = CreateSearchIssuesFilter(input);
        var variables = new Dictionary<string, object?> { ["filter"] = filter };

        var issues = await Client.Paginate<IssueDto>(SearchIssuesQuery, variables);

        return new()
        {
            Issues = issues.Select(x => new IssueResponse(x)).ToList(),
            TotalCount = issues.Count
        };
    }

    [Action("Create issue", Description = "Create an issue in a team with an optional Markdown description, project, parent, labels, assignee, due date, priority, cycle and status.")]
    public async Task<IssueResponse> CreateIssue([ActionParameter] CreateIssueRequest input)
    {
        InputValidator.ValidateRequired(input.TeamId, "Team ID");
        InputValidator.ValidateRequired(input.Title, "Title");

        var issueInput = new Dictionary<string, object?>
            {
                ["teamId"] = input.TeamId.Trim(),
                ["title"] = input.Title.Trim()
            }
            .AddIfNotEmpty("description", input.Description)
            .AddIfNotEmpty("projectId", input.ProjectId)
            .AddIfNotEmpty("parentId", input.ParentIssueId)
            .AddIfNotEmpty("labelIds", input.LabelIds)
            .AddIfNotEmpty("assigneeId", input.AssigneeId)
            .AddIfNotNull("dueDate", input.DueDate?.ToLinearDate())
            .AddIfNotNull("priority", InputValidator.ParsePriority(input.Priority))
            .AddIfNotEmpty("cycleId", input.CycleId)
            .AddIfNotEmpty("stateId", input.StatusId);

        var payload = await Client.ExecuteGraphQl<IssuePayloadDto>(CreateIssueMutation, new { input = issueInput });

        return CreateIssueResponse(payload, "create");
    }

    [Action("Update issue", Description = "Update an issue's status, assignee, due date, title, Markdown description, priority, parent, project or cycle, or clear optional fields.")]
    public async Task<IssueResponse> UpdateIssue([ActionParameter] IssueIdentifier issue,
        [ActionParameter] UpdateIssueRequest input)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");

        var issueInput = CreateUpdateIssueInput(input);

        if (issueInput.Count == 0)
            throw new PluginMisconfigurationException("Please fill in at least one field to update or select a field to clear.");

        var variables = new
        {
            id = issue.IssueId.Trim(),
            input = issueInput
        };

        var payload = await Client.ExecuteGraphQl<IssuePayloadDto>(UpdateIssueMutation, variables);

        return CreateIssueResponse(payload, "update");
    }

    private static Dictionary<string, object?> CreateSearchIssuesFilter(SearchIssuesRequest input)
    {
        InputValidator.ValidateDateRange(input.CreatedAfter, input.CreatedBefore, "Created after", "Created before");
        InputValidator.ValidateDateRange(input.UpdatedAfter, input.UpdatedBefore, "Updated after", "Updated before");
        InputValidator.ValidatePositive(input.CreatedInLastHours, "Created in the last hours");

        var filter = new Dictionary<string, object?>()
            .AddIdFilter("team", input.TeamId)
            .AddIdFilter("project", input.ProjectId)
            .AddIdFilter("parent", input.ParentIssueId)
            .AddIdFilter("assignee", input.AssigneeId)
            .AddDateRangeFilter("createdAt", GetCreatedFrom(input), input.CreatedBefore)
            .AddDateRangeFilter("updatedAt", input.UpdatedAfter, input.UpdatedBefore);

        var statusIds = new Dictionary<string, object?>().AddIfNotEmpty("in", input.StatusIds);
        if (statusIds.Count > 0)
            filter["state"] = new { id = statusIds };

        var labelIds = new Dictionary<string, object?>().AddIfNotEmpty("in", input.LabelIds);
        if (labelIds.Count > 0)
            filter["labels"] = new { some = new { id = labelIds } };

        var priority = InputValidator.ParsePriority(input.Priority);
        if (priority.HasValue)
            filter["priority"] = new { eq = priority.Value };

        if (!string.IsNullOrWhiteSpace(input.TitleContains))
            filter["title"] = new { containsIgnoreCase = input.TitleContains.Trim() };

        return filter;
    }

    private static DateTime? GetCreatedFrom(SearchIssuesRequest input)
    {
        if (input.CreatedInLastHours is null)
            return input.CreatedAfter;

        var createdInLastHoursFrom = DateTime.UtcNow.AddHours(-input.CreatedInLastHours.Value);

        return input.CreatedAfter is null || createdInLastHoursFrom > input.CreatedAfter.Value.ToUniversalTime()
            ? createdInLastHoursFrom
            : input.CreatedAfter;
    }

    private static Dictionary<string, object?> CreateUpdateIssueInput(UpdateIssueRequest input)
    {
        var issueInput = new Dictionary<string, object?>()
            .AddIfNotEmpty("stateId", input.StatusId)
            .AddIfNotEmpty("assigneeId", input.AssigneeId)
            .AddIfNotNull("dueDate", input.DueDate?.ToLinearDate())
            .AddIfNotEmpty("title", input.Title)
            .AddIfNotNull("description", input.Description)
            .AddIfNotNull("priority", InputValidator.ParsePriority(input.Priority))
            .AddIfNotEmpty("parentId", input.ParentIssueId)
            .AddIfNotEmpty("projectId", input.ProjectId)
            .AddIfNotEmpty("cycleId", input.CycleId);

        foreach (var field in input.FieldsToClear?.Distinct() ?? [])
            ClearField(issueInput, field);

        return issueInput;
    }

    private static void ClearField(Dictionary<string, object?> issueInput, string field)
    {
        if (issueInput.ContainsKey(field))
            throw new PluginMisconfigurationException(
                $"'{GetClearableFieldName(field)}' has a new value and is also selected in 'Fields to clear'. Please use only one of them.");

        issueInput[field] = field == ClearableIssueFields.Priority ? NoPriority : null;
    }

    private static string GetClearableFieldName(string field)
    {
        return new ClearableIssueFieldDataHandler()
            .GetData()
            .FirstOrDefault(x => x.Value == field)?.DisplayName ?? field;
    }

    private static IssueResponse CreateIssueResponse(IssuePayloadDto payload, string operation)
    {
        if (!payload.Success || payload.Issue is null)
            throw new PluginApplicationException($"Linear could not {operation} the issue. Please try again later.");

        return new IssueResponse(payload.Issue);
    }
}
