using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class SearchCommentsResponse
{
    [Display("Comments")]
    public List<CommentResponse> Comments { get; set; } = [];
}
