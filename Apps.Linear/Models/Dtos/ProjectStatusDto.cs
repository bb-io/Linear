using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class ProjectStatusDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("type")]
    public string? Type { get; set; }
}
