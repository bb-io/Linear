using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class GraphQlResponseDto<T>
{
    [JsonProperty("data")]
    public ResultDataDto<T>? Data { get; set; }

    [JsonProperty("errors")]
    public List<GraphQlErrorDto>? Errors { get; set; }
}
