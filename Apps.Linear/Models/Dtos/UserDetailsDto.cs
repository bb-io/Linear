using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class UserDetailsDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("displayName")]
    public string DisplayName { get; set; } = string.Empty;

    [JsonProperty("email")]
    public string Email { get; set; } = string.Empty;

    [JsonProperty("active")]
    public bool Active { get; set; }

    [JsonProperty("admin")]
    public bool Admin { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; }
}
