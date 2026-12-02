using Apps.Linear.Handlers;
using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Requests;

public class CreateIssueRelationRequest
{
    [Display("Relation type", Description = "How the issue relates to the related issue, for example the issue blocks the related issue.")]
    [StaticDataSource(typeof(CreateRelationTypeDataHandler))]
    public string RelationType { get; set; } = string.Empty;

    [Display("Related issue ID", Description = "The related issue ID or its identifier, for example ENG-123.")]
    [DataSource(typeof(IssueDataHandler))]
    public string RelatedIssueId { get; set; } = string.Empty;
}
