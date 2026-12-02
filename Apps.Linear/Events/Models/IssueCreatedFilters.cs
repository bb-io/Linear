using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Events.Models;

public class IssueCreatedFilters
{
    [Display("Project ID")]
    [DataSource(typeof(ProjectDataHandler))]
    public string? ProjectId { get; set; }

    [Display("Label IDs", Description = "Only trigger when the issue has at least one of these labels.")]
    [DataSource(typeof(LabelDataHandler))]
    public IEnumerable<string>? LabelIds { get; set; }
}
