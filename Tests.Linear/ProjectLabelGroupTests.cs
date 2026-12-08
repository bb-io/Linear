using Apps.Linear.Actions;
using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Newtonsoft.Json.Linq;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class ProjectLabelGroupTests : TestBase
{
    private const string CreateProjectLabel = """
        mutation($input: ProjectLabelCreateInput!) {
            result: projectLabelCreate(input: $input) { success projectLabel { id } }
        }
        """;

    private const string DeleteProjectLabel = """
        mutation($id: String!) {
            result: projectLabelDelete(id: $id) { success }
        }
        """;

    private const string CreateProject = """
        mutation($input: ProjectCreateInput!) {
            result: projectCreate(input: $input) { success project { id } }
        }
        """;

    private const string DeleteProject = """
        mutation($id: String!) {
            result: projectDelete(id: $id) { success }
        }
        """;

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public async Task GetProjectLabelsInGroup_MissingInputs_ThrowsMisconfiguration(string? id)
    {
        var actions = new LabelActions(InvocationContext);
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.GetProjectLabelsInGroup(
            new ProjectIdentifier { ProjectId = id! }, new ProjectLabelGroupIdentifier { ProjectLabelGroupId = "group" }));
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.GetProjectLabelsInGroup(
            new ProjectIdentifier { ProjectId = "project" }, new ProjectLabelGroupIdentifier { ProjectLabelGroupId = id! }));
    }

    [TestMethod]
    public async Task GetProjectLabelsInGroup_ReturnsOnlyAssignedMatchingLabels_AndPaginates()
    {
        var client = new LinearClient(Creds);
        var createdIds = new List<string>();
        string? projectId = null;

        async Task<string> CreateLabel(object input)
        {
            var result = await client.ExecuteGraphQl<JObject>(CreateProjectLabel, new { input });
            Assert.IsTrue(result.Value<bool>("success"));
            var id = result["projectLabel"]!["id"]!.ToString();
            createdIds.Add(id);
            return id;
        }

        try
        {
            var suffix = Guid.NewGuid().ToString("N");
            var groupId = await CreateLabel(new { name = $"Group {suffix}", isGroup = true });
            var otherGroupId = await CreateLabel(new { name = $"Other {suffix}", isGroup = true });
            var first = await CreateLabel(new { name = "French", parentId = groupId });
            var second = await CreateLabel(new { name = "German", parentId = groupId });
            await CreateLabel(new { name = "Spanish", parentId = groupId });
            var other = await CreateLabel(new { name = "Other label", parentId = otherGroupId });
            var teams = await new TeamDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
            var payload = await client.ExecuteMutation<ProjectPayloadDto>(CreateProject,
                new { input = new { name = $"Label test {suffix}", teamIds = new[] { teams.First().Value }, labelIds = new[] { first, second, other } } },
                "create the test project");
            projectId = payload.Project.Id;
            var actions = new LabelActions(InvocationContext);
            var project = new ProjectIdentifier { ProjectId = $" {projectId} " };
            var result = await actions.GetProjectLabelsInGroup(project,
                new ProjectLabelGroupIdentifier { ProjectLabelGroupId = $" {groupId} " });

            CollectionAssert.AreEquivalent(new[] { first, second }, result.ProjectLabels.Select(x => x.LabelId).ToList());
            CollectionAssert.AreEquivalent(new[] { "French", "German" }, result.LabelNames);
            foreach (var label in result.ProjectLabels)
                Assert.IsTrue(result.LabelNames.Contains(label.Name));

            var pages = await client.Paginate<NestedConnectionDto<ProjectLabelDto>, ProjectLabelDto>(
                GraphQlOperations.SearchAssignedProjectLabels, new Dictionary<string, object?>
                {
                    ["id"] = projectId, ["filter"] = new { parent = new { id = new { eq = groupId } } }
                }, x => x.Connection, 1);
            CollectionAssert.AreEquivalent(new[] { first, second }, pages.Select(x => x.Id).ToList());

            var emptyGroup = await CreateLabel(new { name = $"Empty {suffix}", isGroup = true });
            var empty = await actions.GetProjectLabelsInGroup(project,
                new ProjectLabelGroupIdentifier { ProjectLabelGroupId = emptyGroup });
            Assert.AreEqual(0, empty.ProjectLabels.Count);
            Assert.AreEqual(0, empty.LabelNames.Count);
        }
        finally
        {
            if (projectId is not null)
                await client.ExecuteMutation<MutationPayloadDto>(DeleteProject, new { id = projectId }, "delete the test project");
            foreach (var id in createdIds.AsEnumerable().Reverse())
                await client.ExecuteMutation<MutationPayloadDto>(DeleteProjectLabel, new { id }, "delete the test project label");
        }
    }

    [DataTestMethod]
    [DataRow("")]
    [DataRow("   ")]
    [DataRow(null)]
    public async Task GetProjectLabelGroup_WithoutId_ThrowsMisconfiguration(string? id)
    {
        var actions = new LabelActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.GetProjectLabelGroup(
            new ProjectLabelGroupIdentifier { ProjectLabelGroupId = id! }));
    }

    [DataTestMethod]
    [DataRow("not-a-valid-id")]
    [DataRow("00000000-0000-4000-8000-000000000000")]
    public async Task GetProjectLabelGroup_InvalidOrMissingId_ThrowsMisconfiguration(string id)
    {
        var actions = new LabelActions(InvocationContext);

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.GetProjectLabelGroup(
            new ProjectLabelGroupIdentifier { ProjectLabelGroupId = id }));
    }

    [TestMethod]
    public async Task GetProjectLabelGroup_TestGroup_ReturnsLabelsAndRejectsIndividualLabel()
    {
        var client = new LinearClient(Creds);
        var actions = new LabelActions(InvocationContext);
        var createdIds = new List<string>();
        var name = $"Blackbird project group {Guid.NewGuid():N}";

        async Task<string> CreateLabel(object input)
        {
            var result = await client.ExecuteGraphQl<JObject>(CreateProjectLabel, new { input });
            Assert.IsTrue(result.Value<bool>("success"));
            var id = result["projectLabel"]!["id"]!.ToString();
            createdIds.Add(id);
            return id;
        }

        try
        {
            var groupId = await CreateLabel(new { name, isGroup = true, description = "Test project label group" });
            var input = new ProjectLabelGroupIdentifier { ProjectLabelGroupId = $" {groupId} " };

            var empty = await actions.GetProjectLabelGroup(input);
            Assert.AreEqual(groupId, empty.GroupId);
            Assert.AreEqual(name, empty.Name);
            Assert.AreEqual("Test project label group", empty.Description);
            Assert.AreEqual(0, empty.Labels.Count);

            var firstId = await CreateLabel(new
            {
                name = "First", parentId = groupId, color = "#123456", description = "First project label"
            });
            var secondId = await CreateLabel(new { name = "Second", parentId = groupId, color = "#654321" });

            var result = await actions.GetProjectLabelGroup(input);
            CollectionAssert.AreEquivalent(new[] { firstId, secondId }, result.Labels.Select(x => x.LabelId).ToList());
            var first = result.Labels.Single(x => x.LabelId == firstId);
            Assert.AreEqual("First", first.Name);
            Assert.AreEqual("First project label", first.Description);
            Assert.AreEqual("#123456", first.Color);
            Assert.AreNotEqual(default(DateTime), first.CreatedAt);
            Assert.AreNotEqual(default(DateTime), first.UpdatedAt);
            Assert.IsNull(result.Labels.Single(x => x.LabelId == secondId).Description);

            var pages = await client.Paginate<NestedConnectionDto<ProjectLabelDto>, ProjectLabelDto>(
                GraphQlOperations.SearchProjectLabelChildren, new Dictionary<string, object?> { ["id"] = groupId },
                x => x.Connection, 1);
            CollectionAssert.AreEquivalent(result.Labels.Select(x => x.LabelId).ToList(), pages.Select(x => x.Id).ToList());

            var groups = (await new ProjectLabelGroupDataHandler(InvocationContext).GetDataAsync(
                new DataSourceContext { SearchString = name }, CancellationToken.None)).ToList();
            CollectionAssert.AreEqual(new[] { groupId }, groups.Select(x => x.Value).ToList());

            var error = await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.GetProjectLabelGroup(
                new ProjectLabelGroupIdentifier { ProjectLabelGroupId = firstId }));
            StringAssert.Contains(error.Message, "individual project label");
        }
        finally
        {
            foreach (var id in createdIds.AsEnumerable().Reverse())
                await client.ExecuteMutation<MutationPayloadDto>(DeleteProjectLabel, new { id }, "delete the test project label");
        }
    }

    [TestMethod]
    public async Task GetProjectLabelGroup_IssueLabelGroup_ThrowsMisconfiguration()
    {
        var groups = await new LabelGroupDataHandler(InvocationContext).GetDataAsync(
            new DataSourceContext(), CancellationToken.None);
        var group = groups.FirstOrDefault();
        if (group is null)
            Assert.Inconclusive("The test workspace has no issue label groups.");

        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => new LabelActions(InvocationContext)
            .GetProjectLabelGroup(new ProjectLabelGroupIdentifier { ProjectLabelGroupId = group!.Value }));
    }
}
