using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Responses;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Events.Models;

public class IssueStatusChangedResponse : IssueResponse
{
    public IssueStatusChangedResponse()
    {
    }

    public IssueStatusChangedResponse(IssueDto issue, WorkflowStateDto? previousStatus) : base(issue)
    {
        PreviousStatusId = previousStatus?.Id;
        PreviousStatusName = previousStatus?.Name;
    }

    [Display("Previous status ID")]
    public string? PreviousStatusId { get; set; }

    [Display("Previous status name")]
    public string? PreviousStatusName { get; set; }
}
