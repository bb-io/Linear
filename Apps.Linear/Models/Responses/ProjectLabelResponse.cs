using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class ProjectLabelResponse
{
    public ProjectLabelResponse()
    {
    }

    public ProjectLabelResponse(ProjectLabelDto label)
    {
        LabelId = label.Id;
        Name = label.Name;
        Description = label.Description;
        Color = label.Color;
        CreatedAt = label.CreatedAt;
        UpdatedAt = label.UpdatedAt;
    }

    [Display("Project label ID")]
    public string LabelId { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Description")]
    public string? Description { get; set; }

    [Display("Color", Description = "The hexadecimal color of the project label.")]
    public string Color { get; set; } = string.Empty;

    [Display("Created at")]
    public DateTime CreatedAt { get; set; }

    [Display("Updated at")]
    public DateTime UpdatedAt { get; set; }
}
