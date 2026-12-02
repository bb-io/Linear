using Apps.Linear.Actions;
using Apps.Linear.Constants;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class IssueActionsTests : TestBase
{
    [TestMethod]
    public async Task SearchIssues_WithoutFilters_ReturnsIssues()
    {
        var actions = new IssueActions(InvocationContext);

        var result = await actions.SearchIssues(new SearchIssuesRequest());

        PrintJsonResult(result);
        Assert.IsTrue(result.Issues.Any());
        Assert.AreEqual(result.Issues.Count, result.TotalCount);
        Assert.AreEqual(result.Issues.Count, result.Issues.Select(x => x.IssueId).Distinct().Count());
    }

    [TestMethod]
    public async Task SearchIssues_ByTeamAndTitle_ReturnsMatchingIssues()
    {
        var actions = new IssueActions(InvocationContext);
        var issue = (await actions.SearchIssues(new SearchIssuesRequest())).Issues.First();
        var titlePart = issue.Title.Split(' ').First().ToUpperInvariant();

        var result = await actions.SearchIssues(new SearchIssuesRequest
        {
            TeamId = issue.TeamId,
            TitleContains = titlePart
        });

        PrintJsonResult(result);
        Assert.IsTrue(result.Issues.Any(x => x.IssueId == issue.IssueId));
        Assert.IsTrue(result.Issues.All(x => x.TeamId == issue.TeamId));
        Assert.IsTrue(result.Issues.All(x => x.Title.Contains(titlePart, StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public async Task SearchIssues_ByStatusPriorityAndCreationDate_ReturnsMatchingIssues()
    {
        var actions = new IssueActions(InvocationContext);
        var issue = (await actions.SearchIssues(new SearchIssuesRequest())).Issues.First();

        var result = await actions.SearchIssues(new SearchIssuesRequest
        {
            StatusIds = [issue.StatusId!],
            Priority = issue.Priority.ToString(),
            CreatedAfter = issue.CreatedAt.AddMinutes(-1),
            CreatedBefore = issue.CreatedAt.AddMinutes(1)
        });

        PrintJsonResult(result);
        Assert.IsTrue(result.Issues.Any(x => x.IssueId == issue.IssueId));
        Assert.IsTrue(result.Issues.All(x => x.StatusId == issue.StatusId && x.Priority == issue.Priority));
    }

    [TestMethod]
    public async Task SearchIssues_CreatedInTheLastHours_ReturnsOnlyRecentIssues()
    {
        var actions = new IssueActions(InvocationContext);

        var result = await actions.SearchIssues(new SearchIssuesRequest { CreatedInLastHours = 1 });

        PrintJsonResult(result);
        Assert.IsTrue(result.Issues.All(x => x.CreatedAt >= DateTime.UtcNow.AddHours(-1).AddMinutes(-1)));
    }

    [TestMethod]
    public async Task SearchIssues_ByLabelsAndAssignee_ReturnsEmptyListWhenNothingMatches()
    {
        var actions = new IssueActions(InvocationContext);
        var labels = await new LabelDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var users = await new UserDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);

        var result = await actions.SearchIssues(new SearchIssuesRequest
        {
            LabelIds = labels.Select(x => x.Value),
            AssigneeId = users.First().Value,
            TitleContains = Guid.NewGuid().ToString()
        });

        PrintJsonResult(result);
        Assert.IsNotNull(result.Issues);
        Assert.AreEqual(0, result.TotalCount);
    }

    [TestMethod]
    public async Task SearchIssues_CreatedAfterLaterThanCreatedBefore_ThrowsMisconfiguration()
    {
        var actions = new IssueActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.SearchIssues(
            new SearchIssuesRequest
            {
                CreatedAfter = DateTime.UtcNow,
                CreatedBefore = DateTime.UtcNow.AddDays(-1)
            }));
    }

    [TestMethod]
    public async Task GetIssue_FirstFoundIssue_ReturnsIssue()
    {
        var actions = new IssueActions(InvocationContext);
        var issue = (await actions.SearchIssues(new SearchIssuesRequest())).Issues.First();

        var result = await actions.GetIssue(new IssueIdentifier { IssueId = issue.IssueId });

        PrintJsonResult(result);
        Assert.AreEqual(issue.IssueId, result.IssueId);
        Assert.IsFalse(string.IsNullOrEmpty(result.Url));
        Assert.IsFalse(string.IsNullOrEmpty(result.StatusName));
        Assert.IsFalse(string.IsNullOrEmpty(result.TeamName));
    }

    [TestMethod]
    public async Task GetIssue_ByIdentifier_ReturnsIssue()
    {
        var actions = new IssueActions(InvocationContext);
        var issue = (await actions.SearchIssues(new SearchIssuesRequest())).Issues.First();

        var result = await actions.GetIssue(new IssueIdentifier { IssueId = issue.Identifier });

        PrintJsonResult(result);
        Assert.AreEqual(issue.IssueId, result.IssueId);
    }

    [TestMethod]
    public async Task GetIssue_UnknownIssue_ThrowsMisconfiguration()
    {
        var actions = new IssueActions(InvocationContext);

        var exception = await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(
            () => actions.GetIssue(new IssueIdentifier { IssueId = "unknown-issue-id" }));

        Console.WriteLine(exception.Message);
    }

    [TestMethod]
    public async Task UpdateIssue_WithoutChanges_ThrowsMisconfiguration()
    {
        var actions = new IssueActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.UpdateIssue(
            new IssueIdentifier { IssueId = "issue-1" },
            new UpdateIssueRequest()));
    }

    [TestMethod]
    public async Task UpdateIssue_FieldWithValueAndClear_ThrowsMisconfiguration()
    {
        var actions = new IssueActions(InvocationContext);

        var exception = await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.UpdateIssue(
            new IssueIdentifier { IssueId = "issue-1" },
            new UpdateIssueRequest
            {
                AssigneeId = "user-1",
                FieldsToClear = [ClearableIssueFields.Assignee]
            }));

        Console.WriteLine(exception.Message);
    }

    [TestMethod]
    [Ignore("Creates real data. Run manually against a disposable test workspace.")]
    public async Task CreateIssue_WithOptionalFields_ReturnsCreatedIssue()
    {
        var actions = new IssueActions(InvocationContext);
        var teams = await new TeamDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var labels = await new LabelDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);

        var result = await actions.CreateIssue(new CreateIssueRequest
        {
            TeamId = teams.First().Value,
            Title = "Blackbird test issue",
            Description = "Created by the **Blackbird** Linear app tests.",
            LabelIds = [labels.First().Value],
            DueDate = DateTime.UtcNow.AddDays(7),
            Priority = "3"
        });

        PrintJsonResult(result);
        Assert.AreEqual("Blackbird test issue", result.Title);
        Assert.AreEqual(3, result.Priority);
        Assert.IsTrue(result.LabelIds.Any());
    }

    [TestMethod]
    [Ignore("Changes real data. Run manually against a disposable test workspace.")]
    public async Task UpdateIssue_ChangeAndClearFields_ReturnsUpdatedIssue()
    {
        var actions = new IssueActions(InvocationContext);
        var issue = (await actions.SearchIssues(new SearchIssuesRequest { TitleContains = "Blackbird test issue" })).Issues.First();

        var result = await actions.UpdateIssue(new IssueIdentifier { IssueId = issue.IssueId }, new UpdateIssueRequest
        {
            Title = "Blackbird test issue updated",
            FieldsToClear = [ClearableIssueFields.DueDate, ClearableIssueFields.Priority, ClearableIssueFields.Description]
        });

        PrintJsonResult(result);
        Assert.AreEqual("Blackbird test issue updated", result.Title);
        Assert.IsNull(result.DueDate);
        Assert.AreEqual(0, result.Priority);
    }
}
