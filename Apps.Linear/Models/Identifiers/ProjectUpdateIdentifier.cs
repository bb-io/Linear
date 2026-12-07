using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Identifiers;

public class ProjectUpdateIdentifier
{
    [Display("Update ID", Description = "The ID of the existing project update to edit.")]
    public string UpdateId { get; set; } = string.Empty;
}
