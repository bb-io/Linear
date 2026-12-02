using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Responses;

public class IssueRelationResponse
{
    [Display("Relation ID")]
    public string RelationId { get; set; } = string.Empty;

    [Display("Relation type", Description = "How the issue relates to the related issue: related, blocks, blocked_by or duplicate.")]
    public string RelationType { get; set; } = string.Empty;

    [Display("Issue ID")]
    public string IssueId { get; set; } = string.Empty;

    [Display("Issue identifier")]
    public string IssueIdentifier { get; set; } = string.Empty;

    [Display("Related issue ID")]
    public string RelatedIssueId { get; set; } = string.Empty;

    [Display("Related issue identifier")]
    public string RelatedIssueIdentifier { get; set; } = string.Empty;
}
