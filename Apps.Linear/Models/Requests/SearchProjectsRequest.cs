using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class SearchProjectsRequest
{
    [Display("Name contains", Description = "Only return projects whose name contains this text, ignoring capitalization.")]
    public string? NameContains { get; set; }

    [Display("Team ID")]
    [DataSource(typeof(TeamDataHandler))]
    public string? TeamId { get; set; }

    [Display("Status IDs", Description = "Only return projects in one of these statuses.")]
    [DataSource(typeof(ProjectStatusDataHandler))]
    public IEnumerable<string>? StatusIds { get; set; }

    [Display("Label IDs", Description = "Only return projects that have at least one of these labels.")]
    [DataSource(typeof(ProjectLabelSearchDataHandler))]
    public IEnumerable<string>? LabelIds { get; set; }

    [Display("Lead ID")]
    [DataSource(typeof(UserDataHandler))]
    public string? LeadId { get; set; }

    [Display("Created after")]
    public DateTime? CreatedAfter { get; set; }

    [Display("Created before")]
    public DateTime? CreatedBefore { get; set; }

    [Display("Target date after")]
    public DateTime? TargetDateAfter { get; set; }

    [Display("Target date before")]
    public DateTime? TargetDateBefore { get; set; }
}
