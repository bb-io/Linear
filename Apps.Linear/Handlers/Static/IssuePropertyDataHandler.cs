using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Handlers.Static;

public class IssuePropertyDataHandler : IStaticDataSourceItemHandler
{
    public static readonly IReadOnlyDictionary<string, string> Properties = new Dictionary<string, string>
    {
        ["title"] = "Title",
        ["description"] = "Description",
        ["stateId"] = "Status",
        ["assigneeId"] = "Assignee",
        ["priority"] = "Priority",
        ["dueDate"] = "Due date",
        ["labelIds"] = "Labels",
        ["projectId"] = "Project",
        ["cycleId"] = "Cycle",
        ["parentId"] = "Parent issue",
        ["estimate"] = "Estimate",
        ["teamId"] = "Team"
    };

    public IEnumerable<DataSourceItem> GetData() =>
        Properties.Select(x => new DataSourceItem(x.Key, x.Value));
}
