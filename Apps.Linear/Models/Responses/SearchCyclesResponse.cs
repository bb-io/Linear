using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class SearchCyclesResponse
{
    [Display("Cycles")]
    public List<CycleResponse> Cycles { get; set; } = [];

    [Display("Total count")]
    public int TotalCount { get; set; }
}
