using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class CycleDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("number")]
    public int Number { get; set; }

    [JsonProperty("name")]
    public string? Name { get; set; }

    [JsonProperty("team")]
    public TeamDto? Team { get; set; }

    public string DisplayName => string.IsNullOrWhiteSpace(Name) ? $"Cycle {Number}" : Name;
}
