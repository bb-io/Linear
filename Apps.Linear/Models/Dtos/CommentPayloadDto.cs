using Newtonsoft.Json;

namespace Apps.Linear.Models.Dtos;

public class CommentPayloadDto : MutationPayloadDto
{
    [JsonProperty("comment")]
    public CommentDto Comment { get; set; } = new();
}
