using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class FindLabelRequest
{
    [Display("Label name", Description = "The name of the label, ignoring capitalization.")]
    public string LabelName { get; set; } = string.Empty;

    [Display("Team ID", Description = "Only consider workspace labels and labels of this team.")]
    [DataSource(typeof(TeamDataHandler))]
    public string? TeamId { get; set; }
}
