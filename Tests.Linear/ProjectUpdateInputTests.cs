using System.Reflection;
using Apps.Linear.Actions;
using Apps.Linear.Constants;
using Apps.Linear.Handlers.Static;
using Apps.Linear.Models.Identifiers;
using Apps.Linear.Models.Requests;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Authentication;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Exceptions;
using Blackbird.Applications.Sdk.Common.Invocation;
using Newtonsoft.Json;

namespace Tests.Linear;

[TestClass]
public class ProjectUpdateInputTests
{
    [TestMethod]
    public void ExistingBirdInput_DeserializesWithoutSelectingHealth()
    {
        var input = JsonConvert.DeserializeObject<ProjectUpdateBodyRequest>("""{"Body":"Existing Bird update"}""")!;

        Assert.AreEqual("Existing Bird update", input.Body);
        Assert.IsNull(input.Health);
        Assert.IsNull(new UpdateProjectUpdateRequest().Health);
    }

    [TestMethod]
    public void HealthInput_ReusesDropdownWithRequiredDescription()
    {
        var property = typeof(ProjectUpdateBodyRequest).GetProperty(nameof(ProjectUpdateBodyRequest.Health))!;
        Assert.IsNotNull(property.GetCustomAttribute<StaticDataSourceAttribute>());
        Assert.AreEqual(
            "The health to report in the project update. If omitted, the project's existing health is preserved. If no health has been reported, Linear defaults to On track.",
            property.GetCustomAttribute<DisplayAttribute>()!.Description);
        Assert.AreEqual(property.DeclaringType,
            typeof(UpdateProjectUpdateRequest).GetProperty(nameof(UpdateProjectUpdateRequest.Health))!.DeclaringType);

        var options = new ProjectUpdateHealthDataHandler().GetData().ToList();
        CollectionAssert.AreEqual(new[] { "onTrack", "atRisk", "offTrack" }, options.Select(x => x.Value).ToArray());
        CollectionAssert.AreEqual(new[] { "On track", "At risk", "Off track" }, options.Select(x => x.DisplayName).ToArray());
    }

    [DataTestMethod]
    [DataRow("invalid")]
    [DataRow("On track")]
    [DataRow("ONTRACK")]
    public async Task CreateProjectUpdate_InvalidHealth_ThrowsBeforeCallingApi(string health)
    {
        var actions = new ProjectActions(new InvocationContext
        {
            AuthenticationCredentialsProviders = new[] { new AuthenticationCredentialsProvider(CredsNames.ApiKey, "unused") }
        });

        var error = await Assert.ThrowsExceptionAsync<PluginMisconfigurationException>(() => actions.CreateProjectUpdate(
            new ProjectIdentifier { ProjectId = "project-1" },
            new ProjectUpdateBodyRequest { Body = "Note", Health = health }));

        StringAssert.Contains(error.Message, "'Health'");
    }
}
