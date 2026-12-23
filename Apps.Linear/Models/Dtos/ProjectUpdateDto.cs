using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class ProjectUpdateDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("body")]
    public string Body { get; set; } = string.Empty;

    [JsonProperty("url")]
    public string Url { get; set; } = string.Empty;

    [JsonProperty("health")]
    public string Health { get; set; } = string.Empty;

    [JsonProperty("isDiffHidden")]
    public bool IsDiffHidden { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty("project")]
    public ProjectDto Project { get; set; } = new();

    [JsonProperty("user")]
    public UserDto? User { get; set; }
}
