using Apps.Linear.Constants;
using Apps.Linear.Events.Models;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Utils;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Polling;

namespace Apps.Linear.Events;

[PollingEventList]
public class ProjectPollingList(InvocationContext invocationContext) : Invocable(invocationContext)
{
    [PollingEvent("On all issues in project reach statuses", Description = "Wait until a project has issues and every issue is in an accepted status.")]
    public async Task<PollingEventResponse<ProjectIssueStatusMemory, ProjectIssueStatusResult>> OnAllIssuesReachStatuses(
        PollingEventRequest<ProjectIssueStatusMemory> request,
        [PollingEventParameter] ProjectIdentifier project,
        [PollingEventParameter] ProjectIssueStatusInput input)
    {
        InputValidator.ValidateRequired(project.ProjectId, "Project ID");
        var statusIds = input.StatusIds?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).Distinct().ToList() ?? [];
        if (statusIds.Count == 0)
            throw new PluginMisconfigurationException("Please select at least one status in 'Statuses'.");

        var projectId = project.ProjectId.Trim();
        var check = await CheckProjectIssueStatuses(projectId, statusIds);
        if (check is null)
            throw new PluginApplicationException("Linear did not return the requested project.");

        var complete = check.IsComplete();
        var flyBird = complete && !(request.Memory?.WasComplete ?? false);
        return new()
        {
            FlyBird = flyBird,
            Memory = new ProjectIssueStatusMemory { WasComplete = complete },
            Result = flyBird ? new ProjectIssueStatusResult { ProjectId = projectId } : null
        };
    }

    protected virtual Task<ProjectIssueStatusCheckDto> CheckProjectIssueStatuses(string projectId, List<string> statusIds) =>
        Client.ExecuteGraphQl<ProjectIssueStatusCheckDto>(GraphQlOperations.CheckProjectIssueStatuses,
            new { projectId, statusIds });
}
