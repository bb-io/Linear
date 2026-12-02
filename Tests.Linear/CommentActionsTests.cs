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
public class CommentActionsTests : TestBase
{
    [TestMethod]
    public async Task SearchComments_OnFirstIssue_ReturnsCommentsOfThatIssue()
    {
        var actions = new CommentActions(InvocationContext);
        var issue = await GetFirstIssue();

        var result = await actions.SearchComments(new IssueIdentifier { IssueId = issue.Value }, new SearchCommentsRequest());

        PrintJsonResult(result);
        Assert.IsNotNull(result.Comments);
        Assert.IsTrue(result.Comments.All(x => x.IssueId == issue.Value));
    }

    [TestMethod]
    public async Task SearchComments_LatestMatchingComment_ReturnsAtMostOneComment()
    {
        var actions = new CommentActions(InvocationContext);
        var issue = await GetFirstIssue();
        var users = await new UserDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);

        var result = await actions.SearchComments(new IssueIdentifier { IssueId = issue.Value }, new SearchCommentsRequest
        {
            TextContains = "a",
            AuthorId = users.First().Value,
            CreatedAfter = DateTime.UtcNow.AddYears(-1),
            CreatedBefore = DateTime.UtcNow,
            SortOrder = SortOrders.NewestFirst,
            Limit = 1
        });

        PrintJsonResult(result);
        Assert.IsTrue(result.Comments.Count <= 1);
    }

    [TestMethod]
    public async Task SearchComments_ZeroLimit_ThrowsMisconfiguration()
    {
        var actions = new CommentActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.SearchComments(
            new IssueIdentifier { IssueId = "issue-1" },
            new SearchCommentsRequest { Limit = 0 }));
    }

    [TestMethod]
    public async Task GetComment_FirstFoundComment_ReturnsComment()
    {
        var actions = new CommentActions(InvocationContext);
        var comments = await new CommentDataHandler(InvocationContext, new CommentIdentifier())
            .GetDataAsync(new DataSourceContext(), CancellationToken.None);

        if (!comments.Any())
            Assert.Inconclusive("The workspace has no comments to read.");

        var commentId = comments.First().Value;

        var result = await actions.GetComment(new CommentIdentifier { CommentId = commentId });

        PrintJsonResult(result);
        Assert.AreEqual(commentId, result.CommentId);
        Assert.IsFalse(string.IsNullOrEmpty(result.IssueId));
    }

    [TestMethod]
    public async Task GetComment_UnknownComment_ThrowsMisconfiguration()
    {
        var actions = new CommentActions(InvocationContext);

        var exception = await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(
            () => actions.GetComment(new CommentIdentifier { CommentId = Guid.Empty.ToString() }));

        Console.WriteLine(exception.Message);
    }

    private async Task<DataSourceItem> GetFirstIssue()
    {
        var issues = await new IssueDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);

        return issues.First();
    }
}
