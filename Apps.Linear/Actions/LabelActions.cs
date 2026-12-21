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

[ActionList("Labels")]
public class LabelActions(InvocationContext invocationContext) : Invocable(invocationContext)
{
    [Action("Get project label group", Description = "Retrieves a project label group and its associated labels.")]
    public async Task<ProjectLabelGroupResponse> GetProjectLabelGroup([ActionParameter] ProjectLabelGroupIdentifier input)
    {
        InputValidator.ValidateRequired(input.ProjectLabelGroupId, "Project label group ID");

        var groupId = input.ProjectLabelGroupId.Trim();
        var group = await Client.ExecuteGraphQl<ProjectLabelDto>(GraphQlOperations.GetProjectLabel, new { id = groupId });

        if (group is null)
            throw new PluginMisconfigurationException("The project label group was not found. Please check 'Project label group ID'.");

        if (!group.IsGroup)
            throw new PluginMisconfigurationException("The provided 'Project label group ID' belongs to an individual project label. Please select a project label group.");

        var labels = await Client.Paginate<NestedConnectionDto<ProjectLabelDto>, ProjectLabelDto>(
            GraphQlOperations.SearchProjectLabelChildren, new Dictionary<string, object?> { ["id"] = groupId },
            x => x.Connection);

        return new ProjectLabelGroupResponse(group, labels);
    }

    [Action("Add labels to issue", Description = "Add labels to an issue without removing its existing labels.")]
    public Task<IssueResponse> AddLabelsToIssue([ActionParameter] IssueIdentifier issue,
        [ActionParameter] IssueLabelsRequest input)
    {
        return ChangeIssueLabels(issue, input, "addedLabelIds", "add the labels to the issue");
    }

    [Action("Find label by name", Description = "Find an issue label by its name, ignoring capitalization. Returns nothing when no label has that name.")]
    public async Task<LabelResponse?> FindLabelByName([ActionParameter] FindLabelRequest input)
    {
        InputValidator.ValidateRequired(input.LabelName, "Label name");

        var label = await LabelResolver.FindLabel(input.LabelName, input.TeamId);

        return label is null ? null : new LabelResponse(label);
    }

    [Action("Add labels to project", Description = "Add labels to a project, optionally replacing its existing labels.")]
    public async Task<ProjectResponse> AddLabelsToProject([ActionParameter] ProjectIdentifier project,
        [ActionParameter] ProjectLabelsRequest input)
    {
        InputValidator.ValidateRequired(project.ProjectId, "Project ID");
        var labelIds = input.LabelIds?.Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim()).Distinct().ToList() ?? [];
        if (labelIds.Count == 0)
            throw new PluginMisconfigurationException("Please select at least one label in 'Label IDs'.");

        var projectId = project.ProjectId.Trim();
        var keep = input.KeepExistingLabels ?? true;
        var existing = keep ? await GetAssignedProjectLabels(projectId) : [];
        var selected = new List<ProjectLabelDto>();
        foreach (var labelId in labelIds)
        {
            var label = await GetProjectLabelForAssignment(labelId);
            if (label is null || label.IsGroup)
                throw new PluginMisconfigurationException($"Project label '{labelId}' was not found or is a label group. Please select an individual project label.");
            selected.Add(label);
        }

        var conflicts = (keep ? existing.Concat(selected) : selected)
            .Where(x => x.Parent is not null && x.Parent.GroupType != "multiSelect")
            .GroupBy(x => x.Parent!.Id)
            .Any(group => group.Select(x => x.Id).Distinct().Skip(1).Any());
        if (conflicts)
            throw new PluginMisconfigurationException("Only one label from a single-select project label group can be assigned. Choose labels that do not conflict with existing labels.");

        if (keep)
        {
            var assignedIds = existing.Select(x => x.Id).ToHashSet();
            foreach (var labelId in labelIds.Where(x => !assignedIds.Contains(x)))
                await AddProjectLabel(projectId, labelId);
        }
        else
            await ReplaceProjectLabels(projectId, labelIds);

