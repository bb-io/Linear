using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Events.Models;

public class WebhookTeamInput
{
    [Display("Team ID", Description = "Only trigger for issues of this team. When empty, issues of all public teams trigger the event.")]
    [DataSource(typeof(TeamDataHandler))]
    public string? TeamId { get; set; }
}
