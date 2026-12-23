using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class SearchProjectUpdatesResponse
{
    [Display("Project updates")]
    public List<ProjectUpdateResponse> ProjectUpdates { get; set; } = [];
}