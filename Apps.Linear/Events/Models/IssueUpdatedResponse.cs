using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Responses;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Events.Models;

public class IssueUpdatedResponse : IssueResponse
{
    public IssueUpdatedResponse()
    {
    }

    public IssueUpdatedResponse(IssueDto issue, List<string> changedProperties) : base(issue)
    {
        ChangedProperties = changedProperties;
    }

    [Display("Changed properties", Description = "The Linear names of the properties changed by this update, for example dueDate or stateId.")]
    public List<string> ChangedProperties { get; set; } = [];
}
