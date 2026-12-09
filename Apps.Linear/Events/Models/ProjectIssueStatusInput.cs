using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Events.Models;

public class ProjectIssueStatusInput
{
    [Display("Statuses")]
    [DataSource(typeof(WorkflowStateDataHandler))]
    public IEnumerable<string> StatusIds { get; set; } = [];
}
