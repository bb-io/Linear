using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class UpdateProjectRequest
{
    [Display("Name")]
    public string? Name { get; set; }

    [Display("Description", Description = "The short project summary.")]
    public string? Description { get; set; }

    [Display("Status ID")]
    [DataSource(typeof(ProjectStatusDataHandler))]
    public string? StatusId { get; set; }

    [Display("Lead ID")]
    [DataSource(typeof(UserDataHandler))]
    public string? LeadId { get; set; }

    [Display("Start date")]
    public DateTime? StartDate { get; set; }

    [Display("Target date")]
    public DateTime? TargetDate { get; set; }
}
