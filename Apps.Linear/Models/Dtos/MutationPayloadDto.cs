using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class MutationPayloadDto
{
    [JsonProperty("success")]
    public bool Success { get; set; }
}
