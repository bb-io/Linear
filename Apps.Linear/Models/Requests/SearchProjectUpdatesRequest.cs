using Blackbird.Applications.Sdk.Common;

namespace Apps.Linear.Models.Requests;

public class SearchProjectUpdatesRequest
{
    [Display("Body text contains", Description = "Only return project updates whose body contains this text, ignoring capitalization.")]
    public string? TextContains { get; set; }

    [Display("Created after")]
    public DateTime? CreatedAfter { get; set; }

    [Display("Created before")]
    public DateTime? CreatedBefore { get; set; }

    [Display("Oldest first", Description = "Return the oldest updates first. Defaults to false (newest first).")]
    public bool? OldestFirst { get; set; }

    [Display("Limit", Description = "Maximum number of matching project updates to return. Leave empty to return all matching updates.")]
    public int? Limit { get; set; }
}