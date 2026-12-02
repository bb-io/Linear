using Apps.Linear.Models.Dtos;
using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class AttachmentResponse
{
    public AttachmentResponse()
    {
    }

    public AttachmentResponse(AttachmentDto attachment)
    {
        AttachmentId = attachment.Id;
        Title = attachment.Title;
        Description = attachment.Subtitle;
        Url = attachment.Url;
        SourceType = attachment.SourceType;
        IssueId = attachment.Issue?.Id;
        IssueIdentifier = attachment.Issue?.Identifier;
        CreatorId = attachment.Creator?.Id;
        CreatorName = attachment.Creator?.Name;
        CreatedAt = attachment.CreatedAt;
        UpdatedAt = attachment.UpdatedAt;
    }

    [Display("Attachment ID")]
    public string AttachmentId { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("Description")]
    public string? Description { get; set; }

    [Display("URL")]
    public string Url { get; set; } = string.Empty;

    [Display("Source type", Description = "The integration that created the attachment, for example github or slack.")]
    public string? SourceType { get; set; }

    [Display("Issue ID")]
    public string? IssueId { get; set; }

    [Display("Issue identifier")]
    public string? IssueIdentifier { get; set; }

    [Display("Creator ID")]
    public string? CreatorId { get; set; }

    [Display("Creator name")]
    public string? CreatorName { get; set; }

    [Display("Created at")]
    public DateTime CreatedAt { get; set; }

    [Display("Updated at")]
    public DateTime UpdatedAt { get; set; }
}
