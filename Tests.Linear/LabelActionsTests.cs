using Apps.Linear.Actions;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Tests.Linear.Base;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Invocation;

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

[TestClass]
public class ProjectLabelActionTests
{
    [DataTestMethod]
    [DataRow(true)]
    [DataRow(false)]
    public async Task AddLabels_DefaultAndExplicitKeep_PreserveAndDeduplicate(bool explicitKeep)
    {
        var action = new FakeLabelActions();
        action.Assigned.Add(action.Labels["a"]);
        var result = await action.AddLabelsToProject(new() { ProjectId = " project " }, new()
        {
            LabelIds = [" b ", "b", "a", "c"], KeepExistingLabels = explicitKeep ? true : null
        });
        CollectionAssert.AreEquivalent(new[] { "a", "b", "c" }, result.LabelIds);
        CollectionAssert.AreEquivalent(new[] { "A", "B", "C" }, result.LabelNames);
        CollectionAssert.AreEqual(new[] { "b", "c" }, action.Added);
        Assert.AreEqual("project", result.ProjectId);
    }

    [TestMethod]
    public async Task AddLabels_SingleAndRepeated_AreIdempotent()
    {
        var action = new FakeLabelActions();
        var project = new ProjectIdentifier { ProjectId = "project" };
        var request = new ProjectLabelsRequest { LabelIds = ["a"] };
        CollectionAssert.AreEqual(new[] { "a" }, (await action.AddLabelsToProject(project, request)).LabelIds);
        CollectionAssert.AreEqual(new[] { "a" }, (await action.AddLabelsToProject(project, request)).LabelIds);
        CollectionAssert.AreEqual(new[] { "a" }, action.Added);
    }

    [TestMethod]
    public async Task AddLabels_Replace_UsesExactlySelectedLabels()
    {
        var action = new FakeLabelActions();
        action.Assigned.Add(action.Labels["a"]);
        var result = await action.AddLabelsToProject(new() { ProjectId = "project" },
            new() { LabelIds = ["b", " b ", "c"], KeepExistingLabels = false });
        CollectionAssert.AreEqual(new[] { "b", "c" }, action.Replaced!);
        CollectionAssert.AreEquivalent(new[] { "b", "c" }, result.LabelIds);
        Assert.AreEqual(0, action.Added.Count);
    }

    [TestMethod]
    public async Task AddLabels_InvalidInputsAndGroupConflicts_DoNotMutate()
    {
        var action = new FakeLabelActions();
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => action.AddLabelsToProject(new(), new() { LabelIds = ["a"] }));
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => action.AddLabelsToProject(new() { ProjectId = "project" }, new() { LabelIds = [" "] }));
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => action.AddLabelsToProject(new() { ProjectId = "project" }, new() { LabelIds = ["invalid"] }));
        action.Assigned.Add(action.Labels["group-a"]);
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => action.AddLabelsToProject(new() { ProjectId = "project" }, new() { LabelIds = ["group-b"] }));
        Assert.AreEqual(0, action.Added.Count);
        Assert.IsNull(action.Replaced);
    }

    [TestMethod]
    public async Task AddLabels_MutationFailure_IsPropagatedAfterPartialSuccess()
    {
        var action = new FakeLabelActions { FailOn = "b" };
        await Assert.ThrowsExceptionAsync<InvalidOperationException>(() => action.AddLabelsToProject(
            new() { ProjectId = "project" }, new() { LabelIds = ["a", "b"] }));
        CollectionAssert.AreEqual(new[] { "a" }, action.Added);
    }

    private sealed class FakeLabelActions : LabelActions
    {
        public Dictionary<string, ProjectLabelDto> Labels { get; } = new()
        {
            ["a"] = new() { Id = "a", Name = "A" }, ["b"] = new() { Id = "b", Name = "B" },
            ["c"] = new() { Id = "c", Name = "C" },
            ["group-a"] = new() { Id = "group-a", Parent = new() { Id = "group" } },
            ["group-b"] = new() { Id = "group-b", Parent = new() { Id = "group" } }
        };
        public List<ProjectLabelDto> Assigned { get; } = [];
        public List<string> Added { get; } = [];
        public List<string>? Replaced { get; private set; }
        public string? FailOn { get; set; }

        public FakeLabelActions() : base(new InvocationContext
        {
            AuthenticationCredentialsProviders = [new AuthenticationCredentialsProvider(CredsNames.ApiKey, "unused")]
        }) { }

        protected override Task<ProjectLabelDto> GetProjectLabelForAssignment(string id) => Task.FromResult(Labels.GetValueOrDefault(id)!);
        protected override Task<List<ProjectLabelDto>> GetAssignedProjectLabels(string id) => Task.FromResult(Assigned.ToList());
        protected override Task<ProjectDetailsDto> GetProjectForLabels(string id) => Task.FromResult(new ProjectDetailsDto { Id = id });
        protected override Task AddProjectLabel(string id, string labelId)
        {
            if (labelId == FailOn) throw new InvalidOperationException("API error");
            Added.Add(labelId);
            Assigned.Add(Labels[labelId]);
            return Task.CompletedTask;
        }
        protected override Task ReplaceProjectLabels(string id, List<string> labelIds)
        {
            Replaced = labelIds;
            Assigned.Clear();
            Assigned.AddRange(labelIds.Select(x => Labels[x]));
            return Task.CompletedTask;
        }
    }
}
