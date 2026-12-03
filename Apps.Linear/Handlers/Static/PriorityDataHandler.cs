using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Handlers.Static;

public class PriorityDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new("0", "No priority"),
        new("1", "Urgent"),
        new("2", "High"),
        new("3", "Medium"),
        new("4", "Low")
    ];
}
