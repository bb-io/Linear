using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class IssueRelationDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("issue")]
    public IssueReferenceDto Issue { get; set; } = new();

    [JsonProperty("relatedIssue")]
    public IssueReferenceDto RelatedIssue { get; set; } = new();
}
