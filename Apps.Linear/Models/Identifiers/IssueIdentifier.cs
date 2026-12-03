using Apps.Linear.Handlers;
using Blackbird.Applications.Sdk.Common;
using Blackbird.Applications.Sdk.Common.Dynamic;

namespace Apps.Linear.Models.Identifiers;

public class IssueIdentifier
{
    [Display("Issue ID", Description = "The issue ID or its identifier, for example ENG-123.")]
    [DataSource(typeof(IssueDataHandler))]
    public string IssueId { get; set; } = string.Empty;
}
