using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Requests;

public class AddLinkRequest
{
    [Display("URL", Description = "The external URL to attach to the issue.")]
    public string Url { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Description", Description = "A short text shown under the link title.")]
    public string? Description { get; set; }
}
