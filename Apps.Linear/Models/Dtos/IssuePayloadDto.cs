using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class IssuePayloadDto
{
    [JsonProperty("success")]
    public bool Success { get; set; }

    [JsonProperty("issue")]
    public IssueDto? Issue { get; set; }
}
