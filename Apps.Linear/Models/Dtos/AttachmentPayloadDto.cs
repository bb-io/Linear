using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class AttachmentPayloadDto : MutationPayloadDto
{
    [JsonProperty("attachment")]
    public AttachmentDto Attachment { get; set; } = new();
}
