using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class AttachmentDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("title")]
    public string Title { get; set; } = string.Empty;

    [JsonProperty("subtitle")]
    public string? Subtitle { get; set; }

    [JsonProperty("url")]
    public string Url { get; set; } = string.Empty;

    [JsonProperty("sourceType")]
    public string? SourceType { get; set; }

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty("issue")]
    public IssueReferenceDto? Issue { get; set; }

    [JsonProperty("creator")]
    public UserDto? Creator { get; set; }
}
