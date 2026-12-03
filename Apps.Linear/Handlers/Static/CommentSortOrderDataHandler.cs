using Apps.Linear.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Handlers.Static;

public class CommentSortOrderDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new(SortOrders.NewestFirst, "Newest first"),
        new(SortOrders.OldestFirst, "Oldest first")
    ];
}
