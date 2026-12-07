using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;

namespace Apps.Linear.Models.Requests;

public class UpdateProjectUpdateRequest : ProjectUpdateBodyRequest
{
    [Display("Health", Description = "The health reported by this update. Leave empty to preserve its existing health.")]
    [StaticDataSource(typeof(ProjectUpdateHealthDataHandler))]
    public string? Health { get; set; }
}
