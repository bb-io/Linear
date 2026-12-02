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

[ActionList("Projects")]
public class ProjectActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private const string GetProjectQuery = $$"""
        query($id: String!) {
            result: project(id: $id) { {{GraphQlFields.Project}} }
        }
        """;

    private const string ProjectIssuesQuery = $$"""
        query($filter: IssueFilter, $first: Int, $after: String) {
            result: issues(filter: $filter, first: $first, after: $after) {
                nodes { {{GraphQlFields.Issue}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    private const string SearchProjectsQuery = $$"""
        query($filter: ProjectFilter, $first: Int, $after: String) {
            result: projects(filter: $filter, first: $first, after: $after) {
                nodes { {{GraphQlFields.Project}} }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    private const string UpdateProjectMutation = $$"""
        mutation($id: String!, $input: ProjectUpdateInput!) {
            result: projectUpdate(id: $id, input: $input) { success project { {{GraphQlFields.Project}} } }
        }
        """;

    [Action("Get project", Description = "Get a project with its status, labels, teams, lead, members, start and target dates and associated issues.")]
    public async Task<GetProjectResponse> GetProject([ActionParameter] ProjectIdentifier input)
    {
        InputValidator.ValidateRequired(input.ProjectId, "Project ID");

        var projectId = input.ProjectId.Trim();
        var project = await Client.ExecuteGraphQl<ProjectDetailsDto>(GetProjectQuery, new { id = projectId });

        var issueVariables = new Dictionary<string, object?>
        {
            ["filter"] = new Dictionary<string, object?>().AddIdFilter("project", project.Id)
        };
        var issues = await Client.Paginate<IssueDto>(ProjectIssuesQuery, issueVariables);

        return new GetProjectResponse(project, issues);
    }

    [Action("Search projects", Description = "Search projects by name, team, status, labels, lead, creation date and target date.")]
    public async Task<SearchProjectsResponse> SearchProjects([ActionParameter] SearchProjectsRequest input)
    {
        InputValidator.ValidateDateRange(input.CreatedAfter, input.CreatedBefore, "Created after", "Created before");
        InputValidator.ValidateDateRange(input.TargetDateAfter, input.TargetDateBefore, "Target date after",
            "Target date before");

        var variables = new Dictionary<string, object?> { ["filter"] = CreateSearchProjectsFilter(input) };
        var projects = await Client.Paginate<ProjectDetailsDto>(SearchProjectsQuery, variables);

        return new()
        {
            Projects = projects.Select(x => new ProjectResponse(x)).ToList(),
            TotalCount = projects.Count
        };
    }

    [Action("Update project", Description = "Update a project's name, description, status, lead, start date or target date.")]
    public async Task<ProjectResponse> UpdateProject([ActionParameter] ProjectIdentifier project,
        [ActionParameter] UpdateProjectRequest input)
    {
        InputValidator.ValidateRequired(project.ProjectId, "Project ID");
        InputValidator.ValidateDateRange(input.StartDate, input.TargetDate, "Start date", "Target date");

        var projectInput = new Dictionary<string, object?>()
            .AddIfNotEmpty("name", input.Name)
            .AddIfNotNull("description", input.Description)
            .AddIfNotEmpty("statusId", input.StatusId)
            .AddIfNotEmpty("leadId", input.LeadId)
            .AddIfNotNull("startDate", input.StartDate?.ToLinearDate())
            .AddIfNotNull("targetDate", input.TargetDate?.ToLinearDate());

        if (projectInput.Count == 0)
            throw new PluginMisconfigurationException("Please fill in at least one field to update.");

        var variables = new
        {
            id = project.ProjectId.Trim(),
            input = projectInput
        };

        var payload = await Client.ExecuteMutation<ProjectPayloadDto>(UpdateProjectMutation, variables,
            "update the project");

        return new ProjectResponse(payload.Project);
    }

    private static Dictionary<string, object?> CreateSearchProjectsFilter(SearchProjectsRequest input)
    {
        var filter = new Dictionary<string, object?>()
            .AddIdFilter("lead", input.LeadId)
            .AddDateRangeFilter("createdAt", input.CreatedAfter, input.CreatedBefore);

        if (!string.IsNullOrWhiteSpace(input.NameContains))
            filter["name"] = new { containsIgnoreCase = input.NameContains.Trim() };

        if (!string.IsNullOrWhiteSpace(input.TeamId))
            filter["accessibleTeams"] = new { some = new { id = new { eq = input.TeamId.Trim() } } };

        var statusIds = new Dictionary<string, object?>().AddIfNotEmpty("in", input.StatusIds);
        if (statusIds.Count > 0)
            filter["status"] = new { id = statusIds };

        var labelIds = new Dictionary<string, object?>().AddIfNotEmpty("in", input.LabelIds);
        if (labelIds.Count > 0)
            filter["labels"] = new { some = new { id = labelIds } };

        var targetDate = new Dictionary<string, object?>()
            .AddIfNotNull("gte", input.TargetDateAfter?.ToLinearDate())
            .AddIfNotNull("lte", input.TargetDateBefore?.ToLinearDate());
        if (targetDate.Count > 0)
            filter["targetDate"] = targetDate;

        return filter;
    }
}
