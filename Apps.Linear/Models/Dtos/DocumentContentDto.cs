using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class DocumentContentDto
{
    [JsonProperty("issue")]
    public IssueReferenceDto? Issue { get; set; }
}
