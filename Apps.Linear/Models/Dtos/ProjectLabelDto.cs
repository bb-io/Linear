using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class ProjectLabelDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("description")]
    public string? Description { get; set; }

    [JsonProperty("color")]
    public string Color { get; set; } = string.Empty;

    [JsonProperty("isGroup")]
    public bool IsGroup { get; set; }

    [JsonProperty("parent")]
    public ProjectLabelDto? Parent { get; set; }

    [JsonProperty("groupType")]
    public string? GroupType { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }
}
