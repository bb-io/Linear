using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class ProjectLabelsResponse
{
    [Display("Project labels")]
    public List<ProjectLabelResponse> ProjectLabels { get; set; } = [];

    [Display("Label names")]
    public List<string> LabelNames { get; set; } = [];
}
