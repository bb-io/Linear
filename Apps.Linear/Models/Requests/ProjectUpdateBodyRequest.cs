using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;

namespace Apps.Linear.Models.Requests;

public class ProjectUpdateBodyRequest
{
    [Display("Body", Description = "The project update in Markdown. Use Linear profile URLs for native mentions where supported by Linear.")]
    public string Body { get; set; } = string.Empty;

    [Display("Health", Description = "The health to report in the project update. If omitted, the project's existing health is preserved. If no health has been reported, Linear defaults to On track.")]
    [StaticDataSource(typeof(ProjectUpdateHealthDataHandler))]
    public string? Health { get; set; }
}
