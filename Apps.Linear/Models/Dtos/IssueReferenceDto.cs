using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class IssueReferenceDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("identifier")]
    public string Identifier { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("state")]
    public WorkflowStateDto? State { get; set; }
}
