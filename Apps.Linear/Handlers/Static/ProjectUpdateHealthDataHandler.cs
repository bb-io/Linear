using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Handlers.Static;

public class ProjectUpdateHealthDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new("onTrack", "On track"),
        new("atRisk", "At risk"),
        new("offTrack", "Off track")
    ];
}
