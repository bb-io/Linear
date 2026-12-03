using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class SearchUsersRequest
{
    [Display("Name contains", Description = "Only return users whose full name contains this text, ignoring capitalization.")]
    public string? NameContains { get; set; }

    [Display("Display name contains", Description = "Only return users whose display name contains this text, ignoring capitalization.")]
    public string? DisplayNameContains { get; set; }

    [Display("Email contains", Description = "Only return users whose email contains this text, ignoring capitalization.")]
    public string? EmailContains { get; set; }

    [Display("Team ID", Description = "Only return members of this team.")]
    [DataSource(typeof(TeamDataHandler))]
    public string? TeamId { get; set; }

    [Display("Active", Description = "Only return active users when enabled, or only deactivated users when disabled. Returns both when empty.")]
    public bool? Active { get; set; }
}
