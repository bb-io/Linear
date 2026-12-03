using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class CommentResponse
{
    public CommentResponse()
    {
    }

    public CommentResponse(CommentDto comment)
    {
        CommentId = comment.Id;
        Body = comment.Body;
        var issue = comment.Issue ?? comment.DocumentContent?.Issue;
        IssueId = issue?.Id;
        IssueIdentifier = issue?.Identifier;
        AuthorId = comment.User?.Id;
        AuthorName = comment.User?.Name;
        AuthorEmail = comment.User?.Email;
        CreatedAt = comment.CreatedAt;
        UpdatedAt = comment.UpdatedAt;
    }

    [Display("Comment ID")]
    public string CommentId { get; set; } = string.Empty;

    [Display("Body", Description = "The comment text in Markdown.")]
    public string Body { get; set; } = string.Empty;

    [Display("Issue ID")]
    public string? IssueId { get; set; }

    [Display("Issue identifier")]
    public string? IssueIdentifier { get; set; }

    [Display("Author ID")]
    public string? AuthorId { get; set; }

    [Display("Author name")]
    public string? AuthorName { get; set; }

    [Display("Author email")]
    public string? AuthorEmail { get; set; }

    [Display("Created at")]
    public DateTime CreatedAt { get; set; }

    [Display("Updated at")]
    public DateTime UpdatedAt { get; set; }
}
