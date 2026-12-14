using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class IssueResponse
{
    public IssueResponse()
    {
    }

    public IssueResponse(IssueDto issue)
    {
        IssueId = issue.Id;
        Identifier = issue.Identifier;
        Url = issue.Url;
        Title = issue.Title;
        Description = issue.Description;
        TeamId = issue.Team?.Id;
        TeamName = issue.Team?.Name;
        StatusId = issue.State?.Id;
        StatusName = issue.State?.Name;
        Estimate = issue.Estimate;
        LabelIds = issue.Labels?.Nodes.Select(x => x.Id).ToList() ?? [];
        LabelNames = issue.Labels?.Nodes.Select(x => x.Name).ToList() ?? [];
        ParentIssueId = issue.Parent?.Id;
        ParentIssueIdentifier = issue.Parent?.Identifier;
        ProjectId = issue.Project?.Id;
        ProjectName = issue.Project?.Name;
        CycleId = issue.Cycle?.Id;
        CycleName = issue.Cycle?.DisplayName;
        Priority = issue.Priority;
        PriorityName = issue.PriorityLabel;
        DueDate = issue.DueDate;
        CreatedAt = issue.CreatedAt;
        UpdatedAt = issue.UpdatedAt;
        AssigneeId = issue.Assignee?.Id;
        AssigneeName = issue.Assignee?.Name;
        AssigneeEmail = issue.Assignee?.Email;
        CreatorId = issue.Creator?.Id;
        CreatorName = issue.Creator?.Name;
        CreatorEmail = issue.Creator?.Email;
    }

    [Display("Issue ID")]
    public string IssueId { get; set; } = string.Empty;

    [Display("Identifier", Description = "The human-readable issue identifier, for example ENG-123.")]
    public string Identifier { get; set; } = string.Empty;

    [Display("URL")]
    public string Url { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Description", Description = "The issue description in Markdown.")]
    public string? Description { get; set; }

    [Display("Team ID")]
    public string? TeamId { get; set; }

    [Display("Team name")]
    public string? TeamName { get; set; }

    [Display("Status ID")]
    public string? StatusId { get; set; }

    [Display("Status name")]
    public string? StatusName { get; set; }
    public double? Estimate { get; set; }

    [Display("Label IDs")]
    public List<string> LabelIds { get; set; } = [];

    [Display("Label names")]
    public List<string> LabelNames { get; set; } = [];

    [Display("Parent issue ID")]
    public string? ParentIssueId { get; set; }

    [Display("Parent issue identifier")]
    public string? ParentIssueIdentifier { get; set; }

    [Display("Project ID")]
    public string? ProjectId { get; set; }

    [Display("Project name")]
    public string? ProjectName { get; set; }

    [Display("Cycle ID")]
    public string? CycleId { get; set; }

    [Display("Cycle name")]
    public string? CycleName { get; set; }

    [Display("Priority", Description = "0 - No priority, 1 - Urgent, 2 - High, 3 - Medium, 4 - Low.")]
    public int Priority { get; set; }

    [Display("Priority name")]
    public string PriorityName { get; set; } = string.Empty;

    [Display("Due date")]
    public DateTime? DueDate { get; set; }

    [Display("Created at")]
    public DateTime CreatedAt { get; set; }

    [Display("Updated at")]
    public DateTime UpdatedAt { get; set; }

    [Display("Assignee ID")]
    public string? AssigneeId { get; set; }

    [Display("Assignee name")]
    public string? AssigneeName { get; set; }

    [Display("Assignee email")]
    public string? AssigneeEmail { get; set; }

    [Display("Creator ID")]
    public string? CreatorId { get; set; }

    [Display("Creator name")]
    public string? CreatorName { get; set; }

    [Display("Creator email")]
    public string? CreatorEmail { get; set; }
}
