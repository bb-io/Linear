using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Identifiers;

public class LabelGroupIdentifier
{
    [Display("Label group ID", Description = "A label group, for example Content Type.")]
    [DataSource(typeof(LabelGroupDataHandler))]
    public string LabelGroupId { get; set; } = string.Empty;
}
