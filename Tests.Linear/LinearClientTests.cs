using Apps.Linear.Api;
using Apps.Linear.Constants;
using Apps.Linear.Models.Dtos;
using Tests.Linear.Base;

namespace Tests.Linear;

[TestClass]
public class LinearClientTests : TestBase
{
    [TestMethod]
    public async Task Paginate_SmallPages_ReturnsSameItemsAsOnePage()
    {
        var client = new LinearClient(Creds);

        var smallPages = await client.Paginate<LabelDto>(GraphQlOperations.SearchLabels,
            new Dictionary<string, object?>(), 2);
        var onePage = await client.Paginate<LabelDto>(GraphQlOperations.SearchLabels,
            new Dictionary<string, object?>(), LinearClient.MaxPageSize);

        Console.WriteLine($"Labels: {smallPages.Count}");
        Assert.IsTrue(smallPages.Count > 2);
        CollectionAssert.AreEquivalent(onePage.Select(x => x.Id).ToList(), smallPages.Select(x => x.Id).ToList());
    }
}
