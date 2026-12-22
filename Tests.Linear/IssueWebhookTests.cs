using Apps.Linear.Actions;
using Apps.Linear.Events;
using Apps.Linear.Events.Handlers;
using Apps.Linear.Events.Models;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Apps.Linear.Models.Responses;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Webhooks;
using Newtonsoft.Json;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class IssueWebhookTests : TestBase
{
    [TestMethod]
    public async Task IssueWebhookHandler_SubscribeValidateUnsubscribe_ManagesWebhook()
    {
        var teams = await new TeamDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var handler = new IssueWebhookHandler(InvocationContext, new WebhookTeamInput { TeamId = teams.First().Value });
        var values = new Dictionary<string, string>
        {
            ["payloadUrl"] = $"https://example.com/blackbird-linear-test/{Guid.NewGuid()}"
        };

        await handler.SubscribeAsync(Creds, values);

        try
        {
            var validation = await handler.ValidateSubscription(Creds, values);
            Console.WriteLine(validation.Message);
            Assert.IsTrue(validation.IsValid);
        }
        finally
        {
            await handler.UnsubscribeAsync(Creds, values);
        }

        var afterUnsubscribe = await handler.ValidateSubscription(Creds, values);
        Console.WriteLine(afterUnsubscribe.Message);
        Assert.IsFalse(afterUnsubscribe.IsValid);
    }

    [TestMethod]
    public async Task IssueWebhookHandler_SubscribeForAllPublicTeams_ManagesWebhook()
    {
        var handler = new IssueWebhookHandler(InvocationContext, new WebhookTeamInput());
        var values = new Dictionary<string, string>
        {
            ["payloadUrl"] = $"https://example.com/blackbird-linear-test/{Guid.NewGuid()}"
        };

        await handler.SubscribeAsync(Creds, values);
        var validation = await handler.ValidateSubscription(Creds, values);
        await handler.UnsubscribeAsync(Creds, values);

        Assert.IsTrue(validation.IsValid);
    }

    [TestMethod]
    public async Task OnIssueCreated_MatchingPayload_ReturnsIssue()
    {
        var webhooks = new IssueWebhookList(InvocationContext);
        var issue = await CreateTestIssue();

        var response = await webhooks.OnIssueCreated(CreateRequest("create", issue), new WebhookTeamInput { TeamId = issue.TeamId },
            new IssueCreatedFilters());

        PrintJsonResult(response.Result);
        Assert.AreEqual(issue.IssueId, response.Result?.IssueId);
        Assert.AreNotEqual(WebhookRequestType.Preflight, response.ReceivedWebhookRequestType);
    }

    [TestMethod]
    public async Task OnIssueCreated_OtherProjectOrLabel_ReturnsPreflight()
    {
        var webhooks = new IssueWebhookList(InvocationContext);
        var issue = await CreateTestIssue();

        var otherProject = await webhooks.OnIssueCreated(CreateRequest("create", issue), new WebhookTeamInput(),
            new IssueCreatedFilters { ProjectId = Guid.NewGuid().ToString() });
        var otherLabel = await webhooks.OnIssueCreated(CreateRequest("create", issue), new WebhookTeamInput(),
            new IssueCreatedFilters { LabelIds = [Guid.NewGuid().ToString()] });
        var updateAction = await webhooks.OnIssueCreated(CreateRequest("update", issue), new WebhookTeamInput(),
            new IssueCreatedFilters());

        AssertPreflight(otherProject);
        AssertPreflight(otherLabel);
        AssertPreflight(updateAction);
    }

    [TestMethod]
    public async Task OnIssueUpdated_DueDateChanged_ReturnsChangedProperties()
    {
        var webhooks = new IssueWebhookList(InvocationContext);
        var issue = await CreateTestIssue();
        var updatedFrom = new Dictionary<string, object?> { ["dueDate"] = null, ["updatedAt"] = DateTime.UtcNow };

        var response = await webhooks.OnIssueUpdated(CreateRequest("update", issue, updatedFrom),
            new WebhookTeamInput(),
            new IssueUpdatedFilters { IssueId = issue.IssueId, ChangedProperties = ["dueDate", "stateId"] });

        PrintJsonResult(response.Result);
        Assert.AreEqual(issue.IssueId, response.Result?.IssueId);
        CollectionAssert.AreEqual(new[] { "dueDate" }, response.Result?.ChangedProperties);
    }

    [TestMethod]
    public async Task OnIssueUpdated_OtherPropertyChanged_ReturnsPreflight()
    {
        var webhooks = new IssueWebhookList(InvocationContext);
        var issue = await CreateTestIssue();
        var updatedFrom = new Dictionary<string, object?> { ["title"] = "Old title" };

        var response = await webhooks.OnIssueUpdated(CreateRequest("update", issue, updatedFrom),
            new WebhookTeamInput(), new IssueUpdatedFilters { ChangedProperties = ["dueDate"] });

        AssertPreflight(response);
    }

    [TestMethod]
    public async Task OnIssueStatusChanged_FromPreviousStatus_ReturnsPreviousAndNewStatus()
    {
        var webhooks = new IssueWebhookList(InvocationContext);
        var issue = await CreateTestIssue();
        var statuses = await new WorkflowStateDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var previousStatus = statuses.First(x => x.Value != issue.StatusId);
        var updatedFrom = new Dictionary<string, object?> { ["stateId"] = previousStatus.Value };

        var response = await webhooks.OnIssueStatusChanged(CreateRequest("update", issue, updatedFrom),
            new WebhookTeamInput { TeamId = issue.TeamId },
            new IssueStatusChangedFilters
            {
                PreviousStatusIds = [previousStatus.Value],
                NewStatusIds = [issue.StatusId!]
            });

        PrintJsonResult(response.Result);
        Assert.AreEqual(issue.IssueId, response.Result?.IssueId);
        Assert.AreEqual(previousStatus.Value, response.Result?.PreviousStatusId);
        Assert.IsTrue(previousStatus.DisplayName.StartsWith(response.Result!.PreviousStatusName!));
        Assert.AreEqual(issue.StatusId, response.Result.StatusId);
    }

    [TestMethod]
    public async Task OnIssueStatusChanged_WithActor_ReturnsChangedByUser()
    {
        var webhooks = new IssueWebhookList(InvocationContext);
        var issue = await CreateTestIssue();
        var updatedFrom = new Dictionary<string, object?> { ["stateId"] = Guid.NewGuid().ToString() };
        var actor = new { id = "user-id", type = "user", name = "Test User", email = "test@example.com", url = "https://linear.app/profiles/test" };

        var response = await webhooks.OnIssueStatusChanged(CreateRequest("update", issue, updatedFrom, actor),
            new WebhookTeamInput(), new IssueStatusChangedFilters());

        PrintJsonResult(response.Result);
        Assert.AreEqual("user-id", response.Result?.ChangedById);
        Assert.AreEqual("user", response.Result?.ChangedByType);
        Assert.AreEqual("Test User", response.Result?.ChangedByName);
        Assert.AreEqual("test@example.com", response.Result?.ChangedByEmail);
    }

    [TestMethod]
    public async Task OnIssueStatusChanged_NullOrIncompleteActor_DoesNotThrow()
    {
        var webhooks = new IssueWebhookList(InvocationContext);
        var issue = await CreateTestIssue();
        var updatedFrom = new Dictionary<string, object?> { ["stateId"] = Guid.NewGuid().ToString() };

        var noActor = await webhooks.OnIssueStatusChanged(CreateRequest("update", issue, updatedFrom, null),
            new WebhookTeamInput(), new IssueStatusChangedFilters());
        var integrationActor = await webhooks.OnIssueStatusChanged(
            CreateRequest("update", issue, updatedFrom, new { id = "integration-id", type = "integration" }),
            new WebhookTeamInput(), new IssueStatusChangedFilters());

        Assert.IsNotNull(noActor.Result);
        Assert.IsNull(noActor.Result.ChangedById);
        Assert.IsNull(noActor.Result.ChangedByEmail);
        Assert.AreEqual("integration-id", integrationActor.Result?.ChangedById);
        Assert.IsNull(integrationActor.Result?.ChangedByName);
        Assert.IsNull(integrationActor.Result?.ChangedByEmail);
    }

    [TestMethod]
    public async Task OnIssueStatusChanged_StatusNotChangedOrOtherNewStatus_ReturnsPreflight()
    {
        var webhooks = new IssueWebhookList(InvocationContext);
        var issue = await CreateTestIssue();
        var titleOnly = new Dictionary<string, object?> { ["title"] = "Old title" };
        var statusChange = new Dictionary<string, object?> { ["stateId"] = Guid.NewGuid().ToString() };

        var notChanged = await webhooks.OnIssueStatusChanged(CreateRequest("update", issue, titleOnly),
            new WebhookTeamInput(), new IssueStatusChangedFilters());
        var otherNewStatus = await webhooks.OnIssueStatusChanged(CreateRequest("update", issue, statusChange),
            new WebhookTeamInput(), new IssueStatusChangedFilters { NewStatusIds = [Guid.NewGuid().ToString()] });

        AssertPreflight(notChanged);
        AssertPreflight(otherNewStatus);
    }

    private static WebhookRequest CreateRequest(string action, IssueResponse issue,
        Dictionary<string, object?>? updatedFrom = null, object? actor = null)
    {
        var payload = new
        {
            action,
            type = "Issue",
            actor,
            data = new
            {
                id = issue.IssueId,
                identifier = issue.Identifier,
                teamId = issue.TeamId,
                projectId = issue.ProjectId,
                stateId = issue.StatusId,
                labelIds = issue.LabelIds
            },
            updatedFrom,
            url = issue.Url,
            createdAt = DateTime.UtcNow
        };

        return new WebhookRequest { Body = JsonConvert.SerializeObject(payload) };
    }

    private static void AssertPreflight<T>(WebhookResponse<T> response) where T : class
    {
        Assert.IsNull(response.Result);
        Assert.AreEqual(WebhookRequestType.Preflight, response.ReceivedWebhookRequestType);
    }
}
