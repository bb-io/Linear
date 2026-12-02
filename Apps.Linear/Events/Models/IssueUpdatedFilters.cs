using Apps.Linear.Handlers;
using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Events.Models;

public class IssueUpdatedFilters
{
    [Display("Project ID")]
    [DataSource(typeof(ProjectDataHandler))]
    public string? ProjectId { get; set; }

    [Display("Issue ID", Description = "Only trigger for this issue.")]
    [DataSource(typeof(IssueDataHandler))]
    public string? IssueId { get; set; }

    [Display("Changed properties", Description = "Only trigger when at least one of these properties changed, for example the due date.")]
    [StaticDataSource(typeof(IssuePropertyDataHandler))]
    public IEnumerable<string>? ChangedProperties { get; set; }
}
