using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class UploadPayloadDto : MutationPayloadDto
{
    [JsonProperty("uploadFile")]
    public UploadFileDto? UploadFile { get; set; }
}
