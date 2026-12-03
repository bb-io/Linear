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

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("startsAt")]
    public DateTime? StartsAt { get; set; }

    [JsonProperty("endsAt")]
    public DateTime? EndsAt { get; set; }

    [JsonProperty("completedAt")]
    public DateTime? CompletedAt { get; set; }

    [JsonProperty("isActive")]
    public bool IsActive { get; set; }

    [JsonProperty("isPast")]
    public bool IsPast { get; set; }

    [JsonProperty("isFuture")]
    public bool IsFuture { get; set; }

    [JsonProperty("progress")]
    public double Progress { get; set; }

    [JsonProperty("team")]
    public TeamDto? Team { get; set; }

    public string DisplayName => string.IsNullOrWhiteSpace(Name) ? $"Cycle {Number}" : Name;
}
