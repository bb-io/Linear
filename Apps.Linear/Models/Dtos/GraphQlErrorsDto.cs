using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class GraphQlErrorsDto
{
    [JsonProperty("errors")]
    public List<GraphQlErrorDto>? Errors { get; set; }
}
