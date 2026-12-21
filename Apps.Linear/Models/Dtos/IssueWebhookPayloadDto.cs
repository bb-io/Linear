using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Apps.Linear.Models.Dtos;

public class IssueWebhookPayloadDto
{
    [JsonProperty("action")]
    public string Action { get; set; } = string.Empty;

    [JsonProperty("type")]
    public string Type { get; set; } = string.Empty;

    [JsonProperty("data")]
    public IssueWebhookDataDto? Data { get; set; }

    [JsonProperty("actor")]
    public IssueWebhookActorDto? Actor { get; set; }

    [JsonProperty("updatedFrom")]
    public JObject? UpdatedFrom { get; set; }
}
