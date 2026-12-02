using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class SearchCommentsResponse
{
    [Display("Comments")]
    public List<CommentResponse> Comments { get; set; } = [];

    [Display("Total count")]
    public int TotalCount { get; set; }
}
