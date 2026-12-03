using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class ProjectPayloadDto : MutationPayloadDto
{
    [JsonProperty("project")]
    public ProjectDetailsDto Project { get; set; } = new();
}
