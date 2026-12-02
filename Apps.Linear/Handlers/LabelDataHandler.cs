using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common.Dynamic;
using Blackbird.Applications.Sdk.Common.Invocation;

namespace Apps.Linear.Handlers;

public class LabelDataHandler(InvocationContext invocationContext)
    : Invocable(invocationContext), IAsyncDataSourceItemHandler
{
    private const string LabelsQuery = """
        query($filter: IssueLabelFilter) {
            result: issueLabels(first: 100, filter: $filter) {
                nodes { id name team { id key name } parent { id name } }
            }
        }
        """;

    public async Task<IEnumerable<DataSourceItem>> GetDataAsync(DataSourceContext context,
        CancellationToken cancellationToken)
    {
        var filter = new Dictionary<string, object> { ["isGroup"] = new { eq = false } };

        if (!string.IsNullOrWhiteSpace(context.SearchString))
            filter["name"] = new { containsIgnoreCase = context.SearchString };

        var labels = await Client.ExecuteGraphQl<ConnectionDto<LabelDto>>(LabelsQuery, new { filter });

        return labels.Nodes
            .Select(x => new DataSourceItem(x.Id, CreateDisplayName(x)))
            .OrderBy(x => x.DisplayName);
    }

    private static string CreateDisplayName(LabelDto label)
    {
        var name = label.Parent is null ? label.Name : $"{label.Parent.Name}/{label.Name}";

        return label.Team is null ? name : $"{name} ({label.Team.Name})";
    }
}
