using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Identifiers;

public class CycleIdentifier
{
    [Display("Cycle ID")]
    [DataSource(typeof(CycleDataHandler))]
    public string CycleId { get; set; } = string.Empty;
}
