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
    [Action("Create project", Description = "Create a project for one or more teams.")]
    public async Task<ProjectResponse> CreateProject([ActionParameter] CreateProjectRequest input)
    {
        InputValidator.ValidateRequired(input.Name, "Name");
        var teams = input.TeamIds?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList() ?? [];
        if (teams.Count == 0)
            throw new PluginMisconfigurationException("Please add at least one team to 'Team IDs'.");
        InputValidator.ValidateDateRange(input.StartDate, input.TargetDate, "Start date", "Target date");

        var projectInput = new Dictionary<string, object?> { ["name"] = input.Name.Trim(), ["teamIds"] = teams }
            .AddIfNotEmpty("description", input.Description)
            .AddIfNotNull("content", input.Content)
            .AddIfNotEmpty("statusId", input.StatusId)
            .AddIfNotEmpty("leadId", input.LeadId)
            .AddIfNotEmpty("memberIds", input.MemberIds)
            .AddIfNotNull("startDate", input.StartDate?.ToLinearDate())
            .AddIfNotNull("targetDate", input.TargetDate?.ToLinearDate())
            .AddIfNotNull("priority", InputValidator.ParsePriority(input.Priority));

        var payload = await Client.ExecuteMutation<ProjectPayloadDto>(GraphQlOperations.CreateProject,
            new { input = projectInput }, "create the project");
        return new ProjectResponse(payload.Project);
    }

    [Action("Add link to project", Description = "Add an external resource link to a project.")]
    public async Task<ProjectLinkResponse> AddLinkToProject([ActionParameter] ProjectIdentifier project,
        [ActionParameter] AddProjectLinkRequest input)
    {
        InputValidator.ValidateRequired(project.ProjectId, "Project ID");
        InputValidator.ValidateRequired(input.Url, "URL");
        InputValidator.ValidateRequired(input.Title, "Title");
        if (!Uri.TryCreate(input.Url.Trim(), UriKind.Absolute, out var url) ||
            (url.Scheme != Uri.UriSchemeHttp && url.Scheme != Uri.UriSchemeHttps))
            throw new PluginMisconfigurationException("'URL' must be an absolute HTTP or HTTPS URL.");

        var projectId = project.ProjectId.Trim();
        var payload = await Client.ExecuteMutation<EntityExternalLinkPayloadDto>(GraphQlOperations.CreateProjectLink,
            new { input = new { projectId, url = input.Url.Trim(), label = input.Title.Trim() } }, "add the link to the project");
        var link = payload.EntityExternalLink ?? throw new PluginApplicationException("Linear did not return the created link.");
        return new ProjectLinkResponse { LinkId = link.Id, Title = link.Label, Url = link.Url, ProjectId = projectId };
    }

    [Action("Create project update", Description = "Publishes a new project update in Linear with Markdown content.")]
    public async Task<ProjectUpdateResponse> CreateProjectUpdate([ActionParameter] ProjectIdentifier project,
        [ActionParameter] ProjectUpdateBodyRequest input)
    {
        InputValidator.ValidateRequired(project.ProjectId, "Project ID");
        InputValidator.ValidateRequired(input.Body, "Body");

        if (!string.IsNullOrWhiteSpace(input.Health) && input.Health.Trim() is not ("onTrack" or "atRisk" or "offTrack"))
            throw new PluginMisconfigurationException("'Health' must be one of: onTrack, atRisk or offTrack.");

        var currentProject = await Client.ExecuteGraphQl<ProjectDetailsDto>(GraphQlOperations.GetProjectHealth,
            new { id = project.ProjectId.Trim() });

        if (currentProject is null)
            throw new PluginMisconfigurationException("The project was not found. Please check 'Project ID'.");

        // Preserve reported health when no value is supplied; otherwise let Linear apply its native default.
        var health = string.IsNullOrWhiteSpace(input.Health) ? currentProject.Health : input.Health;
        var updateInput = new Dictionary<string, object?>
        {
            ["projectId"] = currentProject.Id,
            ["body"] = input.Body,
            ["isDiffHidden"] = true
        }.AddIfNotEmpty("health", health);

        var payload = await Client.ExecuteMutation<ProjectUpdatePayloadDto>(GraphQlOperations.CreateProjectUpdate,
            new { input = updateInput }, "create the project update");

        return new ProjectUpdateResponse(payload.ProjectUpdate);
    }

    [Action("Update project update", Description = "Edits an existing project update's Markdown content and optionally its health.")]
    public async Task<ProjectUpdateResponse> UpdateProjectUpdate([ActionParameter] ProjectUpdateIdentifier update,
        [ActionParameter] UpdateProjectUpdateRequest input)
    {
        InputValidator.ValidateRequired(update.UpdateId, "Update ID");
        InputValidator.ValidateRequired(input.Body, "Body");

        if (!string.IsNullOrWhiteSpace(input.Health) && input.Health.Trim() is not ("onTrack" or "atRisk" or "offTrack"))
            throw new PluginMisconfigurationException("'Health' must be one of: onTrack, atRisk or offTrack.");

        var updateInput = new Dictionary<string, object?> { ["body"] = input.Body }
            .AddIfNotEmpty("health", input.Health);

        var payload = await Client.ExecuteMutation<ProjectUpdatePayloadDto>(GraphQlOperations.UpdateProjectUpdate,
            new { id = update.UpdateId.Trim(), input = updateInput }, "update the project update");

        return new ProjectUpdateResponse(payload.ProjectUpdate);
    }

    [Action("Search project updates", Description = "Search project updates by project, text and creation date. Returns the newest updates first by default.")]
    public async Task<SearchProjectUpdatesResponse> SearchProjectUpdates(
    [ActionParameter] ProjectIdentifier project,
    [ActionParameter] SearchProjectUpdatesRequest input)
    {
        InputValidator.ValidateRequired(project.ProjectId, "Project ID");
        InputValidator.ValidatePositive(input.Limit, "Limit");
        InputValidator.ValidateDateRange(
            input.CreatedAfter,
            input.CreatedBefore,
            "Created after",
            "Created before");

        var filter = new Dictionary<string, object?>()
            .AddIdFilter("project", project.ProjectId)
            .AddDateRangeFilter(
                "createdAt",
                input.CreatedAfter,
                input.CreatedBefore);

        var variables = new Dictionary<string, object?>
        {
            ["filter"] = filter
        };

        var updates = await Client.Paginate<ProjectUpdateDto>(
            GraphQlOperations.SearchProjectUpdates,
            variables);

        IEnumerable<ProjectUpdateDto> results = updates;

        if (!string.IsNullOrWhiteSpace(input.TextContains))
        {
            var text = input.TextContains.Trim();

            results = results.Where(x =>
                x.Body?.Contains(
                    text,
                    StringComparison.OrdinalIgnoreCase) == true);
        }

        results = input.OldestFirst == true
            ? results.OrderBy(x => x.CreatedAt)
            : results.OrderByDescending(x => x.CreatedAt);

        if (input.Limit.HasValue)
            results = results.Take(input.Limit.Value);

        return new SearchProjectUpdatesResponse
        {
            ProjectUpdates = results
                .Select(x => new ProjectUpdateResponse(x))
                .ToList()
        };
    }

    [Action("Get project", Description = "Get a project with its status, labels, teams, lead, members, start and target dates and associated issues.")]
    public async Task<GetProjectResponse> GetProject([ActionParameter] ProjectIdentifier input)
    {
        InputValidator.ValidateRequired(input.ProjectId, "Project ID");

        var projectId = input.ProjectId.Trim();
        var project = await Client.ExecuteGraphQl<ProjectDetailsDto>(GraphQlOperations.GetProject, new { id = projectId });

        var issueVariables = new Dictionary<string, object?>
        {
            ["filter"] = new Dictionary<string, object?>().AddIdFilter("project", project.Id)
        };
        var issues = await Client.Paginate<IssueDto>(GraphQlOperations.SearchIssues, issueVariables);

        return new GetProjectResponse(project, issues);
    }

    [Action("Search projects", Description = "Search projects by name, team, status, labels, lead, creation date and target date.")]
    public async Task<SearchProjectsResponse> SearchProjects([ActionParameter] SearchProjectsRequest input)
    {
        InputValidator.ValidateDateRange(input.CreatedAfter, input.CreatedBefore, "Created after", "Created before");
        InputValidator.ValidateDateRange(input.TargetDateAfter, input.TargetDateBefore, "Target date after",
            "Target date before");

        var variables = new Dictionary<string, object?> { ["filter"] = CreateSearchProjectsFilter(input) };
        var projects = await Client.Paginate<ProjectDetailsDto>(GraphQlOperations.SearchProjects, variables);

        return new()
        {
            Projects = projects.Select(x => new ProjectResponse(x)).ToList()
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

        var payload = await Client.ExecuteMutation<ProjectPayloadDto>(GraphQlOperations.UpdateProject, variables,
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
