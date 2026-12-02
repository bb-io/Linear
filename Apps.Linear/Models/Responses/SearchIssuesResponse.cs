using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class SearchIssuesResponse
{
    [Display("Issues")]
    public List<IssueResponse> Issues { get; set; } = [];

    [Display("Total count")]
    public int TotalCount { get; set; }
}
