using Apps.Linear.Actions;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Newtonsoft.Json;

namespace Tests.Linear;

[TestClass]
public class ProjectCreationTests
{
    private static ProjectActions Actions() => new(new InvocationContext
    {
        AuthenticationCredentialsProviders = [new AuthenticationCredentialsProvider(CredsNames.ApiKey, "unused")]
    });

    [TestMethod]
    public async Task CreateProject_MissingNameOrTeams_Throws()
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => Actions().CreateProject(new()));
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => Actions().CreateProject(new() { Name = "Project", TeamIds = [" "] }));
    }

    [TestMethod]
    public async Task CreateProject_InvalidDatesOrPriority_Throws()
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => Actions().CreateProject(new()
        { Name = "Project", TeamIds = ["team"], StartDate = new(2026, 2, 1), TargetDate = new(2026, 1, 1) }));
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => Actions().CreateProject(new()
        { Name = "Project", TeamIds = ["team"], Priority = "5" }));
    }

    [DataTestMethod]
    [DataRow("relative/path")]
    [DataRow("ftp://example.com")]
    [DataRow("javascript:alert(1)")]
    public async Task AddLink_InvalidUrl_Throws(string url)
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => Actions().AddLinkToProject(
            new ProjectIdentifier { ProjectId = "project" }, new AddProjectLinkRequest { Title = "Title", Url = url }));
    }

    [TestMethod]
    public async Task AddLink_MissingRequiredInput_Throws()
    {
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => Actions().AddLinkToProject(new(), new()));
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => Actions().AddLinkToProject(new() { ProjectId = "project" }, new()));
        await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => Actions().AddLinkToProject(new() { ProjectId = "project" }, new() { Url = "https://example.com" }));
    }

    [TestMethod]
    public void Payloads_DeserializeCreatedResources()
    {
        var project = JsonConvert.DeserializeObject<ProjectPayloadDto>("""{"success":true,"project":{"id":"p","name":"Name"}}""")!;
        var link = JsonConvert.DeserializeObject<EntityExternalLinkPayloadDto>("""{"success":true,"entityExternalLink":{"id":"l","label":"Title","url":"https://example.com"}}""")!;
        Assert.AreEqual("p", project.Project.Id);
        Assert.AreEqual("l", link.EntityExternalLink!.Id);
        Assert.AreEqual("Title", link.EntityExternalLink.Label);
    }
}
