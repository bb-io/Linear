using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class IssueLabelsResponse
{
    [Display("Labels")]
    public List<LabelResponse> Labels { get; set; } = [];

    [Display("Label names")]
    public List<string> LabelNames { get; set; } = [];

    [Display("Total count")]
    public int TotalCount { get; set; }
}
