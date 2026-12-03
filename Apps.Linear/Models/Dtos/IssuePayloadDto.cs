using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class IssuePayloadDto : MutationPayloadDto
{
    [JsonProperty("issue")]
    public IssueDto Issue { get; set; } = new();
}
