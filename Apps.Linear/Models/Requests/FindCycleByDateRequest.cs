using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class FindCycleByDateRequest
{
    [Display("Team ID")]
    [DataSource(typeof(TeamDataHandler))]
    public string TeamId { get; set; } = string.Empty;

    [Display("Date", Description = "The date the cycle must cover.")]
    public DateTime Date { get; set; }
}
