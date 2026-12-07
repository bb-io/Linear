using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Identifiers;

public class ProjectLabelGroupIdentifier
{
    [Display("Project label group ID", Description = "The ID of a project label group containing project labels.")]
    [DataSource(typeof(ProjectLabelGroupDataHandler))]
    public string ProjectLabelGroupId { get; set; } = string.Empty;
}
