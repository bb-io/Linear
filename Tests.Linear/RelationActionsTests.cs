using Apps.Linear.Actions;
using Apps.Linear.Constants;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class RelationActionsTests : TestBase
{
    [TestMethod]
    public async Task CreateIssueRelation_BlockedBy_IsVisibleFromBothIssues()
    {
        var actions = new RelationActions(InvocationContext);
        var blockedIssue = await CreateTestIssue($"{TestIssueTitle} blocked");
        var blockingIssue = await CreateTestIssue($"{TestIssueTitle} blocking");

        var relation = await actions.CreateIssueRelation(new IssueIdentifier { IssueId = blockedIssue.IssueId },
            new CreateIssueRelationRequest
            {
                RelationType = RelationTypes.BlockedBy,
                RelatedIssueId = blockingIssue.Identifier
            });

        PrintJsonResult(relation);
        Assert.AreEqual(RelationTypes.BlockedBy, relation.RelationType);
        Assert.AreEqual(blockedIssue.IssueId, relation.IssueId);
        Assert.AreEqual(blockingIssue.IssueId, relation.RelatedIssueId);

        var fromBlocked = await actions.SearchRelatedIssues(new IssueIdentifier { IssueId = blockedIssue.IssueId },
            new SearchRelatedIssuesRequest());
        var fromBlocking = await actions.SearchRelatedIssues(new IssueIdentifier { IssueId = blockingIssue.IssueId },
            new SearchRelatedIssuesRequest { RelationTypes = [RelationTypes.Blocks], TitleContains = "BLOCKED" });

        PrintJsonResult(fromBlocked);
        PrintJsonResult(fromBlocking);
        var blockedView = fromBlocked.RelatedIssues.Single();
        Assert.AreEqual(blockingIssue.IssueId, blockedView.IssueId);
        Assert.AreEqual(RelationTypes.BlockedBy, blockedView.RelationType);
        Assert.AreEqual(RelationDirections.Incoming, blockedView.Direction);

        var blockingView = fromBlocking.RelatedIssues.Single();
        Assert.AreEqual(blockedIssue.IssueId, blockingView.IssueId);
        Assert.AreEqual(RelationTypes.Blocks, blockingView.RelationType);
        Assert.AreEqual(RelationDirections.Outgoing, blockingView.Direction);
    }

    [TestMethod]
    public async Task CreateIssueRelation_Related_FilterByOtherTypeReturnsNothing()
    {
        var actions = new RelationActions(InvocationContext);
        var issue = await CreateTestIssue();
        var relatedIssue = await CreateTestIssue($"{TestIssueTitle} related");

        await actions.CreateIssueRelation(new IssueIdentifier { IssueId = issue.IssueId },
            new CreateIssueRelationRequest { RelationType = RelationTypes.Related, RelatedIssueId = relatedIssue.IssueId });

        var related = await actions.SearchRelatedIssues(new IssueIdentifier { IssueId = issue.IssueId },
            new SearchRelatedIssuesRequest { RelationTypes = [RelationTypes.Related] });
        var duplicates = await actions.SearchRelatedIssues(new IssueIdentifier { IssueId = issue.IssueId },
            new SearchRelatedIssuesRequest { RelationTypes = [RelationTypes.Duplicate] });

        PrintJsonResult(related);
        Assert.AreEqual(relatedIssue.IssueId, related.RelatedIssues.Single().IssueId);
        Assert.IsFalse(duplicates.RelatedIssues.Any());
    }

    [TestMethod]
    public async Task CreateIssueRelation_UnknownType_ThrowsMisconfiguration()
    {
        var actions = new RelationActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.CreateIssueRelation(
            new IssueIdentifier { IssueId = "issue-1" },
            new CreateIssueRelationRequest { RelationType = RelationTypes.Similar, RelatedIssueId = "issue-2" }));
    }
}
