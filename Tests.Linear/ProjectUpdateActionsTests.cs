using Apps.Linear.Actions;
using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Handlers;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Newtonsoft.Json.Linq;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class ProjectUpdateActionsTests : TestBase
{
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

    private const string ArchiveUpdate = """
        mutation($id: String!) {
            result: projectUpdateArchive(id: $id) { success }
        }
        """;

    private const string GetUpdate = $$"""
        query($id: String!) {
            result: projectUpdate(id: $id) { {{GraphQlFields.ProjectUpdate}} }
        }
        """;

    private const string GetProjectUpdates = $$"""
        query($id: String!, $first: Int, $after: String) {
            result: project(id: $id) {
                connection: projectUpdates(first: $first, after: $after) {
                    nodes { {{GraphQlFields.ProjectUpdate}} }
                    pageInfo { hasNextPage endCursor }
                }
            }
        }
        """;

    private readonly List<string> createdProjectIds = [];
    private readonly List<string> createdUpdateIds = [];

    [TestMethod]
    public async Task CreateProjectUpdate_ApiSchema_AllowsOmittedHealth()
    {
        const string query = """
            query {
                result: __type(name: "ProjectUpdateCreateInput") {
                    inputFields { name type { kind name } }
                }
            }
            """;
        var schema = await new LinearClient(Creds).ExecuteGraphQl<JObject>(query);
        var health = schema["inputFields"]!.Single(x => x["name"]!.Value<string>() == "health");
        Assert.AreEqual("ENUM", health["type"]!["kind"]!.Value<string>());
        Assert.AreEqual("ProjectUpdateHealthType", health["type"]!["name"]!.Value<string>());
    }

    [TestCleanup]
    public async Task DeleteTestProjectsAndArchiveUpdates()
    {
        var client = new LinearClient(Creds);

        try
        {
            foreach (var id in createdUpdateIds.AsEnumerable().Reverse())
                await client.ExecuteMutation<MutationPayloadDto>(ArchiveUpdate, new { id }, "archive the test project update");
        }
        finally
        {
            foreach (var id in createdProjectIds)
                await client.ExecuteMutation<MutationPayloadDto>(DeleteProject, new { id }, "delete the test project");
        }
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public async Task CreateProjectUpdate_WithoutProjectId_ThrowsMisconfiguration(string? id)
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => new ProjectActions(InvocationContext)
            .CreateProjectUpdate(new ProjectIdentifier { ProjectId = id! }, new ProjectUpdateBodyRequest { Body = "Note" }));
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public async Task CreateProjectUpdate_WithoutBody_ThrowsMisconfiguration(string? body)
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => new ProjectActions(InvocationContext)
            .CreateProjectUpdate(new ProjectIdentifier { ProjectId = "project-1" }, new ProjectUpdateBodyRequest { Body = body! }));
    }

    [DataTestMethod]
    [DataRow("not-a-valid-id")]
    [DataRow("00000000-0000-4000-8000-000000000000")]
    public async Task CreateProjectUpdate_InvalidOrMissingProject_ThrowsMisconfiguration(string id)
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => new ProjectActions(InvocationContext)
            .CreateProjectUpdate(new ProjectIdentifier { ProjectId = id }, new ProjectUpdateBodyRequest { Body = "Note" }));
    }

    [DataTestMethod]
    [DataRow("onTrack", null)]
    [DataRow("atRisk", "")]
    [DataRow("offTrack", "   ")]
    public async Task CreateProjectUpdate_WithMarkdown_PreservesHealthAndHidesDiff(string health, string? omittedHealth)
    {
        var client = new LinearClient(Creds);
        var projectId = await CreateTestProject();
        await CreateSeedUpdate(new { projectId, body = "Initial health", health });

        const string body = """
            **Phrase projects created**

            [Phrase project](https://example.com/projects/123?language=es&source=bird)

            Workflow completed with "quotes", `code` and Unicode: español.
            """;

        var result = await new ProjectActions(InvocationContext).CreateProjectUpdate(
            new ProjectIdentifier { ProjectId = $" {projectId} " },
            new ProjectUpdateBodyRequest { Body = body, Health = omittedHealth });
        createdUpdateIds.Add(result.ProjectUpdateId);

        Assert.IsFalse(string.IsNullOrWhiteSpace(result.ProjectUpdateId));
        Assert.AreEqual(projectId, result.ProjectId);
        Assert.AreEqual(body, result.Body);
        Assert.AreEqual(health, result.Health);
        Assert.IsTrue(result.IsDiffHidden);
        Assert.IsTrue(Uri.IsWellFormedUriString(result.Url, UriKind.Absolute));
        Assert.AreNotEqual(default(DateTime), result.CreatedAt);

        var stored = await client.ExecuteGraphQl<ProjectUpdateDto>(GetUpdate, new { id = result.ProjectUpdateId });
        Assert.AreEqual(body, stored.Body);
        Assert.AreEqual(health, stored.Health);
        Assert.IsTrue(stored.IsDiffHidden);

        var project = await client.ExecuteGraphQl<ProjectDetailsDto>(GraphQlOperations.GetProjectHealth, new { id = projectId });
        Assert.AreEqual(health, project.Health);
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public async Task CreateProjectUpdate_WithoutReportedHealth_UsesApiDefault(string? omittedHealth)
    {
        var client = new LinearClient(Creds);
        var projectId = await CreateTestProject();
        var before = await client.ExecuteGraphQl<ProjectDetailsDto>(GraphQlOperations.GetProjectHealth, new { id = projectId });
        Assert.IsNull(before.Health);

        var result = await new ProjectActions(InvocationContext).CreateProjectUpdate(
            new ProjectIdentifier { ProjectId = projectId },
            new ProjectUpdateBodyRequest { Body = "Note", Health = omittedHealth });
        createdUpdateIds.Add(result.ProjectUpdateId);

        Assert.AreEqual("onTrack", result.Health);
        Assert.IsTrue(result.IsDiffHidden);
        var stored = await client.ExecuteGraphQl<ProjectUpdateDto>(GetUpdate, new { id = result.ProjectUpdateId });
        Assert.AreEqual("onTrack", stored.Health);
        var defaultedProject = await client.ExecuteGraphQl<ProjectDetailsDto>(GraphQlOperations.GetProjectHealth, new { id = projectId });
        Assert.AreEqual("onTrack", defaultedProject.Health);
    }

    [DataTestMethod]
    [DataRow(null, "onTrack")]
    [DataRow(null, "atRisk")]
    [DataRow(null, "offTrack")]
    [DataRow("offTrack", "onTrack")]
    [DataRow("onTrack", "atRisk")]
    [DataRow("atRisk", "offTrack")]
    [DataRow("onTrack", " offTrack ")]
    public async Task CreateProjectUpdate_WithExplicitHealth_UsesSuppliedHealth(string? initialHealth, string health)
    {
        var client = new LinearClient(Creds);
        var projectId = await CreateTestProject();
        if (initialHealth is not null)
            await CreateSeedUpdate(new { projectId, body = "Initial health", health = initialHealth });

        var result = await new ProjectActions(InvocationContext).CreateProjectUpdate(
            new ProjectIdentifier { ProjectId = projectId },
            new ProjectUpdateBodyRequest { Body = "Explicit health", Health = health });
        createdUpdateIds.Add(result.ProjectUpdateId);

        Assert.AreEqual(health.Trim(), result.Health);
        Assert.AreEqual(projectId, result.ProjectId);
        Assert.AreEqual("Explicit health", result.Body);
        Assert.IsTrue(result.IsDiffHidden);
        var stored = await client.ExecuteGraphQl<ProjectUpdateDto>(GetUpdate, new { id = result.ProjectUpdateId });
        Assert.AreEqual(health.Trim(), stored.Health);
        var project = await client.ExecuteGraphQl<ProjectDetailsDto>(GraphQlOperations.GetProjectHealth, new { id = projectId });
        Assert.AreEqual(health.Trim(), project.Health);
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public async Task UpdateProjectUpdate_WithoutUpdateId_ThrowsMisconfiguration(string? id)
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => new ProjectActions(InvocationContext)
            .UpdateProjectUpdate(new ProjectUpdateIdentifier { UpdateId = id! }, new UpdateProjectUpdateRequest { Body = "Note" }));
    }

    [DataTestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("   ")]
    public async Task UpdateProjectUpdate_WithoutBody_ThrowsMisconfiguration(string? body)
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => new ProjectActions(InvocationContext)
            .UpdateProjectUpdate(new ProjectUpdateIdentifier { UpdateId = "update-1" }, new UpdateProjectUpdateRequest { Body = body! }));
    }

    [DataTestMethod]
    [DataRow("not-a-valid-id")]
    [DataRow("00000000-0000-4000-8000-000000000000")]
    public async Task UpdateProjectUpdate_InvalidOrMissingUpdate_ThrowsMisconfiguration(string id)
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => new ProjectActions(InvocationContext)
            .UpdateProjectUpdate(new ProjectUpdateIdentifier { UpdateId = id }, new UpdateProjectUpdateRequest { Body = "Note" }));
    }

    [DataTestMethod]
    [DataRow("invalid")]
    [DataRow("On track")]
    [DataRow("ONTRACK")]
    public async Task UpdateProjectUpdate_InvalidHealth_ThrowsMisconfiguration(string health)
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => new ProjectActions(InvocationContext)
            .UpdateProjectUpdate(new ProjectUpdateIdentifier { UpdateId = "update-1" },
                new UpdateProjectUpdateRequest { Body = "Note", Health = health }));
    }

    [DataTestMethod]
    [DataRow("atRisk", "offTrack", null)]
    [DataRow("offTrack", "onTrack", "")]
    [DataRow("onTrack", "atRisk", "   ")]
    public async Task UpdateProjectUpdate_WithMarkdown_EditsSameUpdateAndPreservesOmittedHealth(
        string initialHealth, string requestedHealth, string? omittedHealth)
    {
        var client = new LinearClient(Creds);
        var actions = new ProjectActions(InvocationContext);
        var projectId = await CreateTestProject();
        var seed = await CreateSeedUpdate(new { projectId, body = "Original update", health = initialHealth, isDiffHidden = true });
        var identifier = new ProjectUpdateIdentifier { UpdateId = $" {seed.Id} " };

        const string body = """
            **Updated Phrase projects**

            [Phrase project](https://example.com/projects/123?language=es&source=bird)

            Workflow finished with "quotes" and `code`.
            """;

        var result = await actions.UpdateProjectUpdate(identifier,
            new UpdateProjectUpdateRequest { Body = body, Health = omittedHealth });

        Assert.AreEqual(seed.Id, result.ProjectUpdateId);
        Assert.AreEqual(seed.CreatedAt, result.CreatedAt);
        Assert.AreEqual(seed.Url, result.Url);
        Assert.AreEqual(projectId, result.ProjectId);
        Assert.AreEqual(body, result.Body);
        Assert.AreEqual(initialHealth, result.Health);
        Assert.IsTrue(result.IsDiffHidden);
        Assert.IsTrue(result.UpdatedAt >= seed.UpdatedAt);

        var stored = await client.ExecuteGraphQl<ProjectUpdateDto>(GetUpdate, new { id = seed.Id });
        Assert.AreEqual(body, stored.Body);
        Assert.AreEqual(initialHealth, stored.Health);

        var changed = await actions.UpdateProjectUpdate(identifier,
            new UpdateProjectUpdateRequest { Body = body, Health = requestedHealth });
        Assert.AreEqual(seed.Id, changed.ProjectUpdateId);
        Assert.AreEqual(seed.CreatedAt, changed.CreatedAt);
        Assert.AreEqual(requestedHealth, changed.Health);

        var unchanged = await actions.UpdateProjectUpdate(identifier,
            new UpdateProjectUpdateRequest { Body = body + "\n\nA final note." });
        Assert.AreEqual(seed.Id, unchanged.ProjectUpdateId);
        Assert.AreEqual(requestedHealth, unchanged.Health);

        var updates = await client.Paginate<NestedConnectionDto<ProjectUpdateDto>, ProjectUpdateDto>(GetProjectUpdates,
            new Dictionary<string, object?> { ["id"] = projectId }, x => x.Connection);
        Assert.AreEqual(1, updates.Count);
        Assert.AreEqual(seed.Id, updates.Single().Id);
        Assert.AreEqual(unchanged.Body, updates.Single().Body);
        Assert.AreEqual(requestedHealth, updates.Single().Health);
    }

    private async Task<string> CreateTestProject()
    {
        var teams = await new TeamDataHandler(InvocationContext).GetDataAsync(new DataSourceContext(), CancellationToken.None);
        var payload = await new LinearClient(Creds).ExecuteMutation<ProjectPayloadDto>(CreateProject,
            new { input = new { name = $"Blackbird project update test {Guid.NewGuid():N}", teamIds = new[] { teams.First().Value } } },
            "create the test project");
        createdProjectIds.Add(payload.Project.Id);
        return payload.Project.Id;
    }

    private async Task<ProjectUpdateDto> CreateSeedUpdate(object input)
    {
        var payload = await new LinearClient(Creds).ExecuteMutation<ProjectUpdatePayloadDto>(
            GraphQlOperations.CreateProjectUpdate, new { input }, "create the test project update");
        createdUpdateIds.Add(payload.ProjectUpdate.Id);
        return payload.ProjectUpdate;
    }
}
