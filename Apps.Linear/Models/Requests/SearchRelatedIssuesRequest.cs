using Apps.Linear.Handlers.Static;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dictionaries;

namespace Apps.Linear.Models.Requests;

public class SearchRelatedIssuesRequest
{
    [Display("Title contains", Description = "Only return related issues whose title contains this text, ignoring capitalization.")]
    public string? TitleContains { get; set; }

    [Display("Relation types", Description = "Only return issues with these relations, as seen from the selected issue.")]
    [StaticDataSource(typeof(RelationTypeDataHandler))]
    public IEnumerable<string>? RelationTypes { get; set; }
}
