using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Requests;

public class ProjectUpdateBodyRequest
{
    [Display("Body", Description = "The project update in Markdown. Use Linear profile URLs for native mentions where supported by Linear.")]
    public string Body { get; set; } = string.Empty;
}
