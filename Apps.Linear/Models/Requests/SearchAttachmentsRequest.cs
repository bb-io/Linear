using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Requests;

public class SearchAttachmentsRequest
{
    [Display("Title contains", Description = "Only return attachments whose title contains this text, ignoring capitalization.")]
    public string? TitleContains { get; set; }

    [Display("URL contains", Description = "Only return attachments whose URL contains this text, ignoring capitalization.")]
    public string? UrlContains { get; set; }
}
