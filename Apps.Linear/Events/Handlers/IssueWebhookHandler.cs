using Apps.Linear.Api;
using Apps.Linear.Events.Models;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Invocation;
using Blackbird.Applications.Sdk.Common.Webhooks;

namespace Apps.Linear.Events.Handlers;

public class IssueWebhookHandler(InvocationContext invocationContext, [WebhookParameter(true)] WebhookTeamInput input)
    : BaseInvocable(invocationContext), IWebhookEventHandler, IAsyncValidatableWebhookEventHandler
{
    private const string PayloadUrlKey = "payloadUrl";
    private const string IssueResourceType = "Issue";
    private const string WebhookLabel = "Blackbird";

    private const string CreateWebhookMutation = """
        mutation($input: WebhookCreateInput!) {
            result: webhookCreate(input: $input) { success webhook { id url enabled } }
        }
        """;

    private const string DeleteWebhookMutation = """
        mutation($id: String!) {
            result: webhookDelete(id: $id) { success }
        }
        """;

    private const string WebhooksQuery = """
        query($first: Int, $after: String) {
            result: webhooks(first: $first, after: $after) {
                nodes { id url enabled }
                pageInfo { hasNextPage endCursor }
            }
        }
        """;

    public async Task SubscribeAsync(IEnumerable<AuthenticationCredentialsProvider> authenticationCredentialsProvider,
        Dictionary<string, string> values)
    {
        var client = new LinearClient(authenticationCredentialsProvider);

        var webhookInput = new Dictionary<string, object?>
        {
            ["url"] = values[PayloadUrlKey],
            ["resourceTypes"] = new[] { IssueResourceType },
            ["label"] = WebhookLabel,
            ["enabled"] = true
        };

        if (string.IsNullOrWhiteSpace(input.TeamId))
            webhookInput["allPublicTeams"] = true;
        else
            webhookInput["teamId"] = input.TeamId.Trim();

        await client.ExecuteMutation<WebhookPayloadDto>(CreateWebhookMutation, new { input = webhookInput },
            "create the webhook");
    }

    public async Task UnsubscribeAsync(IEnumerable<AuthenticationCredentialsProvider> authenticationCredentialsProvider,
        Dictionary<string, string> values)
    {
        var client = new LinearClient(authenticationCredentialsProvider);
        var webhook = await FindWebhook(client, values[PayloadUrlKey]);

        if (webhook is null)
            return;

        await client.ExecuteMutation<MutationPayloadDto>(DeleteWebhookMutation, new { id = webhook.Id },
            "delete the webhook");
    }

    public async Task<WebhookSubscriptionValidationResponse> ValidateSubscription(
        IEnumerable<AuthenticationCredentialsProvider> authenticationCredentialsProvider,
        Dictionary<string, string> values)
    {
        try
        {
            var client = new LinearClient(authenticationCredentialsProvider);
            var webhook = await FindWebhook(client, values[PayloadUrlKey]);

            if (webhook is null)
                return new()
                {
                    IsValid = false,
                    Message = "The Linear webhook of this event no longer exists. Please republish the bird to subscribe again."
                };

            if (!webhook.Enabled)
                return new()
                {
                    IsValid = false,
                    Message = "The Linear webhook of this event is disabled. Please enable it in Linear or republish the bird."
                };

            return new() { IsValid = true };
        }
        catch (Exception exception)
        {
            return new() { IsValid = false, Message = exception.Message };
        }
    }

    private static async Task<WebhookDto?> FindWebhook(LinearClient client, string payloadUrl)
    {
        var webhooks = await client.Paginate<WebhookDto>(WebhooksQuery, new Dictionary<string, object?>());

        return webhooks.FirstOrDefault(x => x.Url == payloadUrl);
    }
}
