using Apps.Linear.Handlers;
using Apps.Linear.Models.Identifiers;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class HandlerTests : TestBase
{
    [TestMethod]
    public async Task TeamDataHandler_ReturnsTeams()
    {
        var handler = new TeamDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Any());
    }

    [TestMethod]
    public async Task ProjectDataHandler_ReturnsProjects()
    {
        var handler = new ProjectDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task WorkflowStateDataHandler_ReturnsStatuses()
    {
        var handler = new WorkflowStateDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Any());
    }

    [TestMethod]
    public async Task WorkflowStateDataHandler_WithSearchString_ReturnsMatchingStatuses()
    {
        var handler = new WorkflowStateDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = "do" }, CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.All(x => x.DisplayName.Contains("do", StringComparison.OrdinalIgnoreCase)));
    }

    [TestMethod]
    public async Task LabelDataHandler_ReturnsLabels()
    {
        var handler = new LabelDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Any());
    }

    [TestMethod]
    public async Task UserDataHandler_ReturnsUsers()
    {
        var handler = new UserDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Any());
    }

    [TestMethod]
    public async Task CycleDataHandler_ReturnsCycles()
    {
        var handler = new CycleDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task IssueDataHandler_ReturnsIssues()
    {
        var handler = new IssueDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Any());
    }

    [TestMethod]
    public async Task IssueDataHandler_SearchByIdentifier_ReturnsIssue()
    {
        var handler = new IssueDataHandler(InvocationContext);
        var issues = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var identifier = issues.First().DisplayName.Split(' ').First();

        var result = await handler.GetDataAsync(new DataSourceContext { SearchString = identifier }, CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Any(x => x.DisplayName.StartsWith(identifier + " ")));
    }

    [TestMethod]
    public async Task CommentDataHandler_WithoutIssue_ReturnsComments()
    {
        var handler = new CommentDataHandler(InvocationContext, new CommentIdentifier());

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task ProjectStatusDataHandler_ReturnsStatuses()
    {
        var handler = new ProjectStatusDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsTrue(result.Any());
    }

    [TestMethod]
    public async Task ProjectLabelDataHandler_ReturnsLabels()
    {
        var handler = new ProjectLabelDataHandler(InvocationContext);

        var result = await handler.GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(result);
        Assert.IsNotNull(result);
    }

    [TestMethod]
    public async Task LabelGroupDataHandler_ReturnsOnlyGroups()
    {
        var groups = await new LabelGroupDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var labels = await new LabelDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);

        PrintDataHandlerResult(groups);
        Assert.IsTrue(groups.Any());
        Assert.IsFalse(groups.Select(x => x.Value).Intersect(labels.Select(x => x.Value)).Any());
    }
}
