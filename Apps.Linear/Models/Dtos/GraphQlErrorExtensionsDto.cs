using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class GraphQlErrorExtensionsDto
{
    [JsonProperty("code")]
    public string? Code { get; set; }

    [JsonProperty("userError")]
    public bool? UserError { get; set; }

    [JsonProperty("userPresentableMessage")]
    public string? UserPresentableMessage { get; set; }
}
