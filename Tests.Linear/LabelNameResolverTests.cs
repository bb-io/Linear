using Apps.Linear.Models.Dtos;
using Apps.Linear.Services;
using Blackbird.Applications.Sdk.Common.Exceptions;

namespace Tests.Linear;

[TestClass]
public class LabelNameResolverTests
{
    private static LabelDto Label(string id, string name, string? teamId = null) =>
        new() { Id = id, Name = name, Team = teamId is null ? null : new TeamDto { Id = teamId } };

    [TestMethod]
    public void MatchLabels_IgnoresCapitalization()
    {
        var result = LabelNameResolver.MatchLabels(["bug"], [Label("1", "Bug")], null);

        CollectionAssert.AreEqual(new[] { "1" }, result.Select(x => x.Id).ToList());
    }

    [TestMethod]
    public void MatchLabels_PrefersLabelsOfSelectedTeam()
    {
        var candidates = new[] { Label("1", "Bug", "team-a"), Label("2", "Bug", "team-b") };

        var result = LabelNameResolver.MatchLabels(["Bug"], candidates, "team-b");

        CollectionAssert.AreEqual(new[] { "2" }, result.Select(x => x.Id).ToList());
    }

    [TestMethod]
    public void MatchLabels_UnknownName_Throws()
    {
        Assert.ThrowsException<PluginMisconfigurationException>(() =>
            LabelNameResolver.MatchLabels(["Missing"], [Label("1", "Bug")], null));
    }

    [TestMethod]
    public void MatchLabels_AmbiguousName_Throws()
    {
        var candidates = new[] { Label("1", "Bug", "team-a"), Label("2", "Bug", "team-b") };

        Assert.ThrowsException<PluginMisconfigurationException>(() =>
            LabelNameResolver.MatchLabels(["Bug"], candidates, null));
    }

    [TestMethod]
    public void Normalize_TrimsAndDeduplicates()
    {
        CollectionAssert.AreEqual(new[] { "a", "b" }, LabelNameResolver.Normalize([" a ", "", "b", "a"]));
    }

    [TestMethod]
    public async Task ResolveLabelIds_WithoutNames_ReturnsIdsWithoutCallingApi()
    {
        var resolver = new LabelNameResolver(null!);

        var result = await resolver.ResolveLabelIds([" id1 ", "id1"], null);

        CollectionAssert.AreEqual(new[] { "id1" }, result);
    }
}
