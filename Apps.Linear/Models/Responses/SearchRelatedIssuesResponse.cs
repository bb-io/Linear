using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class SearchRelatedIssuesResponse
{
    [Display("Related issues")]
    public List<RelatedIssueResponse> RelatedIssues { get; set; } = [];

    [Display("Total count")]
    public int TotalCount { get; set; }
}
