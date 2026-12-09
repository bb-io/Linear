using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Requests;

public class AddProjectLinkRequest
{
    [Display("URL", Description = "The external HTTP or HTTPS URL.")]
    public string Url { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;
}
