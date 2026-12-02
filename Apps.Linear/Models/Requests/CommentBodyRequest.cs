using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Requests;

public class CommentBodyRequest
{
    [Display("Body", Description = "The comment text in Markdown.")]
    public string Body { get; set; } = string.Empty;
}
