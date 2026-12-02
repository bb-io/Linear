using Apps.Linear.Actions;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Files;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class AttachmentActionsTests : TestBase
{
    [TestMethod]
    public async Task AddLinkToIssue_ThenSearchByTitleAndUrl_ReturnsLink()
    {
        var actions = new AttachmentActions(InvocationContext, FileManager);
        var issue = await CreateTestIssue();
        var issueIdentifier = new IssueIdentifier { IssueId = issue.IssueId };

        var link = await actions.AddLinkToIssue(issueIdentifier, new AddLinkRequest
        {
            Url = "https://www.blackbird.io/",
            Title = "Blackbird website",
            Description = "Added by tests"
        });

        PrintJsonResult(link);
        Assert.AreEqual("Blackbird website", link.Title);
        Assert.AreEqual("Added by tests", link.Description);
        Assert.AreEqual(issue.IssueId, link.IssueId);

        var byTitle = await actions.SearchIssueAttachments(issueIdentifier,
            new SearchAttachmentsRequest { TitleContains = "BLACKBIRD" });
        var byUrl = await actions.SearchIssueAttachments(issueIdentifier,
            new SearchAttachmentsRequest { UrlContains = "blackbird.io" });
        var noMatch = await actions.SearchIssueAttachments(issueIdentifier,
            new SearchAttachmentsRequest { TitleContains = Guid.NewGuid().ToString() });

        PrintJsonResult(byTitle);
        Assert.IsTrue(byTitle.Attachments.Any(x => x.AttachmentId == link.AttachmentId));
        Assert.IsTrue(byUrl.Attachments.Any(x => x.AttachmentId == link.AttachmentId));
        Assert.AreEqual(0, noMatch.TotalCount);
    }

    [TestMethod]
    public async Task AddLinkToIssue_RelativeUrl_ThrowsMisconfiguration()
    {
        var actions = new AttachmentActions(InvocationContext, FileManager);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.AddLinkToIssue(
            new IssueIdentifier { IssueId = "issue-1" },
            new AddLinkRequest { Url = "docs/page", Title = "Docs" }));
    }

    [TestMethod]
    public async Task UploadFilesToIssue_TextFile_AttachesFile()
    {
        var actions = new AttachmentActions(InvocationContext, FileManager);
        var issue = await CreateTestIssue();
        var issueIdentifier = new IssueIdentifier { IssueId = issue.IssueId };

        var result = await actions.UploadFilesToIssue(issueIdentifier, new UploadFilesRequest
        {
            Files = [new FileReference { Name = "linear-upload-test.txt", ContentType = "text/plain" }]
        });

        PrintJsonResult(result);
        var file = result.Files.Single();
        Assert.AreEqual("linear-upload-test.txt", file.FileName);
        Assert.IsTrue(file.Size > 0);
        Assert.IsTrue(file.Url.StartsWith("https://"));
        CollectionAssert.AreEqual(new[] { file.Url }, result.FileUrls);

        var attachments = await actions.SearchIssueAttachments(issueIdentifier, new SearchAttachmentsRequest());
        Assert.IsTrue(attachments.Attachments.Any(x => x.AttachmentId == file.AttachmentId && x.Url == file.Url));
    }

    [TestMethod]
    public async Task UploadFilesToIssue_NoFiles_ThrowsMisconfiguration()
    {
        var actions = new AttachmentActions(InvocationContext, FileManager);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.UploadFilesToIssue(
            new IssueIdentifier { IssueId = "issue-1" }, new UploadFilesRequest()));
    }
}
