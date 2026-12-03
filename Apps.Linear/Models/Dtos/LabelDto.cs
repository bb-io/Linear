using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class LabelDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("name")]
    public string Name { get; set; } = string.Empty;

    [JsonProperty("team")]
    public TeamDto? Team { get; set; }

    [JsonProperty("parent")]
    public LabelGroupDto? Parent { get; set; }
}
