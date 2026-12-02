using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class IssueWebhookDataDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("teamId")]
    public string? TeamId { get; set; }

    [JsonProperty("projectId")]
    public string? ProjectId { get; set; }

    [JsonProperty("stateId")]
    public string? StateId { get; set; }

    [JsonProperty("labelIds")]
    public List<string> LabelIds { get; set; } = [];
}
