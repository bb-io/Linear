using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class GraphQlErrorDto
{
    [JsonProperty("message")]
    public string Message { get; set; } = string.Empty;

    [JsonProperty("extensions")]
    public GraphQlErrorExtensionsDto? Extensions { get; set; }
}
