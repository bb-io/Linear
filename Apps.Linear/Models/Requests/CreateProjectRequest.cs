using Apps.Linear.Handlers;
using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class CreateProjectRequest
{
    [Display("Name")]
    public string Name { get; set; } = string.Empty;

    [Display("Team IDs")]
    [DataSource(typeof(TeamDataHandler))]
    public IEnumerable<string> TeamIds { get; set; } = [];

    [Display("Description", Description = "The short project summary.")]
    public string? Description { get; set; }

    [Display("Content", Description = "The full project overview in Markdown.")]
    public string? Content { get; set; }

    [Display("Status ID")]
    [DataSource(typeof(ProjectStatusDataHandler))]
    public string? StatusId { get; set; }

    [Display("Lead ID")]
    [DataSource(typeof(UserDataHandler))]
    public string? LeadId { get; set; }

    [Display("Member IDs")]
    [DataSource(typeof(UserDataHandler))]
    public IEnumerable<string>? MemberIds { get; set; }

    [Display("Start date")]
    public DateTime? StartDate { get; set; }

    [Display("Target date")]
    public DateTime? TargetDate { get; set; }

    [Display("Priority")]
    [StaticDataSource(typeof(PriorityDataHandler))]
    public string? Priority { get; set; }
}
