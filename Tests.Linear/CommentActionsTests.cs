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
        var issue = await CreateTestIssue();
        await actions.CreateComment(new IssueIdentifier { IssueId = issue.IssueId },
            new CommentBodyRequest { Body = "Comment to read" });
        var comments = await new CommentDataHandler(InvocationContext, new CommentIdentifier { IssueId = issue.IssueId })
            .GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var commentId = comments.Single().Value;

        var result = await actions.GetComment(new CommentIdentifier { CommentId = commentId });

        PrintJsonResult(result);
        Assert.AreEqual(commentId, result.CommentId);
        Assert.AreEqual(issue.IssueId, result.IssueId);
        Assert.AreEqual("Comment to read", result.Body);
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

    [TestMethod]
    public async Task CreateUpdateDeleteComment_OnTestIssue_ManagesComment()
    {
        var actions = new CommentActions(InvocationContext);
        var issue = await CreateTestIssue();

        var created = await actions.CreateComment(new IssueIdentifier { IssueId = issue.IssueId },
            new CommentBodyRequest { Body = "Created by **Blackbird** tests." });

        PrintJsonResult(created);
        Assert.AreEqual(issue.IssueId, created.IssueId);
        Assert.AreEqual("Created by **Blackbird** tests.", created.Body);

        var updated = await actions.UpdateComment(new CommentIdentifier { CommentId = created.CommentId },
            new CommentBodyRequest { Body = "Updated by *Blackbird* tests." });

        PrintJsonResult(updated);
        Assert.AreEqual(created.CommentId, updated.CommentId);
        Assert.AreEqual("Updated by *Blackbird* tests.", updated.Body);

        await actions.DeleteComment(new CommentIdentifier { CommentId = created.CommentId });

        var remaining = await actions.SearchComments(new IssueIdentifier { IssueId = issue.IssueId },
            new SearchCommentsRequest());
        Assert.IsFalse(remaining.Comments.Any(x => x.CommentId == created.CommentId));
    }

    [TestMethod]
    public async Task SearchComments_InlineCommentOnDescription_IsReturnedWithIssue()
    {
        var actions = new CommentActions(InvocationContext);
        var issue = await CreateTestIssue();
        var inlineCommentId = await CreateInlineDescriptionComment(issue.IssueId, "Inline note from tests");

        var byId = await actions.SearchComments(new IssueIdentifier { IssueId = issue.IssueId },
            new SearchCommentsRequest { TextContains = "inline note" });
        var byIdentifier = await actions.SearchComments(new IssueIdentifier { IssueId = issue.Identifier },
            new SearchCommentsRequest());
        var pickerItems = await new CommentDataHandler(InvocationContext, new CommentIdentifier { IssueId = issue.IssueId })
            .GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintJsonResult(byId);
        var comment = byId.Comments.Single();
        Assert.AreEqual(inlineCommentId, comment.CommentId);
        Assert.AreEqual(issue.IssueId, comment.IssueId);
        Assert.AreEqual(issue.Identifier, comment.IssueIdentifier);
        Assert.AreEqual(inlineCommentId, byIdentifier.Comments.Single().CommentId);
        Assert.IsTrue(pickerItems.Single().DisplayName.StartsWith($"{issue.Identifier}: "));
    }

    [TestMethod]
    public async Task CreateComment_EmptyBody_ThrowsMisconfiguration()
    {
        var actions = new CommentActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.CreateComment(
            new IssueIdentifier { IssueId = "issue-1" }, new CommentBodyRequest { Body = " " }));
    }

    [TestMethod]
    public async Task DeleteComment_UnknownComment_ThrowsMisconfiguration()
    {
        var actions = new CommentActions(InvocationContext);

        var exception = await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(
            () => actions.DeleteComment(new CommentIdentifier { CommentId = Guid.NewGuid().ToString() }));

        Console.WriteLine(exception.Message);
    }
}
