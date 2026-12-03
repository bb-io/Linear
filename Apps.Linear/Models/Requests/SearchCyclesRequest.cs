using Apps.Linear.Handlers;
using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class SearchCyclesRequest
{
    [Display("Team ID")]
    [DataSource(typeof(TeamDataHandler))]
    public string? TeamId { get; set; }

    [Display("Name contains", Description = "Only return cycles whose name contains this text, ignoring capitalization.")]
    public string? NameContains { get; set; }

    [Display("Number")]
    public int? Number { get; set; }

    [Display("Starts after")]
    public DateTime? StartsAfter { get; set; }

    [Display("Ends before")]
    public DateTime? EndsBefore { get; set; }

    [Display("Timing", Description = "Only return past, current or upcoming cycles.")]
    [StaticDataSource(typeof(CycleTimingDataHandler))]
    public string? Timing { get; set; }
}
