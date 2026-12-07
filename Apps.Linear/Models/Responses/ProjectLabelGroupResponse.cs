using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class ProjectLabelGroupResponse
{
    public ProjectLabelGroupResponse()
    {
    }

    public ProjectLabelGroupResponse(ProjectLabelDto group, IEnumerable<ProjectLabelDto> labels)
    {
        GroupId = group.Id;
        Name = group.Name;
        Description = group.Description;
        Labels = labels.Select(x => new ProjectLabelResponse(x)).ToList();
    }

    [Display("Project label group ID")]
    public string GroupId { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Description")]
    public string? Description { get; set; }

    [Display("Project labels", Description = "The project labels belonging to this group.")]
    public List<ProjectLabelResponse> Labels { get; set; } = [];
}
