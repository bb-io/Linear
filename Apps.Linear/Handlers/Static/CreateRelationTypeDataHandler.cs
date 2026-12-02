using Apps.Linear.Constants;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Handlers.Static;

public class CreateRelationTypeDataHandler : IStaticDataSourceItemHandler
{
    public IEnumerable<DataSourceItem> GetData() =>
    [
        new(RelationTypes.Related, "Related to"),
        new(RelationTypes.Blocks, "Blocks"),
        new(RelationTypes.BlockedBy, "Blocked by"),
        new(RelationTypes.Duplicate, "Duplicate of")
    ];
}
