using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class IssueLabelsRequest
{
    [Display("Label IDs")]
    [DataSource(typeof(LabelDataHandler))]
    public IEnumerable<string> LabelIds { get; set; } = [];
}
