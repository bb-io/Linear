using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class ProjectLinkResponse
{
    [Display("Link ID")]
    public string LinkId { get; set; } = string.Empty;
    [Display("Title")]
    public string Title { get; set; } = string.Empty;
    [Display("URL")]
    public string Url { get; set; } = string.Empty;
    [Display("Project ID")]
    public string ProjectId { get; set; } = string.Empty;
}
