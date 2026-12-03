using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class RelatedIssueResponse
{
    [Display("Relation ID")]
    public string RelationId { get; set; } = string.Empty;

    [Display("Relation type", Description = "How the selected issue relates to this issue: related, blocks, blocked_by, duplicate, duplicated_by or similar.")]
    public string RelationType { get; set; } = string.Empty;

    [Display("Direction", Description = "outgoing when the relation was added on the selected issue, incoming when it was added on this issue.")]
    public string Direction { get; set; } = string.Empty;

    [Display("Issue ID")]
    public string IssueId { get; set; } = string.Empty;

    [Display("Identifier")]
    public string Identifier { get; set; } = string.Empty;

    [Display("Title")]
    public string Title { get; set; } = string.Empty;

    [Display("URL")]
    public string? Url { get; set; }

    [Display("Status name")]
    public string? StatusName { get; set; }
}
