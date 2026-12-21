using Apps.Linear.Handlers;
using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class CreateIssueRequest
{
    [Display("Team ID", Description = "The team the issue belongs to.")]
    [DataSource(typeof(TeamDataHandler))]
    public string TeamId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Description", Description = "The issue description in Markdown.")]
    public string? Description { get; set; }

    [Display("Project ID")]
    [DataSource(typeof(ProjectDataHandler))]
    public string? ProjectId { get; set; }

    [Display("Parent issue ID", Description = "Create the issue as a sub-issue of this issue.")]
    [DataSource(typeof(IssueDataHandler))]
    public string? ParentIssueId { get; set; }

    [Display("Label IDs")]
    [DataSource(typeof(LabelDataHandler))]
    public IEnumerable<string>? LabelIds { get; set; }

    [Display("Label names", Description = "Names of labels, matched ignoring capitalization. Combined with 'Label IDs'.")]
    public IEnumerable<string>? LabelNames { get; set; }

    [Display("Assignee ID")]
    [DataSource(typeof(UserDataHandler))]
    public string? AssigneeId { get; set; }

    [Display("Due date")]
    public DateTime? DueDate { get; set; }

    [Display("Priority")]
    [StaticDataSource(typeof(PriorityDataHandler))]
    public string? Priority { get; set; }

    [Display("Cycle ID", Description = "A cycle of the selected team.")]
    [DataSource(typeof(CycleDataHandler))]
    public string? CycleId { get; set; }

    [Display("Status ID", Description = "A status of the selected team. The team's default status is used when empty.")]
    [DataSource(typeof(WorkflowStateDataHandler))]
    public string? StatusId { get; set; }

    [Display("Estimate", Description = "The estimated complexity of the issue in points.")]
    public double? Estimate { get; set; }
}
