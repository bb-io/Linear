using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class ProjectLabelsRequest
{
    [Display("Label IDs")]
    [DataSource(typeof(ProjectLabelDataHandler))]
    public IEnumerable<string> LabelIds { get; set; } = [];

    [Display("Keep existing labels", Description = "Preserve existing project labels. Defaults to true. If false, replace existing labels with the selected labels.")]
    public bool? KeepExistingLabels { get; set; }
}
