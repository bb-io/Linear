using Apps.Linear.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Handlers.Static;

public class CycleTimingDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new(CycleTimings.Past, "Past"),
        new(CycleTimings.Current, "Current"),
        new(CycleTimings.Upcoming, "Upcoming")
    ];
}
