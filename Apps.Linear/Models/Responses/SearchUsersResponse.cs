using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class SearchUsersResponse
{
    [Display("Users")]
    public List<UserResponse> Users { get; set; } = [];

    [Display("Total count")]
    public int TotalCount { get; set; }
}
