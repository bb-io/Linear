using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Responses;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Events.Models;

public class IssueStatusChangedResponse : IssueResponse
{
    public IssueStatusChangedResponse()
    {
    }

    public IssueStatusChangedResponse(IssueDto issue, WorkflowStateDto? previousStatus, IssueWebhookActorDto? actor) : base(issue)
    {
        PreviousStatusId = previousStatus?.Id;
        PreviousStatusName = previousStatus?.Name;
        ChangedByType = actor?.Type;
        ChangedById = actor?.Id;
        ChangedByName = actor?.Name;
        ChangedByEmail = actor?.Email;
    }

    [Display("Changed by type", Description = "Who changed the status, for example user, OAuth client or integration. Empty when the actor is unknown, for example because it was deleted.")]
    public string? ChangedByType { get; set; }

    [Display("Changed by ID")]
    public string? ChangedById { get; set; }

    [Display("Changed by name")]
    public string? ChangedByName { get; set; }

    [Display("Changed by email")]
    public string? ChangedByEmail { get; set; }

    [Display("Previous status ID")]
    public string? PreviousStatusId { get; set; }

    [Display("Previous status name")]
    public string? PreviousStatusName { get; set; }
}
