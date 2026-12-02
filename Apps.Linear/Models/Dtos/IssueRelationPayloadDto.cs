using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class IssueRelationPayloadDto : MutationPayloadDto
{
    [JsonProperty("issueRelation")]
    public IssueRelationDto IssueRelation { get; set; } = new();
}
