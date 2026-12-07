using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class ProjectUpdatePayloadDto : MutationPayloadDto
{
    [JsonProperty("projectUpdate")]
    public ProjectUpdateDto ProjectUpdate { get; set; } = new();
}
