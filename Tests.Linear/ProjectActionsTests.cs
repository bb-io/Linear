using Apps.Linear.Actions;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class ProjectActionsTests : TestBase
{
    [TestMethod]
    public async Task SearchProjects_WithoutFilters_ReturnsProjects()
    {
        var actions = new ProjectActions(InvocationContext);

        var result = await actions.SearchProjects(new SearchProjectsRequest());

        PrintJsonResult(result);
        Assert.IsTrue(result.Projects.Any());
        Assert.AreEqual(result.Projects.Count, result.TotalCount);
    }

    [TestMethod]
    public async Task SearchProjects_ByNameTeamStatusAndCreationDate_ReturnsMatchingProject()
    {
        var actions = new ProjectActions(InvocationContext);
        var project = (await actions.SearchProjects(new SearchProjectsRequest())).Projects.First();

        var result = await actions.SearchProjects(new SearchProjectsRequest
        {
            NameContains = project.Name.ToUpperInvariant(),
            TeamId = project.TeamIds.First(),
            StatusIds = [project.StatusId!],
            CreatedAfter = project.CreatedAt.AddMinutes(-1),
            CreatedBefore = project.CreatedAt.AddMinutes(1)
        });

        PrintJsonResult(result);
        Assert.AreEqual(project.ProjectId, result.Projects.Single().ProjectId);
    }

    [TestMethod]
    public async Task SearchProjects_ByUnknownLabelAndTargetDate_ReturnsEmptyList()
    {
        var actions = new ProjectActions(InvocationContext);

        var result = await actions.SearchProjects(new SearchProjectsRequest
        {
            LabelIds = [Guid.NewGuid().ToString()],
            TargetDateAfter = DateTime.UtcNow.AddYears(-1),
            TargetDateBefore = DateTime.UtcNow.AddYears(1)
        });

        Assert.AreEqual(0, result.TotalCount);
    }

    [TestMethod]
    public async Task GetProject_WithIssue_ReturnsProjectWithIssues()
    {
        var projectActions = new ProjectActions(InvocationContext);
        var project = (await projectActions.SearchProjects(new SearchProjectsRequest())).Projects.First();
        var issue = await CreateTestIssue();
        await new IssueActions(InvocationContext).UpdateIssue(new IssueIdentifier { IssueId = issue.IssueId },
            new UpdateIssueRequest { ProjectId = project.ProjectId });

        var result = await projectActions.GetProject(new ProjectIdentifier { ProjectId = project.ProjectId });

        PrintJsonResult(result);
        Assert.AreEqual(project.ProjectId, result.ProjectId);
        Assert.IsFalse(string.IsNullOrEmpty(result.Url));
        Assert.IsFalse(string.IsNullOrEmpty(result.StatusName));
        Assert.IsTrue(result.TeamNames.Any());
        Assert.IsTrue(result.IssueIds.Contains(issue.IssueId));
        Assert.IsTrue(result.Issues.All(x => x.ProjectId == project.ProjectId));
    }

    [TestMethod]
    public async Task UpdateProject_AllFields_ReturnsUpdatedProject()
    {
        var actions = new ProjectActions(InvocationContext);
        var project = (await actions.SearchProjects(new SearchProjectsRequest())).Projects.First();
        var statuses = await new ProjectStatusDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var users = await new UserDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var status = statuses.First(x => x.Value != project.StatusId);
        var startDate = DateTime.UtcNow.Date.AddDays(1);

        var result = await actions.UpdateProject(new ProjectIdentifier { ProjectId = project.ProjectId },
            new UpdateProjectRequest
            {
                Name = project.Name,
                Description = $"Updated by Blackbird tests at {DateTime.UtcNow:O}",
                StatusId = status.Value,
                LeadId = users.First().Value,
                StartDate = startDate,
                TargetDate = startDate.AddDays(30)
            });

        PrintJsonResult(result);
        Assert.AreEqual(status.Value, result.StatusId);
        Assert.AreEqual(users.First().Value, result.LeadId);
        Assert.AreEqual(startDate, result.StartDate?.Date);
        Assert.AreEqual(startDate.AddDays(30), result.TargetDate?.Date);
        Assert.IsTrue(result.Description!.StartsWith("Updated by Blackbird tests"));
    }

    [TestMethod]
    public async Task UpdateProject_WithoutChanges_ThrowsMisconfiguration()
    {
        var actions = new ProjectActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.UpdateProject(
            new ProjectIdentifier { ProjectId = "project-1" }, new UpdateProjectRequest()));
    }
}
