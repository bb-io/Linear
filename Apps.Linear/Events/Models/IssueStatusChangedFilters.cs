using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Events.Models;

public class IssueStatusChangedFilters
{
    [Display("Project ID")]
    [DataSource(typeof(ProjectDataHandler))]
    public string? ProjectId { get; set; }

    [Display("Previous status IDs", Description = "Only trigger when the issue moves out of one of these statuses.")]
    [DataSource(typeof(WorkflowStateDataHandler))]
    public IEnumerable<string>? PreviousStatusIds { get; set; }

    [Display("New status IDs", Description = "Only trigger when the issue moves into one of these statuses.")]
    [DataSource(typeof(WorkflowStateDataHandler))]
    public IEnumerable<string>? NewStatusIds { get; set; }

    [Display("Label IDs", Description = "Only trigger when the issue has at least one of these labels.")]
    [DataSource(typeof(LabelDataHandler))]
    public IEnumerable<string>? LabelIds { get; set; }
}
