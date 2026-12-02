using System.Net;
using Apps.Linear.Constants;
using Apps.Linear.Events.Handlers;
using Apps.Linear.Events.Models;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Responses;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Webhooks;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Apps.Linear.Events;

[WebhookList("Issues")]
public class IssueWebhookList(InvocationContext invocationContext) : Invocable(invocationContext)
{
    private const string IssueType = "Issue";
    private const string CreateAction = "create";
    private const string UpdateAction = "update";
    private const string StatusProperty = "stateId";
    private const string UpdatedAtProperty = "updatedAt";

    private const string GetWorkflowStateQuery = """
        query($id: String!) {
            result: workflowState(id: $id) { id name }
        }
        """;

    [Webhook("On issue created", typeof(IssueWebhookHandler), Description = "Triggered when an issue is created, optionally only in a team or project or with specific labels.")]
    public async Task<WebhookResponse<IssueResponse>> OnIssueCreated(WebhookRequest webhookRequest,
        [WebhookParameter(true)] WebhookTeamInput team,
        [WebhookParameter] IssueCreatedFilters filters)
    {
        var payload = DeserializePayload(webhookRequest);

        if (!IsIssueAction(payload, CreateAction, out var data)
            || !MatchesId(team.TeamId, data.TeamId)
            || !MatchesId(filters.ProjectId, data.ProjectId)
            || !MatchesAnyLabel(filters.LabelIds, data.LabelIds))
            return Preflight<IssueResponse>();

        var issue = await GetIssue(data.Id);

        return Fire(new IssueResponse(issue));
    }

    [Webhook("On issue updated", typeof(IssueWebhookHandler), Description = "Triggered when an issue is updated, optionally only for a team, project or issue, or when specific properties such as the due date change.")]
    public async Task<WebhookResponse<IssueUpdatedResponse>> OnIssueUpdated(WebhookRequest webhookRequest,
        [WebhookParameter(true)] WebhookTeamInput team,
        [WebhookParameter] IssueUpdatedFilters filters)
    {
        var payload = DeserializePayload(webhookRequest);

        if (!IsIssueAction(payload, UpdateAction, out var data)
            || !MatchesId(team.TeamId, data.TeamId)
            || !MatchesId(filters.ProjectId, data.ProjectId)
            || !MatchesId(filters.IssueId, data.Id))
            return Preflight<IssueUpdatedResponse>();

        var changedProperties = GetChangedProperties(payload);
        var requiredProperties = filters.ChangedProperties?.Where(x => !string.IsNullOrWhiteSpace(x)).ToList();

        if (changedProperties.Count == 0
            || requiredProperties is { Count: > 0 } && !requiredProperties.Intersect(changedProperties).Any())
            return Preflight<IssueUpdatedResponse>();

        var issue = await GetIssue(data.Id);

        return Fire(new IssueUpdatedResponse(issue, changedProperties));
    }

    [Webhook("On issue status changed", typeof(IssueWebhookHandler), Description = "Triggered when an issue moves to another status, optionally only from or to specific statuses, in a team or project or with specific labels.")]
    public async Task<WebhookResponse<IssueStatusChangedResponse>> OnIssueStatusChanged(WebhookRequest webhookRequest,
        [WebhookParameter(true)] WebhookTeamInput team,
        [WebhookParameter] IssueStatusChangedFilters filters)
    {
        var payload = DeserializePayload(webhookRequest);

        if (!IsIssueAction(payload, UpdateAction, out var data)
            || !MatchesId(team.TeamId, data.TeamId)
            || !MatchesId(filters.ProjectId, data.ProjectId)
            || !MatchesAnyLabel(filters.LabelIds, data.LabelIds))
            return Preflight<IssueStatusChangedResponse>();

        var previousStatusToken = payload.UpdatedFrom?[StatusProperty];
        if (previousStatusToken is null)
            return Preflight<IssueStatusChangedResponse>();

        var previousStatusId = previousStatusToken.Type == JTokenType.Null
            ? null
            : previousStatusToken.ToString();

        if (!MatchesAnyId(filters.PreviousStatusIds, previousStatusId)
            || !MatchesAnyId(filters.NewStatusIds, data.StateId))
            return Preflight<IssueStatusChangedResponse>();

        var issue = await GetIssue(data.Id);
        var previousStatus = string.IsNullOrWhiteSpace(previousStatusId)
            ? null
            : await Client.ExecuteGraphQl<WorkflowStateDto>(GetWorkflowStateQuery, new { id = previousStatusId });

        return Fire(new IssueStatusChangedResponse(issue, previousStatus));
    }

    private static IssueWebhookPayloadDto DeserializePayload(WebhookRequest webhookRequest)
    {
        return JsonConvert.DeserializeObject<IssueWebhookPayloadDto>(webhookRequest.Body.ToString()!)
            ?? throw new InvalidCastException(nameof(webhookRequest.Body));
    }

    private static bool IsIssueAction(IssueWebhookPayloadDto payload, string action, out IssueWebhookDataDto data)
    {
        data = payload.Data ?? new IssueWebhookDataDto();

        return payload.Type == IssueType
            && payload.Action == action
            && !string.IsNullOrWhiteSpace(data.Id);
    }

    private static List<string> GetChangedProperties(IssueWebhookPayloadDto payload)
    {
        return payload.UpdatedFrom?
            .Properties()
            .Select(x => x.Name)
            .Where(x => x != UpdatedAtProperty)
            .ToList() ?? [];
    }

    private static bool MatchesId(string? expectedId, string? actualId)
    {
        return string.IsNullOrWhiteSpace(expectedId) || expectedId.Trim() == actualId;
    }

    private static bool MatchesAnyId(IEnumerable<string>? expectedIds, string? actualId)
    {
        var ids = expectedIds?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();

        return ids is not { Count: > 0 } || actualId is not null && ids.Contains(actualId);
    }

    private static bool MatchesAnyLabel(IEnumerable<string>? expectedLabelIds, List<string> actualLabelIds)
    {
        var ids = expectedLabelIds?.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()).ToList();

        return ids is not { Count: > 0 } || ids.Intersect(actualLabelIds).Any();
    }

    private Task<IssueDto> GetIssue(string issueId)
    {
        return Client.ExecuteGraphQl<IssueDto>(GraphQlOperations.GetIssue, new { id = issueId });
    }

    private static WebhookResponse<T> Fire<T>(T result) where T : class
    {
        return new()
        {
            HttpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK),
            Result = result
        };
    }

    private static WebhookResponse<T> Preflight<T>() where T : class
    {
        return new()
        {
            HttpResponseMessage = new HttpResponseMessage(HttpStatusCode.OK),
            Result = null,
            ReceivedWebhookRequestType = WebhookRequestType.Preflight
        };
    }
}
