using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class CommentDto
{
    [JsonProperty("id")]
    public string Id { get; set; } = string.Empty;

    [JsonProperty("body")]
    public string Body { get; set; } = string.Empty;

    [JsonProperty("createdAt")]
    public DateTime CreatedAt { get; set; }

    [JsonProperty("updatedAt")]
    public DateTime UpdatedAt { get; set; }

    [JsonProperty("issue")]
    public IssueReferenceDto? Issue { get; set; }

    [JsonProperty("documentContent")]
    public DocumentContentDto? DocumentContent { get; set; }

    [JsonProperty("user")]
    public UserDto? User { get; set; }
}
