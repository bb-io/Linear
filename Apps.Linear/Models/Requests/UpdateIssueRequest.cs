using Apps.Linear.Handlers;
using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class UpdateIssueRequest
{
    [Display("Status ID", Description = "A status of the issue's team.")]
    [DataSource(typeof(WorkflowStateDataHandler))]
    public string? StatusId { get; set; }

    [Display("Assignee ID")]
    [DataSource(typeof(UserDataHandler))]
    public string? AssigneeId { get; set; }

    [Display("Due date")]
    public DateTime? DueDate { get; set; }

    [Display("Title")]
    public string? Title { get; set; }

    [Display("Description", Description = "The new issue description in Markdown. Replaces the current description.")]
    public string? Description { get; set; }

    [Display("Priority")]
    [StaticDataSource(typeof(PriorityDataHandler))]
    public string? Priority { get; set; }

    [Display("Parent issue ID")]
    [DataSource(typeof(IssueDataHandler))]
    public string? ParentIssueId { get; set; }

    [Display("Project ID")]
    [DataSource(typeof(ProjectDataHandler))]
    public string? ProjectId { get; set; }

    [Display("Cycle ID", Description = "A cycle of the issue's team.")]
    [DataSource(typeof(CycleDataHandler))]
    public string? CycleId { get; set; }

    [Display("Estimate", Description = "The estimated complexity of the issue in points.")]
    public double? Estimate { get; set; }

    [Display("Fields to clear", Description = "Remove the current value of these fields from the issue.")]
    [StaticDataSource(typeof(ClearableIssueFieldDataHandler))]
    public IEnumerable<string>? FieldsToClear { get; set; }
}
