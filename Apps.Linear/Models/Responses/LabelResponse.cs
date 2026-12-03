using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class LabelResponse
{
    public LabelResponse()
    {
    }

    public LabelResponse(LabelDto label)
    {
        LabelId = label.Id;
        Name = label.Name;
        GroupId = label.Parent?.Id;
        GroupName = label.Parent?.Name;
    }

    [Display("Label ID")]
    public string LabelId { get; set; } = string.Empty;

    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Label group ID")]
    public string? GroupId { get; set; }

    [Display("Label group name")]
    public string? GroupName { get; set; }
}
