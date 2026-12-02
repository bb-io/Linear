using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class SearchProjectsResponse
{
    [Display("Projects")]
    public List<ProjectResponse> Projects { get; set; } = [];

    [Display("Total count")]
    public int TotalCount { get; set; }
}
