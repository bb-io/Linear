using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Events.Models;

public class ProjectIssueStatusResult
{
    [Display("Project ID")]
    public string ProjectId { get; set; } = string.Empty;
}

public class ProjectIssueStatusMemory
{
    public bool WasComplete { get; set; }
}
