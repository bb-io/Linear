using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Identifiers;

public class CommentIdentifier
{
    [Display("Issue ID", Description = "Select an issue to choose the comment from its comments.")]
    [DataSource(typeof(IssueDataHandler))]
    public string? IssueId { get; set; }

    [Display("Comment ID")]
    [DataSource(typeof(CommentDataHandler))]
    public string CommentId { get; set; } = string.Empty;
}
