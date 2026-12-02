using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class UploadFileHeaderDto
{
    [JsonProperty("key")]
    public string Key { get; set; } = string.Empty;

    [JsonProperty("value")]
    public string Value { get; set; } = string.Empty;
}