        var updated = await GetProjectForLabels(projectId)
            ?? throw new PluginApplicationException("Linear did not return the updated project.");
        var finalLabels = await GetAssignedProjectLabels(projectId);
        var finalIds = finalLabels.Select(x => x.Id).ToHashSet();
        if (labelIds.Any(x => !finalIds.Contains(x)) ||
            (keep && existing.Any(x => !finalIds.Contains(x.Id))) ||
            (!keep && finalIds.Count != labelIds.Count))
            throw new PluginApplicationException("The project's labels changed during the update or Linear did not apply all requested labels. Please review the project and retry.");
        updated.Labels = new ConnectionDto<ProjectLabelDto> { Nodes = finalLabels };
        return new ProjectResponse(updated);
    }

   

    [Action("Remove labels from issue", Description = "Remove labels from an issue and keep its other labels.")]
    public Task<IssueResponse> RemoveLabelsFromIssue([ActionParameter] IssueIdentifier issue,
        [ActionParameter] IssueLabelsRequest input)
    {
        return ChangeIssueLabels(issue, input, "removedLabelIds", "remove the labels from the issue");
    }

    [Action("Get issue labels in group", Description = "Get the labels of an issue that belong to a label group, for example Content Type.")]
    public async Task<IssueLabelsResponse> GetIssueLabelsInGroup([ActionParameter] IssueIdentifier issue,
        [ActionParameter] LabelGroupIdentifier group)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");
        InputValidator.ValidateRequired(group.LabelGroupId, "Label group ID");

        var variables = new Dictionary<string, object?>
        {
            ["id"] = issue.IssueId.Trim(),
            ["filter"] = new { parent = new { id = new { eq = group.LabelGroupId.Trim() } } }
        };

        var labels = await Client.Paginate<NestedConnectionDto<LabelDto>, LabelDto>(GraphQlOperations.SearchIssueLabels, variables,
            x => x.Connection);

        return new()
        {
            Labels = labels.Select(x => new LabelResponse(x)).ToList(),
            LabelNames = labels.Select(x => x.Name).ToList()
        };
    }

    [Action("Get project labels in group", Description = "Get the labels of a project that belong to a specific project label group.")]
    public async Task<ProjectLabelsResponse> GetProjectLabelsInGroup([ActionParameter] ProjectIdentifier project,
        [ActionParameter] ProjectLabelGroupIdentifier group)
    {
        InputValidator.ValidateRequired(project.ProjectId, "Project ID");
        InputValidator.ValidateRequired(group.ProjectLabelGroupId, "Project label group ID");

        var variables = new Dictionary<string, object?>
        {
            ["id"] = project.ProjectId.Trim(),
            ["filter"] = new { parent = new { id = new { eq = group.ProjectLabelGroupId.Trim() } } }
        };

        var labels = await Client.Paginate<NestedConnectionDto<ProjectLabelDto>, ProjectLabelDto>(
            GraphQlOperations.SearchAssignedProjectLabels, variables, x => x.Connection);

        return new()
        {
            ProjectLabels = labels.Select(x => new ProjectLabelResponse(x)).ToList(),
            LabelNames = labels.Select(x => x.Name).ToList()
        };
    }

    private async Task<IssueResponse> ChangeIssueLabels(IssueIdentifier issue, IssueLabelsRequest input,
        string labelIdsField, string operation)
    {
        InputValidator.ValidateRequired(issue.IssueId, "Issue ID");

        var labelIds = await LabelResolver.ResolveLabelIds(input.LabelIds, input.LabelNames);

        if (labelIds.Count == 0)
            throw new PluginMisconfigurationException("Please select at least one label in 'Label IDs' or fill in 'Label names'.");

        var variables = new
        {
            id = issue.IssueId.Trim(),
            input = new Dictionary<string, object?> { [labelIdsField] = labelIds }
        };

        var payload = await Client.ExecuteMutation<IssuePayloadDto>(GraphQlOperations.UpdateIssue, variables,
            operation);

        return new IssueResponse(payload.Issue);
    }

    protected virtual Task<List<ProjectLabelDto>> GetAssignedProjectLabels(string id) =>
      Client.Paginate<NestedConnectionDto<ProjectLabelDto>, ProjectLabelDto>(
          GraphQlOperations.SearchAssignedProjectLabelsForAssignment, new Dictionary<string, object?> { ["id"] = id },
          x => x.Connection);

    protected virtual async Task AddProjectLabel(string id, string labelId) =>
        await Client.ExecuteMutation<MutationPayloadDto>(GraphQlOperations.AddProjectLabel, new { id, labelId }, "add the label to the project");

    protected virtual async Task ReplaceProjectLabels(string id, List<string> labelIds) =>
        await Client.ExecuteMutation<ProjectPayloadDto>(GraphQlOperations.UpdateProject,
            new { id, input = new { labelIds } }, "replace the project labels");

    protected virtual Task<ProjectDetailsDto> GetProjectForLabels(string id) =>
        Client.ExecuteGraphQl<ProjectDetailsDto>(GraphQlOperations.GetProject, new { id });

    protected virtual Task<ProjectLabelDto> GetProjectLabelForAssignment(string id) =>
       Client.ExecuteGraphQl<ProjectLabelDto>(GraphQlOperations.GetProjectLabelForAssignment, new { id });


}
