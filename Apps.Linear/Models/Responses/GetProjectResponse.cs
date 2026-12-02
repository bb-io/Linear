using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class GetProjectResponse : ProjectResponse
{
    public GetProjectResponse()
    {
    }

    public GetProjectResponse(ProjectDetailsDto project, List<IssueDto> issues) : base(project)
    {
        Issues = issues.Select(x => new IssueResponse(x)).ToList();
        IssueIds = issues.Select(x => x.Id).ToList();
    }

    [Display("Issues", Description = "The issues associated with the project.")]
    public List<IssueResponse> Issues { get; set; } = [];

    [Display("Issue IDs")]
    public List<string> IssueIds { get; set; } = [];
}
