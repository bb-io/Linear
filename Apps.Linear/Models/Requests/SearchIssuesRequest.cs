using Apps.Linear.Handlers;
using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class SearchIssuesRequest
{
    [Display("Team ID")]
    [DataSource(typeof(TeamDataHandler))]
    public string? TeamId { get; set; }

    [Display("Project ID")]
    [DataSource(typeof(ProjectDataHandler))]
    public string? ProjectId { get; set; }

    [Display("Parent issue ID", Description = "Only return sub-issues of this issue.")]
    [DataSource(typeof(IssueDataHandler))]
    public string? ParentIssueId { get; set; }

    [Display("Status IDs", Description = "Only return issues in one of these statuses.")]
    [DataSource(typeof(WorkflowStateDataHandler))]
    public IEnumerable<string>? StatusIds { get; set; }

    [Display("Label IDs", Description = "Only return issues that have at least one of these labels.")]
    [DataSource(typeof(LabelDataHandler))]
    public IEnumerable<string>? LabelIds { get; set; }

    [Display("Label names", Description = "Only return issues that have at least one of these labels, matched ignoring capitalization. Combined with 'Label IDs'.")]
    public IEnumerable<string>? LabelNames { get; set; }

    [Display("Assignee ID")]
    [DataSource(typeof(UserDataHandler))]
    public string? AssigneeId { get; set; }

    [Display("Priority")]
    [StaticDataSource(typeof(PriorityDataHandler))]
    public string? Priority { get; set; }

    [Display("Title contains", Description = "Only return issues whose title contains this text, ignoring capitalization.")]
    public string? TitleContains { get; set; }

    [Display("Created after")]
    public DateTime? CreatedAfter { get; set; }

    [Display("Created before")]
    public DateTime? CreatedBefore { get; set; }

    [Display("Updated after")]
    public DateTime? UpdatedAfter { get; set; }

    [Display("Updated before")]
    public DateTime? UpdatedBefore { get; set; }

    [Display("Created in the last hours", Description = "Only return issues created within this number of hours before now.")]
    public int? CreatedInLastHours { get; set; }
}
