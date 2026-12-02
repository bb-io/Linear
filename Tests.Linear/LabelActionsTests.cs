using Apps.Linear.Actions;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class LabelActionsTests : TestBase
{
    [TestMethod]
    public async Task AddGetAndRemoveLabels_TestIssue_KeepsOtherLabels()
    {
        var actions = new LabelActions(InvocationContext);
        var groups = await new LabelGroupDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var labels = (await new LabelDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None)).ToList();
        var groupLabel = labels.First(x => x.DisplayName.Contains('/'));
        var group = groups.First(x => groupLabel.DisplayName.StartsWith($"{x.DisplayName.Split(" (")[0]}/"));
        var otherLabel = labels.First(x => !x.DisplayName.Contains('/'));
        var issue = await CreateTestIssue();
        var issueIdentifier = new IssueIdentifier { IssueId = issue.IssueId };

        await actions.AddLabelsToIssue(issueIdentifier, new IssueLabelsRequest { LabelIds = [otherLabel.Value] });
        var withBoth = await actions.AddLabelsToIssue(issueIdentifier,
            new IssueLabelsRequest { LabelIds = [groupLabel.Value] });

        PrintJsonResult(withBoth);
        CollectionAssert.AreEquivalent(new[] { otherLabel.Value, groupLabel.Value }, withBoth.LabelIds);

        var inGroup = await actions.GetIssueLabelsInGroup(issueIdentifier,
            new LabelGroupIdentifier { LabelGroupId = group.Value });

        PrintJsonResult(inGroup);
        Assert.AreEqual(groupLabel.Value, inGroup.Labels.Single().LabelId);
        Assert.AreEqual(group.Value, inGroup.Labels.Single().GroupId);

        var afterRemove = await actions.RemoveLabelsFromIssue(issueIdentifier,
            new IssueLabelsRequest { LabelIds = [groupLabel.Value] });

        PrintJsonResult(afterRemove);
        CollectionAssert.AreEqual(new[] { otherLabel.Value }, afterRemove.LabelIds);
    }

    [TestMethod]
    public async Task AddLabelsToIssue_WithoutLabels_ThrowsMisconfiguration()
    {
        var actions = new LabelActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.AddLabelsToIssue(
            new IssueIdentifier { IssueId = "issue-1" }, new IssueLabelsRequest()));
    }
}
