using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class UploadFileDto
{
    [JsonProperty("uploadUrl")]
    public string UploadUrl { get; set; } = string.Empty;

    [JsonProperty("assetUrl")]
    public string AssetUrl { get; set; } = string.Empty;

    [JsonProperty("headers")]
    public List<UploadFileHeaderDto> Headers { get; set; } = [];
}
