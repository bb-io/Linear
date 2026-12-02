using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class WebhookDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("url")]
    public string? Url { get; set; }

    [JsonProperty("enabled")]
    public bool Enabled { get; set; }
}
